using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Configuration;
using Amazon.S3.Transfer;

public partial class administrador_usuario : System.Web.UI.Page
{
    public const int MaxEquiposRegistrados = 4;

    protected void Page_Load(object sender, EventArgs e)
    {
        SEstadosCall.SelectCommand = SEstadosCall.SelectCommand.Replace("@estados", Configuracion.GetEstados());
        if(!IsPostBack) {
            TNombres.Focus();
            CUsuario usuario = (CUsuario) Usuario.GetUsuario();

            BAceptar.Enabled = usuario.CanInsert();
            GUsuarios.Columns[1].Visible = usuario.CanDelete();
            GUsuarios.Columns[0].Visible = usuario.CanUpdate();

            TExpira.Text = DateTime.Now.AddDays(90).ToShortDateString();

            List<CUsuario.Horario> horario = new List<CUsuario.Horario>();
            for (int i = 0; i < 7; i++)
                horario.Add(new CUsuario.Horario(i));

            RHorario.DataSource = horario;
            RHorario.DataBind();

            PVersion.Visible = usuario.CanAdmin() && Request.Url.ToString().Contains("beta");
            if (!usuario.CanAdmin()) {
                foreach (ListItem item in DGrupos.Items) {
                    if (item.Value == "0") {
                        DGrupos.Items.Remove(item);
                        break;
                    }
                }
            }

            if (!string.IsNullOrEmpty(Request.QueryString["uid"])) {

                using (CConector conector = new CConector())
                {

                    Query query = new Query("usuarios");

                    query += "id";
                    query += "grupo";
                    query += "nombre";
                    query += "login";
                    query += "vigencia";
                    query += "ucambio";
                    query += "documento";
                    query += "expira";
                    query += "archivo";
                    query += "nuevo_computador";
                    query += "descripcion";
                    query += "estados";
                    query += "marcas";
                    query += "version";
                    query += "laboratorio";

                    MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(Request.QueryString["uid"])));
                    if (reader != null && reader.Read())
                    {
                        BAceptar.Enabled = usuario.CanUpdate();
                        RContrasena.Enabled = false;
                        ViewState["id"] = reader["id"].ToString();

                        DGrupos.DataBind();
                        if (!Utilidades.SelectInDropDown(DGrupos, reader["grupo"])) 
                            Response.Redirect("~/administrador/usuario.aspx");
                        Utilidades.SelectInDropDown(DCAC, reader["descripcion"].ToString().Split(',')[0]);
                        Utilidades.SelectInDropDown(DLaboratorio, reader["laboratorio"]);
                        TNombres.Text = reader["nombre"].ToString();
                        TUsuario.Text = reader["login"].ToString();
                        TExpira.Text = Query.GetFromMySQLDate(reader["vigencia"]);
                        CCambiar.Checked = reader["ucambio"].ToString().Length == 0;

                        string temp = reader["estados"].ToString();
                        string[] estados = null;
                        if (!string.IsNullOrEmpty(temp))
                            estados = temp.Split(',');

                        LEstadosCall.DataBind();
                        foreach (ListItem item in LEstadosCall.Items)
                        {
                            if (estados == null || estados.Contains(item.Value))
                                item.Selected = true;
                        }

                        string[] marcas = reader["marcas"].ToString().Split(',');
                        LMarcas.DataBind();
                        foreach (ListItem item in LMarcas.Items)
                        {
                            item.Selected = marcas.Contains(item.Value);
                        }

                        TDocumento.Text = reader["documento"].ToString();
                        TDiasExpiracion.Text = reader["expira"].ToString();
                        CExpira.Checked = TDiasExpiracion.Text.Length > 0 && TDiasExpiracion.Text != "0";
                        if (!CExpira.Checked)
                            TDiasExpiracion.Text = "30";
                        CArchivo.Checked = reader["archivo"].ToString() == "1";
                        CEquipo.Checked = reader["nuevo_computador"].ToString() == "1";
                        DVersion.SelectedValue = reader["version"].ToString();

                        LCACs.DataBind();
                        foreach (string cac in reader["descripcion"].ToString().Split(','))
                        {
                            if (cac != DCAC.SelectedValue)
                            {
                                ListItem item = LCACs.Items.FindByValue(cac);
                                if (item != null)
                                    item.Selected = true;
                            }
                        }


                        horario = new List<CUsuario.Horario>();
                        for (int i = 0; i < 7; i++)
                        {
                            CUsuario.Horario info = new CUsuario.Horario(i);
                            info.Activo = false;
                            horario.Add(info);
                        }

                        CTodosLosDias.Checked = true;


                        query = new Query("usuariosh");

                        query += "dia";
                        query += "entrada";
                        query += "salida";

                        reader = conector.Query(query.GetSelect("usuario=" + Query.GetValor(ViewState["id"].ToString())));
                        if (reader != null)
                        {
                            while (reader.Read())
                            {

                                CTodosLosDias.Checked = false;
                                CUsuario.Horario info = horario[Convert.ToInt32(reader["dia"])];
                                info.Activo = true;
                                info.Desde = reader["entrada"].ToString();
                                info.Hasta = reader["salida"].ToString();
                            }
                        }

                        if (CTodosLosDias.Checked)
                        {
                            for (int i = 0; i < 7; i++)
                                horario[i].Activo = true;
                        }

                        RHorario.DataSource = horario;
                        RHorario.DataBind();

                        GEquipos.DataSource = UsuarioEquipo.GetEquipos(ViewState["id"].ToString());
                        GEquipos.DataBind();

                        if(S3Bucket.GetMetaData(S3Bucket.CarpetaFirmas + "/" + ViewState["id"].ToString() + ".jpg")!= null)
                            HFirma.NavigateUrl = "~/ODS/Firma/" + ViewState["id"].ToString() + ".jpg";

                        conector.QueryMod("USE mysql");
                        CEscritorio.Visible = conector.QueryString("SELECT User FROM user WHERE User=" + Query.GetValor(Crypt.GetMD5(TUsuario.Text).Substring(0, 15))).Length > 0;
                        ((ing)Master).SetModificacion(ViewState["id"].ToString());
                    }
                }
            }
        }
    }
    protected void GUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        Response.Redirect(Utilidades.GetUrl(Request.Url.AbsolutePath, "uid=" + GUsuarios.SelectedDataKey.Values["id"].ToString()));
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        LMensaje.Text = "";
        if (GEquipos.Rows.Count > MaxEquiposRegistrados || (CEquipo.Checked && GEquipos.Rows.Count == MaxEquiposRegistrados)) {
            LMensaje.Text = string.Format("Se ha alcanzado el máximo de equipos registrados ({0}). Por favor elimine los que ya no usa.", MaxEquiposRegistrados);
            return;
        }

        Query query = new Query("usuarios");
        using (CConector conector = new CConector())
        {
            string id = (string)ViewState["id"];
            string szQuery;
            string mensaje;
            conector.StartTransaction();

            // los cacs adicionales
            string cacs = DCAC.SelectedValue;
            foreach (ListItem item in LCACs.Items)
            {
                if (item.Selected && item.Value!=DCAC.SelectedValue)
                {
                    if (cacs.Length > 0)
                        cacs += ",";
                    cacs += item.Value;
                }
            }

            query["nombre"] = TNombres.Text;
            query["login"] = TUsuario.Text;
            query["grupo"] = DGrupos.SelectedValue;
            query["laboratorio"] = DLaboratorio.SelectedValue;
            query["documento"] = TDocumento.Text;
            query["expira"] = CExpira.Checked ? TDiasExpiracion.Text : "";
            query["archivo"] = CArchivo.Checked ? "1" : "";
            query["nuevo_computador"] = CEquipo.Checked ? "1" : "";
            query["vigencia"]= Query.GetMySQLDateFormat(TExpira.Text);
            query["descripcion"]= cacs;
            query["version"] = DVersion.SelectedValue;
            if (CCambiar.Checked)
                query["ucambio"] = "";
            if (FFirma.HasFile && FFirma.FileContent.Length > 0)
                query["hassignature"] = "1";

            string estados = "0";
            bool todos = true;
            foreach (ListItem item in LEstadosCall.Items)
            {
                if (item.Selected)
                    estados += "," + item.Value;
                else todos = false;
            }
            query["estados"] = todos ? "" : estados;

            string marcas = "";
            foreach (ListItem item in LMarcas.Items) {

                if (item.Selected) {
                    if (marcas.Length != 0)
                        marcas += ",";
                    marcas += item.Value;
                }
            }
            query["marcas"] = marcas;

            if (TContrasena.Text.Length > 0)
                query.AddCampo("contrasena", "PASSWORD(" + Query.GetValor(TContrasena.Text) + ")", false);

            if (string.IsNullOrEmpty(id))
            {
                szQuery = query.GetInsert();
                mensaje = TNombres.Text + " ingresado";
            }
            else
            {
                szQuery = query.GetUpdate("id=" + Query.GetValor(id));
                mensaje = TNombres.Text + " editado";
            }
            int res = conector.QueryMod(szQuery, true);
            if (res == -1)
                return;
            if (string.IsNullOrEmpty(id))
                id = res.ToString();
            if (conector.InsertModificacionWeb(id) == -1)
                return;


            // agregamos los horarios
            if (conector.QueryMod("DELETE FROM usuariosh WHERE usuario=" + Query.GetValor(id)) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }
            if (!CTodosLosDias.Checked)
            {
                Query horario = new Query("usuariosh");
                horario["usuario"] = id;
                for (int i = 0; i < RHorario.Items.Count; i++)
                {
                    CheckBox check = (CheckBox)RHorario.Items[i].FindControl("CDia");
                    if (check.Checked)
                    {
                        TextBox desde = (TextBox)RHorario.Items[i].FindControl("TDesde");
                        TextBox hasta = (TextBox)RHorario.Items[i].FindControl("THasta");

                        horario["dia"] = i.ToString();
                        horario["entrada"] = desde.Text.Split(':')[0];
                        horario["salida"] = hasta.Text.Split(':')[0];

                        if (conector.QueryMod(horario.GetInsert()) == -1)
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                }
            }


            if (CEscritorio.Visible && CEscritorio.Checked)
                conector.QueryMod("DROP USER " + Query.GetValor(Crypt.GetMD5(TUsuario.Text).Substring(0, 15)));

            conector.Commit();

            if (FFirma.HasFile && FFirma.FileContent.Length > 0) {

                try {
                    TransferUtility fileTransferUtility = new TransferUtility(S3Bucket.amazonS3Client);
                    fileTransferUtility.Upload(FFirma.FileContent, S3Bucket.BucketName + "/" + S3Bucket.CarpetaFirmas, id + ".jpg");
                } catch (Exception ex) {
                    LMensaje.Text = "<br/>Error subiendo la foto " + FFirma.FileName + ": " + ex.Message;
                    return;
                }
            }

            CUsuario.RemoveNombre(id);
            CUsuario.CleanDevolucion(id);
            CUsuario.CleanSignature(id);
            HttpRuntime.Cache.Remove("forceurl_" + id); // eliminamos la url obligatoria del usuario.

            query = new Query("chat_status");

            query["nombre"] = TNombres.Text;
            query["cac"] = DCAC.SelectedItem.Text;
            conector.QueryMod(query.GetUpdate("usuario=" + id));

            ((ing)Master).SetResultado(mensaje);
        }
    }
    protected void BFiltrar_Click(object sender, EventArgs e) {
        BFiltrar.Text= (DCAC.SelectedIndex>0 || DGrupos.SelectedIndex>0) ? "Filtrado" : "Filtrar";
    }
    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }
    protected void GEquipos_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        UsuarioEquipo.Remove(ViewState["id"].ToString(), GEquipos.DataKeys[e.RowIndex].Value.ToString());
        GEquipos.DataSource = UsuarioEquipo.GetEquipos(ViewState["id"].ToString());
        GEquipos.DataBind();
        e.Cancel = true;
    }
    protected void GUsuarios_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        foreach (GridViewRow row in GUsuarios.Rows) {
            if (GUsuarios.DataKeys[row.RowIndex].Values["id"].ToString() == Request.QueryString["uid"]) {
                GUsuarios.SelectedIndex= row.RowIndex;
                break;
            }
        }
    }
}
