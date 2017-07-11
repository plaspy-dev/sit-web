using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using Amazon.S3.Transfer;
using System.IO;

public partial class administrador_marca : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            if (!string.IsNullOrEmpty(Request.QueryString["m"])) {

                CUsuario usuario= (CUsuario)Usuario.GetInstance();
                BAceptarF.Enabled = 
                BAceptar.Enabled =
                    BAceptarC.Enabled =
                    BAceptarE.Enabled =
                    BAceptarI.Enabled =
                    BAceptarL.Enabled =
                    BAceptarM.Enabled =
                    BAceptarR.Enabled =
                    BAceptarR2.Enabled =
                    BAceptarS.Enabled = usuario.CanInsert();

                GFalla.Columns[1].Visible=
                GModelos.Columns[1].Visible =
                    GSintomas.Columns[1].Visible =
                    GCodigos.Columns[1].Visible =
                    GEstados.Columns[1].Visible =
                    GRepuestos.Columns[1].Visible =
                    GRepuestos2.Columns[1].Visible =
                    GColores.Columns[1].Visible =
                    GIMEIs.Columns[1].Visible = usuario.CanDelete();

                LMarcas.DataBind();

                ListItem item= LMarcas.Items.FindByValue(Request.QueryString["m"]);
                if (item != null)
                {
                    item.Selected = true;
                    PTabsContenido.Visible =
                        PTab.Visible = true;
                    Shared marca = Shared.Get(LMarcas.SelectedValue);
                    TNombre.Text = marca.Nombre;
                    TIMEI.Text = marca.Descripcion.Split('?')[0];
                    TEstadoFinal.Text = marca.Descripcion.Split('?')[1];
                    TPropiedades.Text = marca.szReservado;
                    TNombreCRC.Text = marca.szParametro1;
                    CFactura.Checked = (marca.parametro1&1) == 1;
                    CRepuesto.Checked = (marca.parametro1&2) == 2;
                    BEliminar.Visible = usuario.CanDelete();
                    if (!string.IsNullOrEmpty(marca.Extra))
                        HPoliticas.NavigateUrl = "~/ODS/ArchivoAWS/Politicas/" + marca.Extra;
                    ((ing)Master).SetModificacion(LMarcas.SelectedValue);
                }
            }
        }
        GetMascara();
    }

    protected void LMarcas_SelectedIndexChanged(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?m=" + LMarcas.SelectedValue);
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = LMarcas.SelectedValue;

            query["nombre"] = TNombre.Text;
            query["descripcion"] = TIMEI.Text + "?" + TEstadoFinal.Text;
            query["szReservado"] = TPropiedades.Text;
            query["szParametro1"] = TNombreCRC.Text;
            int parametro1 = 0;
            if (CFactura.Checked)
                parametro1 += 1;
            if (CRepuesto.Checked)
                parametro1 += 2;
            query["parametro1"] = parametro1;
            if (FPoliticas.HasFile && FPoliticas.FileContent.Length>0) {
                string filename = TNombre.Text + Path.GetExtension(FPoliticas.FileName);
                query["extra"] = filename;
                try {
                    TransferUtility fileTransferUtility = new TransferUtility(S3Bucket.amazonS3Client);
                    TransferUtilityUploadRequest request = new TransferUtilityUploadRequest()
                    {
                        StorageClass = Amazon.S3.S3StorageClass.Standard,
                        InputStream = FPoliticas.FileContent,
                        BucketName = S3Bucket.BucketName + "/" + S3Bucket.CarpetaPoliticas,
                        Key = filename
                    };
                    fileTransferUtility.Upload(request);
                } catch (Exception ex) {
                    LMensaje.Text = "<br/>Error subiendo el archivo " + FPoliticas.FileName + ": " + ex.Message;
                    return;
                }
            }

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ((int)Shared.Tipos.Marcas).ToString();
                int res= conector.QueryMod(query.GetInsert(), true);
                if (res == -1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            } else { 
                if(conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id)))==-1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(id) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.Marcas);
            ((ing)Master).SetResultado(TNombre.Text + " editado.");
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    // modelos
    protected void BAceptarF_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = (string)ViewState["falla"];

            query["nombre"] = TFalla.Text;
            query["descripcion"] = TDFalla.Text;
            query["parametro1"] = LMarcas.SelectedValue;
            query["parametro2"] = CFallaBarra.Checked ? "1" : "";

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ((int)Shared.Tipos.CodigoFalla).ToString();
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.CodigoFalla);
            LMensaje.Text = TModelo.Text + " editado.";
            GFalla.DataBind();
            BCancelarF_Click(sender, e);
        }
    }

    protected void BCancelarF_Click(object sender, EventArgs e)
    {
        GFalla.SelectedIndex = -1;
        ViewState["falla"] = null;
        CFallaBarra.Checked = false;
        TFalla.Text =
        TDFalla.Text ="";
        BAceptarF.Enabled = Usuario.GetInstance().CanInsert();
    }

    protected void GFalla_SelectedIndexChanged(object sender, EventArgs e)
    {
        Shared info = Shared.Get(GFalla.DataKeys[GFalla.SelectedIndex].Value.ToString());
        ViewState["falla"] = info.Id;
        TFalla.Text = info.Nombre;
        TDFalla.Text = info.Descripcion;
        CFallaBarra.Checked = info.parametro2 != null;
        BAceptarF.Enabled = Usuario.GetInstance().CanUpdate();
        TFalla.Focus();
    }

    // modelos
    protected void BAceptarM_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = (string)ViewState["modelo"];

            query["nombre"] = TModelo.Text;
            query["descripcion"] = TReferencia.Text;
            query["szReservado"] = COculto.Checked ? "-2" : LMarcas.SelectedValue;
            query["parametro1"] = LMarcas.SelectedValue;
            query["parametro2"] = DGrupo.SelectedValue;
            query["extra"] = TValor.Text.Replace("$", "").Replace(",", "");
            query["szParametro1"] = TRPrestamo.Text;
            query["szParametro2"] = TReferencia2.Text;
            query["szParametro3"] = TNumeroParte.Text;
            query["szParametro4"] = TIdUNOE.Text;
            query["szParametro5"] = TReferenciaCRC.Text;

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ((int)Shared.Tipos.Modelos).ToString();
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            } else {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.Modelos);
            LMensaje.Text= TModelo.Text + " editado.";
            GModelos.DataBind();
            BCancelarM_Click(sender, e);
        }
    }

    protected void BCancelarM_Click(object sender, EventArgs e)
    {
        GModelos.SelectedIndex = -1;
        ViewState["modelo"] = null;
        TReferenciaCRC.Text= 
        TReferencia2.Text= 
            TNumeroParte.Text=
        TModelo.Text = 
        TReferencia.Text = 
        TRPrestamo.Text=
        TIdUNOE.Text =
        TValor.Text = "";
        DGrupo.SelectedIndex= 0;
        COculto.Checked = false;
        BAceptarM.Enabled = Usuario.GetInstance().CanInsert();
    }

    protected void GModelos_SelectedIndexChanged(object sender, EventArgs e)
    {
        Shared info = Shared.Get(GModelos.DataKeys[GModelos.SelectedIndex].Value.ToString());
        ViewState["modelo"] = info.Id;
        TModelo.Text = info.Nombre;
        TReferencia.Text = info.Descripcion;
        TReferencia2.Text = info.szParametro2;
        TReferenciaCRC.Text = info.szParametro5;
        TNumeroParte.Text = info.szParametro3;
        DGrupo.SelectedValue = info.parametro2.HasValue ? info.parametro2.ToString() : "";
        TRPrestamo.Text = info.szParametro1;
        TIdUNOE.Text = info.szParametro4;
        TValor.Text = info.Extra;
        COculto.Checked = info.szReservado == "-2";
        BAceptarM.Enabled = Usuario.GetInstance().CanUpdate();
        TModelo.Focus();
    }

    // sintomas
    protected void BAceptarS_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = (string)ViewState["sintoma"];

            query["nombre"] = TSintoma.Text;
            query["descripcion"] = TDescripcion.Text;
            query["extra"] = TDescripcion2.Text;
            query["szReservado"] = LMarcas.SelectedValue;
            query["parametro1"] = LMarcas.SelectedValue;
            query["parametro2"] = CSintomaBarra.Checked ? "1" : "";
            query["szParametro3"] = TSintomaFabricante.Text;

            string codigos = "0";
            foreach (ListItem item in CCodigos.Items) {
                if (item.Selected) {
                    codigos += "," + item.Value;
                }
            }
            query["szParametro1"]= codigos;

            string fallas = "0";
            foreach (ListItem item in CFallas.Items) {
                if (item.Selected) {
                    fallas += "," + item.Value;
                }
            }
            query["szParametro2"] = fallas;

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ((int)Shared.Tipos.Sintomas).ToString();
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.Sintomas);
            Shared.Remove(Shared.Tipos.CodigosReparacion);
            Shared.Remove(Shared.Tipos.CodigoFalla);
            LMensaje.Text = TSintoma.Text + " editado.";
            GSintomas.DataBind();
            BCancelarS_Click(sender, e);
        }
    }

    protected void GetMascara() { 

        List<string> mascaras = new List<string>();
        string elementos = "";
        // string mascara = JavaScriptUtil.ReplaceMask(TIMEI.Text, ref mascaras);
        elementos += JavaScriptUtil.GetJavaScriptInputMask(TProbarIMEI, TIMEI.Text, false);

        // mascara = JavaScriptUtil.ReplaceMask(TEstadoFinal.Text, ref mascaras);
        elementos += JavaScriptUtil.GetJavaScriptInputMask(TProbarEstadoFinal, TEstadoFinal.Text, false);

        // mascara = JavaScriptUtil.ReplaceMask(TPropiedades.Text, ref mascaras);
        elementos += JavaScriptUtil.GetJavaScriptInputMask(TProbarPropiedades, TPropiedades.Text, false);

        // mascara = JavaScriptUtil.ReplaceMask(TEParametros.Text, ref mascaras);
        elementos += JavaScriptUtil.GetJavaScriptInputMask(TEPruebaParametros, TEParametros.Text, false);

        /*string extension = "";
        for (int i = 0; i < mascaras.Count; i++)
        {
            if (extension.Length != 0)
                extension += ",";
            extension += "'" + Convert.ToChar(i + 97).ToString() + "': { validator: '" + mascaras[i] + "', cardinality: 1, casing: 'upper' } ";
        }

        if (extension.Length > 0)
            extension = "$.extend($.inputmask.defaults.definitions, { " + extension + " });";*/

        ScriptManager.RegisterClientScriptBlock(LMensaje, typeof(string), "mascaras", "$(function() { " + elementos + " });", true);
    }

    protected void BCancelarS_Click(object sender, EventArgs e)
    {
        GSintomas.SelectedIndex = -1;
        ViewState["sintoma"] = null;
        CSintomaBarra.Checked = false;
        TSintomaFabricante.Text= 
        TSintoma.Text =
            TDescripcion2.Text =
            TDescripcion.Text = "";
        foreach (ListItem item in CCodigos.Items)
            item.Selected = false;
        foreach (ListItem item in CFallas.Items)
            item.Selected = false;
        BAceptarS.Enabled = Usuario.GetInstance().CanInsert();
    }

    protected void GSintomas_SelectedIndexChanged(object sender, EventArgs e) {
        Shared info = Shared.Get(GSintomas.DataKeys[GSintomas.SelectedIndex].Value.ToString());
        ViewState["sintoma"] = info.Id;
        TSintoma.Text = info.Nombre;
        TDescripcion.Text = info.Descripcion;
        TDescripcion2.Text = info.Extra;
        TSintomaFabricante.Text = info.szParametro3;
        CSintomaBarra.Checked = info.parametro2 != null;
        TSintoma.Focus();

        string[] codigos= info.szParametro1.Split(',');
        foreach (ListItem item in CCodigos.Items) 
            item.Selected = codigos.Contains(item.Value);
        string[] fallas= info.szParametro2.Split(',');
        foreach (ListItem item in CFallas.Items)
            item.Selected = fallas.Contains(item.Value);
        BAceptarS.Enabled = Usuario.GetInstance().CanUpdate();
    }

    // codigos
    protected void BAceptarC_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = (string)ViewState["codigo"];

            string descripcion = TCDescripcion.Text;
            if (TCNivel.Text.Length > 0)
                descripcion += "?" + TCNivel.Text;

            query["nombre"] = TCodigo.Text;
            query["descripcion"] = descripcion;
            query["extra"] = TCCodigo.Text;
            query["szReservado"] = LMarcas.SelectedValue;
            query["szParametro3"] = TCodigoFalla.Text;
            query["parametro1"] = LMarcas.SelectedValue;
            query["parametro2"] = CReparacionBarra.Checked ? "1" : "";

            string estados = "0";
            foreach (ListItem item in CEstadosFinales.Items)
            {
                if (item.Selected)
                    estados += "," + item.Value;
            }
            query["szParametro2"] = estados;

            string repuestos="0";
            foreach (ListItem item in CRepuestos.Items) {
                if (item.Selected)
                    repuestos += "," + item.Value;
            }
            query["szParametro1"] = repuestos;

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ((int)Shared.Tipos.CodigosReparacion).ToString();
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.CodigosReparacion);
            Shared.Remove(Shared.Tipos.EstadoFinal);
            Repuesto.Remove(id);
            LMensaje.Text = TCodigo.Text + " editado.";
            GCodigos.DataBind();
            BCancelarC_Click(sender, e);
        }
    }

    protected void BCancelarC_Click(object sender, EventArgs e)
    {
        GCodigos.SelectedIndex = -1;
        ViewState["codigo"] = null;
        CReparacionBarra.Checked = false;
        TCodigo.Text =
        TCDescripcion.Text =
        TCCodigo.Text =
        TCodigoFalla.Text = 
        TCNivel.Text = "";
        foreach (ListItem item in CRepuestos.Items)
            item.Selected = false;
        foreach (ListItem item in CEstadosFinales.Items)
            item.Selected = false;
        BAceptarC.Enabled = Usuario.GetInstance().CanInsert();
    }

    protected void GCodigos_SelectedIndexChanged(object sender, EventArgs e)
    {
        TCodigo.Focus();
        Shared info = Shared.Get(GCodigos.DataKeys[GCodigos.SelectedIndex].Value.ToString());
        ViewState["codigo"] = info.Id;
        TCodigo.Text = info.Nombre;
        TCDescripcion.Text = info.Descripcion.Split('?')[0];
        TCCodigo.Text = info.Extra;
        TCodigoFalla.Text = info.szParametro3;
        TCNivel.Text = "";
        CReparacionBarra.Checked = info.parametro2 != null;
        try { TCNivel.Text = info.Descripcion.Split('?')[1]; } catch { }

        string[] estados = info.szParametro2.Split(',');
        foreach (ListItem item in CEstadosFinales.Items)
            item.Selected = estados.Contains(item.Value);

        string[] repuestos = info.szParametro1.Split(',');
        foreach (ListItem item in CRepuestos.Items)
            item.Selected = repuestos.Contains(item.Value);
        BAceptarC.Enabled = Usuario.GetInstance().CanUpdate();
    }
    // estadof
    protected void BAceptarE_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = (string)ViewState["estado"];

            query["nombre"] = DEEstadoF.SelectedValue;
            query["descripcion"] = TEParametros.Text;
            query["szReservado"] = LMarcas.SelectedValue;
            query["parametro1"] = CEFactura.Checked ? "1" : "";
            query["parametro2"] = TFotos.Text;

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ((int)Shared.Tipos.ParametrosEstadoFinal).ToString();
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.ParametrosEstadoFinal);
            LMensaje.Text = DEEstadoF.SelectedItem.Text + " editado.";
            GEstados.DataBind();
            BCancelarE_Click(sender, e);
        }
    }
    protected void BCancelarE_Click(object sender, EventArgs e)
    {
        GEstados.SelectedIndex = -1;
        ViewState["estado"] = null;
        DEEstadoF.SelectedIndex=0;
        TEParametros.Text = "";
        TFotos.Text = "";
        CEFactura.Checked = false;
        BAceptarE.Enabled = Usuario.GetInstance().CanInsert();
    }
    protected void GEstados_SelectedIndexChanged(object sender, EventArgs e)
    {
        DEEstadoF.Focus();
        Shared info = Shared.Get(GEstados.DataKeys[GEstados.SelectedIndex].Value.ToString());
        ViewState["estado"] = info.Id;
        Utilidades.SelectInDropDown(DEEstadoF, info.Nombre);
        TEParametros.Text = info.Descripcion;
        TFotos.Text = info.parametro2.ToString();
        CEFactura.Checked = info.parametro1.ToString() == "1";
        BAceptarE.Enabled = Usuario.GetInstance().CanUpdate();
    }
    // repuestos
    protected void BAceptarR_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = (string)ViewState["repuesto"];

            query["nombre"] = DModelos.SelectedValue;
            query["descripcion"] = DRepuesto.SelectedValue;
            query["extra"] = DObligatorio.SelectedValue;

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ((int)Shared.Tipos.RepuestosObligatorios).ToString();
                query["parametro1"] = LMarcas.SelectedValue;
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.RepuestosObligatorios);
            LMensaje.Text = DModelos.SelectedItem.Text + " editado.";
            GRepuestos.DataBind();
            BCancelarR_Click(sender, e);
        }
    }

    protected void BCancelarR_Click(object sender, EventArgs e)
    {
        GRepuestos.SelectedIndex = -1;
        ViewState["repuesto"] = null;
        DModelos.SelectedIndex = 0;
        DObligatorio.DataBind();
        try { DObligatorio.SelectedIndex = 0; } catch { }
        DRepuesto.DataBind();
        try { DRepuesto.SelectedIndex = 0; } catch {}
        BAceptarR.Enabled = Usuario.GetInstance().CanInsert();
    }

    protected void GRepuestos_SelectedIndexChanged(object sender, EventArgs e)
    {
        DModelos.Focus();
        Shared info = Shared.Get(GRepuestos.DataKeys[GRepuestos.SelectedIndex].Value.ToString());
        ViewState["repuesto"] = info.Id;
        Utilidades.SelectInDropDown(DModelos, info.Nombre);
        DRepuesto.DataBind();
        Utilidades.SelectInDropDown(DRepuesto, info.Descripcion);
        DObligatorio.DataBind();
        Utilidades.SelectInDropDown(DObligatorio, info.Extra);
        BAceptarR.Enabled = Usuario.GetInstance().CanUpdate();
    }
    // colores
    protected void BAceptarL_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = (string)ViewState["color"];

            query["nombre"] = DCModelo.SelectedValue;
            query["descripcion"] = TColor.Text;
            query["szParametro1"] = TReferenciaColor.Text;

            if (string.IsNullOrEmpty(id))
            {
                query["parametro1"] = LMarcas.SelectedValue;
                query["nReservado"] = ((int)Shared.Tipos.Colores).ToString();
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.Colores);
            LMensaje.Text = DCModelo.SelectedItem.Text + " editado.";
            GColores.DataBind();
            BCancelarL_Click(sender, e);
        }
    }
    protected void BCancelarL_Click(object sender, EventArgs e)
    {
        GColores.SelectedIndex = -1;
        ViewState["color"] = null;
        DCModelo.SelectedIndex = 0;
        TColor.Text = "";
        TReferenciaColor.Text = "";
        BAceptarL.Enabled = Usuario.GetInstance().CanInsert();
    }
    protected void GColores_SelectedIndexChanged(object sender, EventArgs e)
    {
        DCModelo.Focus();
        Shared info = Shared.Get(GColores.DataKeys[GColores.SelectedIndex].Value.ToString());
        ViewState["color"] = info.Id;
        Utilidades.SelectInDropDown(DCModelo, info.Nombre);
        TColor.Text = info.Descripcion;
        TReferenciaColor.Text = info.szParametro1;
        BAceptarL.Enabled = Usuario.GetInstance().CanUpdate();
    }
    // imeis
    protected void BAceptarI_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        LMensaje.Text = "";
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = (string)ViewState["imei"];

            query["nombre"] = TIMEI2.Text;
            query["parametro1"] = DIModelo.SelectedValue;

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ((int)Shared.Tipos.Imeis).ToString();
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.Imeis);
            LMensaje.Text = DIModelo.SelectedItem.Text + " editado.";
            GIMEIs.DataBind();
            BCancelarI_Click(sender, e);
        }
    }

    protected void BCancelarI_Click(object sender, EventArgs e)
    {
        GIMEIs.SelectedIndex = -1;
        ViewState["imei"] = null;
        DIModelo.SelectedIndex = 0;
        TIMEI2.Text = "";
        BAceptarI.Enabled = Usuario.GetInstance().CanInsert();
    }

    protected void GIMEIs_SelectedIndexChanged(object sender, EventArgs e)
    {
        DIModelo.Focus();
        Shared info = Shared.Get(GIMEIs.DataKeys[GIMEIs.SelectedIndex].Value.ToString());
        ViewState["imei"] = info.Id;
        Utilidades.SelectInDropDown(DIModelo, info.parametro1);
        TIMEI2.Text = info.Nombre;
        BAceptarI.Enabled = Usuario.GetInstance().CanUpdate();
    }


    // repuestos
    protected void BAceptarR2_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("shared");
            string id = (string)ViewState["repuesto2"];

            query["nombre"] = DModelos2.SelectedValue;
            query["descripcion"] = DCReparacion2.SelectedValue;
            query["extra"] = DObligatorio2.SelectedValue;

            if (string.IsNullOrEmpty(id))
            {
                query["nReservado"] = ((int)Shared.Tipos.RepuestosObligatoriosCR).ToString();
                query["parametro1"] = LMarcas.SelectedValue;
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.RepuestosObligatoriosCR);
            LMensaje.Text = DModelos2.SelectedItem.Text + " editado.";
            GRepuestos2.DataBind();
            BCancelarR2_Click(sender, e);
        }
    }

    protected void BCancelarR2_Click(object sender, EventArgs e)
    {
        GRepuestos2.SelectedIndex = -1;
        ViewState["repuesto2"] = null;
        DModelos2.SelectedIndex = 0;
        DObligatorio2.DataBind();
        try { DObligatorio2.SelectedIndex = 0; } catch { }
        DCReparacion2.SelectedIndex = 0;
        BAceptarR2.Enabled = Usuario.GetInstance().CanInsert();
    }

    protected void GRepuestos2_SelectedIndexChanged(object sender, EventArgs e)
    {
        DModelos2.Focus();
        Shared info = Shared.Get(GRepuestos2.DataKeys[GRepuestos2.SelectedIndex].Value.ToString());
        ViewState["repuesto2"] = info.Id;
        Utilidades.SelectInDropDown(DModelos2, info.Nombre);
        Utilidades.SelectInDropDown(DCReparacion2, info.Descripcion);
        DObligatorio2.DataBind();
        Utilidades.SelectInDropDown(DObligatorio2, info.Extra);
        BAceptarR2.Enabled = Usuario.GetInstance().CanUpdate();
    }

    protected void BEliminar_Click(object sender, EventArgs e)
    {
        using (CConector conector = new CConector())
        {
            Query query = new Query("shared");
            string id = LMarcas.SelectedValue;

            query["szReservado"] = "-1";

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1) {
                LMensaje.Text = conector.LastError;
                return;
            }

            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.Marcas);
            ((ing)Master).SetResultado(TNombre.Text + " eliminada.");
        }
    }
}
