using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class administrador_marca : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) { 

        }
    }
    protected void LMarcas_SelectedIndexChanged(object sender, EventArgs e)
    {
        PTab.Visible = true;
        Shared marca= Shared.Get(LMarcas.SelectedValue);
        TNombre.Text= marca.Nombre;
        TIMEI.Text = marca.Descripcion.Split('?')[0];
        TEstadoFinal.Text = marca.Descripcion.Split('?')[1];
        TPropiedades.Text = marca.szReservado;
        CFactura.Checked = marca.parametro1==1;

        ((ing)Master).SetModificacion(LMarcas.SelectedValue);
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
            query["parametro1"] = CFactura.Checked ? "1" : "";

            if (string.IsNullOrEmpty(id))
            {
                int res= conector.QueryMod(query.GetInsert(), true);
                if (res == -1) {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
                id = res.ToString();
            } else { 
                if(conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id)))==-1) {
                    LMensaje.Text = conector.GetLastError();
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
            query["extra"] = TValor.Text.Replace("$", "").Replace(",", "");

            if (string.IsNullOrEmpty(id))
            {
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.GetLastError();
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
        TModelo.Text = 
        TReferencia.Text = 
        TValor.Text = "";
        COculto.Checked = false;
    }

    protected void GModelos_SelectedIndexChanged(object sender, EventArgs e)
    {
        Shared info = Shared.Get(GModelos.DataKeys[GModelos.SelectedIndex].Value.ToString());
        ViewState["modelo"] = info.Id;
        TModelo.Text = info.Nombre;
        TReferencia.Text = info.Descripcion;
        TValor.Text = info.Extra;
        COculto.Checked = info.szReservado == "-2";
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

            if (string.IsNullOrEmpty(id))
            {
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.Sintomas);
            LMensaje.Text = TSintoma.Text + " editado.";
            GSintomas.DataBind();
            BCancelarS_Click(sender, e);
        }
    }
    protected void BCancelarS_Click(object sender, EventArgs e)
    {
        GSintomas.SelectedIndex = -1;
        ViewState["sintoma"] = null;
        TSintoma.Text =
            TDescripcion2.Text =
            TDescripcion.Text = "";
    }
    protected void GSintomas_SelectedIndexChanged(object sender, EventArgs e) {
        Shared info = Shared.Get(GSintomas.DataKeys[GSintomas.SelectedIndex].Value.ToString());
        ViewState["sintoma"] = info.Id;
        TSintoma.Text = info.Nombre;
        TDescripcion.Text = info.Descripcion;
        TDescripcion2.Text = info.Extra;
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
            query["parametro2"] = DCEstadoF.SelectedValue;
            query["szReservado"] = LMarcas.SelectedValue;
            query["parametro1"] = LMarcas.SelectedValue;

            if (string.IsNullOrEmpty(id))
            {
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
            }
            if (conector.InsertModificacionWeb(LMarcas.SelectedValue) == -1)
                return;

            conector.Commit();
            Shared.Remove(id);
            Shared.Remove(Shared.Tipos.CodigosReparacion);
            LMensaje.Text = TCodigo.Text + " editado.";
            GCodigos.DataBind();
            BCancelarC_Click(sender, e);
        }
    }

    protected void BCancelarC_Click(object sender, EventArgs e)
    {
        GCodigos.SelectedIndex = -1;
        ViewState["codigo"] = null;
        TCodigo.Text = 
        TCDescripcion.Text = 
        TCCodigo.Text = 
        TCNivel.Text = "";
        DCEstadoF.SelectedIndex = 0;
    }

    protected void GCodigos_SelectedIndexChanged(object sender, EventArgs e)
    {
        Shared info = Shared.Get(GCodigos.DataKeys[GCodigos.SelectedIndex].Value.ToString());
        ViewState["codigo"] = info.Id;
        TCodigo.Text = info.Nombre;
        TCDescripcion.Text = info.Descripcion.Split('?')[0];
        TCCodigo.Text = info.Extra;
        TCNivel.Text = "";
        try { TCNivel.Text = info.Descripcion.Split('?')[1]; } catch { }
        DCEstadoF.SelectedIndex = 0;
        if(info.parametro2.HasValue)
            Utilidades.SelectInDropDown(DCEstadoF, info.parametro2.Value);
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

            if (string.IsNullOrEmpty(id))
            {
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
                id = res.ToString();
            }
            else
            {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.GetLastError();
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
        CEFactura.Checked = false;
    }
    protected void GEstados_SelectedIndexChanged(object sender, EventArgs e)
    {
        Shared info = Shared.Get(GEstados.DataKeys[GEstados.SelectedIndex].Value.ToString());
        ViewState["estado"] = info.Id;
        Utilidades.SelectInDropDown(DEEstadoF, info.Nombre);
        TEParametros.Text = info.Descripcion;
        CEFactura.Checked = info.parametro1.ToString() == "1";
    }
    // ubicaciones
    protected void BAceptarU_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
    }
    protected void BCancelarU_Click(object sender, EventArgs e)
    {
    }
    protected void GUbicaciones_SelectedIndexChanged(object sender, EventArgs e)
    {
    }
    // repuestos
    protected void BAceptarR_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
    }
    protected void BCancelarR_Click(object sender, EventArgs e)
    {
    }
    protected void GRepuestos_SelectedIndexChanged(object sender, EventArgs e)
    {
    }
    // colores
    protected void BAceptarL_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
    }
    protected void BCancelarL_Click(object sender, EventArgs e)
    {
    }
    protected void GColores_SelectedIndexChanged(object sender, EventArgs e)
    {
    }
    // imeis
    protected void BAceptarI_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
    }
    protected void BCancelarI_Click(object sender, EventArgs e)
    {
    }
    protected void GIMEIs_SelectedIndexChanged(object sender, EventArgs e)
    {
    }
}
