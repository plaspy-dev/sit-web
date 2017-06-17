using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public partial class calidad_reclamacion : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {

            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            BAceptar.Enabled = usuario.CanInsert();
            GResultados.Columns[1].Visible = usuario.CanDelete();

            TODS.Focus();

            if (string.IsNullOrEmpty(Request.QueryString["ods"]))
                return;

            TODS.Text = Request.QueryString["ods"];

            using (CConector conector = new CConector())
            {
                Query query = new Query("telefono");

                query += "modelo";
                query += "compra";

                MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    Shared modelo = Shared.Get(reader["modelo"].ToString());
                    Shared marca = Shared.Get(modelo.parametro1.ToString());
                    LTelefono.Text = marca.Nombre + " - " + modelo.Nombre;
                }
                else
                {
                    LODS.Text = "No se encontro la ODS " + TODS.Text;
                    return;
                }

                DResultado.Focus();

                query = new Query("empleados");

                query += "tecnico";

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    LTecnico.Text = CUsuario.GetNombre(reader["tecnico"].ToString());
                }

                query = new Query("fechas");

                query += "reparacion";
                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    ViewState["reparacion"] = reader["reparacion"].ToString();
                }

                query = new Query("ods");

                query += "observacionUsuario";
                reader = conector.Query(query.GetSelect("numero=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    LObs.Text = reader["observacionUsuario"].ToString();
                }

                query = new Query("descripcion");

                query += "PropiedadesEx";
                query += "estado";
                query += "pendiente";

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    Shared estado = null;
                    string[] estadof = reader["PropiedadesEx"].ToString().Split('?');
                    if (estadof.Length > 0 && estadof[0].Length > 0)
                    {
                        LEstadoF.Text = estadof[1];
                        estado = Shared.Get(estadof[0]);
                    }
                    else
                    {
                        estado = Shared.Get(reader["estado"].ToString());
                        LEstadoF.Text = reader["pendiente"].ToString();
                    }
                    if (estado != null && !string.IsNullOrEmpty(estado.Id))
                        LEstado.Text = estado.Nombre;
                }
                PD.Visible = true;

                string id = Utilidades.QueryString(this, "id");

                if (!string.IsNullOrEmpty(id))
                {
                    query = new Query("revision_reclamacion");

                    query += "id";
                    query += "resultado";
                    query += "observaciones";

                    reader = conector.Query(query.GetSelect("id=" + Query.GetValor(id)));
                    if (reader != null && reader.Read())
                    {
                        ((ing)Master).SetModificacion(reader["id"].ToString());
                        ViewState["id"] = reader["id"].ToString();

                        TComentarios.Text = reader["observaciones"].ToString();
                        Utilidades.SelectInDropDown(DResultado, reader["resultado"]);
                        BAceptar.Enabled = usuario.CanUpdate();
                    }
                }

                GResultados.DataBind();
                PH.Visible= GResultados.Rows.Count > 0;

                ((ing)Master).SetParametros("?ods=" + TODS.Text);
                ViewState["ods"] = TODS.Text;
            }
        }
    }

    protected void TODS_TextChanged(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected void LBuscar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;

        Shared resultado = Shared.Get(DResultado.SelectedValue);
        if ((resultado.parametro1&1) == 1 && TComentarios.Text.Length == 0)
        {
            LMensaje.Text = "Por favor ingrese un comentario.";
            TComentarios.Focus();
            return;
        }

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();

            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            string ods = (string)ViewState["ods"];
            string id = (string)ViewState["id"];

            Query query = new Query("revision_reclamacion");

            if (DResultado.SelectedValue != "")
            {
                query["resultado"] = DResultado.SelectedValue;
                query["observaciones"] = TComentarios.Text;
                query["estado"]= (resultado.parametro1&2)==2 ? "1" : "";

                if (string.IsNullOrEmpty(id))
                {
                    query["ods"] = ods;
                    query["fecha"] = "SYSDATE()";
                    query["usuario"] = usuario.Id;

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

                if (conector.InsertModificacionWeb(id) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            conector.Commit();
            ((ing)Master).SetParametros("?ods=" + TODS.Text);
            ((ing)Master).SetResultado("ODS " + TODS.Text + " editada.");
        }
    }

    protected void GResultados_SelectedIndexChanged(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text + "&id=" + GResultados.SelectedDataKey.Values["id"].ToString());
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

}