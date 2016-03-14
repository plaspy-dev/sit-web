using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Data;

public partial class almacen_ods : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            BAceptar.Enabled = usuario.CanInsert();
            GRepuestos.Columns[2].Visible = usuario.CanDelete();

            if (string.IsNullOrEmpty(Request.QueryString["ods"]))
                return;

            TODS.Text = Request.QueryString["ods"];
            using (CConector conector = new CConector()) {

                Query query = new Query("telefono");

                query += "modelo";

                MySqlDataReader reader= conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    Shared modelo = Shared.Get(reader["modelo"].ToString());
                    Shared marca = Shared.Get(modelo.parametro1.ToString());
                    LTelefono.Text = marca.Nombre + " - " + modelo.Nombre;
                } else {
                    LODS.Text = "No se encontro la ODS " + TODS.Text;
                    return;
                }
                query = new Query("empleados");

                query += "tecnico";

                reader= conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read()) {
                    LTecnico.Text = CUsuario.GetNombre(reader["tecnico"].ToString());
                }

                query = new Query("fechas");

                query += "reparacion";
                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    ViewState["reparacion"] = reader["reparacion"].ToString();
                }

                query = new Query("descripcion");

                query += "PropiedadesEx";
                query += "estado";

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read()) {
                    Shared estado = null;
                    string[] estadof = reader["PropiedadesEx"].ToString().Split('?');
                    if (estadof.Length > 0 && estadof[0].Length > 0) {
                        estado = Shared.Get(estadof[0]);
                        ViewState["estadof"] = 1;
                        // BAceptar.Enabled = usuario.CanAdmin();
                    } else {
                        estado = Shared.Get(reader["estado"].ToString());
                    }
                    if(estado!=null && !string.IsNullOrEmpty(estado.Id))
                        LEstado.Text = estado.Nombre;
                }

                PD.Visible = true;

                ((ing)Master).SetParametros("?ods=" + TODS.Text);
                ((ing)Master).SetModificacion(TODS.Text);
                ViewState["ods"] = TODS.Text;
            }
        }
    }

    protected void BBuscar_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            string ods = (string)ViewState["ods"];
            List<string> entregadopor = new List<string>();

            for (int i = 0; i < GRepuestos.Rows.Count; i++)
            {
                Query query = new Query("solicitud_items");

                CheckBox check = (CheckBox)GRepuestos.Rows[i].FindControl("C");
                CheckBox checkLegalizacion = (CheckBox)GRepuestos.Rows[i].FindControl("L");
                CheckBox checkCambio = (CheckBox)GRepuestos.Rows[i].FindControl("A");
                DropDownList drop = (DropDownList)GRepuestos.Rows[i].FindControl("D");
                bool update = false;
                bool copy = false;

                entregadopor.Add(GRepuestos.DataKeys[i].Values["entregadopor"].ToString());

                if (check.Checked && string.IsNullOrEmpty(GRepuestos.DataKeys[i].Values["entrega"].ToString()))
                {
                    query["entregadopor"] = usuario.Id;
                    query["entrega"] = "SYSDATE()";
                    update = true;
                }
                else if (!check.Checked && !string.IsNullOrEmpty(GRepuestos.DataKeys[i].Values["entrega"].ToString()))
                {
                    query["entregadopor"] = "";
                    query["entrega"] = "";
                    update = true;
                }
                if (drop.SelectedValue != GRepuestos.DataKeys[i].Values["motivodevolucion"].ToString() || (checkCambio.Enabled && checkCambio.Checked)) {
                    query["motivodevolucion"] = drop.SelectedValue;
                    query["devuelto"] = string.IsNullOrEmpty(drop.SelectedValue) ? "" : "SYSDATE()";
                    query["removido"] = "SYSDATE()";
                    Shared motivo= Shared.Get(drop.SelectedValue);
                    copy= motivo.parametro1 == 1 && checkCambio.Enabled && checkCambio.Checked;
                    update = true;
                }
                if (checkLegalizacion.Checked && string.IsNullOrEmpty(GRepuestos.DataKeys[i].Values["legalizado"].ToString())) {
                    query["legalizado"] = "SYSDATE()";
                    update = true;
                } else if (!checkLegalizacion.Checked && !string.IsNullOrEmpty(GRepuestos.DataKeys[i].Values["legalizado"].ToString())) {
                    query["legalizado"] = "";
                    update = true;
                }

                if (update)
                {
                    if (conector.QueryMod(query.GetUpdate("ods={0} AND repuesto={1} AND removido={2}"
                        , Query.GetValor(ods)
                        , Query.GetValor(GRepuestos.DataKeys[i].Values["repuesto"])
                        , Query.GetValor(GRepuestos.DataKeys[i].Values["removido"])
                        )) == -1) {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                if (copy && string.IsNullOrEmpty((string)ViewState["reparacion"])) { // copiamos otra vez el repuesto y hacemos la solicitud en caso que el telefono no haya sido reparado.

                    query = new Query("solicitud_items");

                    query["ods"] = ods;
                    query["repuesto"] = GRepuestos.DataKeys[i].Values["repuesto"];
                    query["removido"] = "0000-00-00 00:00:00";
                    query["fecha"] = "SYSDATE()";
                    query["entregadopor"] = usuario.Id;
                    query["entrega"] = "SYSDATE()";
                    query["solicitante"] = GRepuestos.DataKeys[i].Values["solicitante"];

                    if (conector.QueryMod(query.GetInsert()) == -1) {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
            }

            if (conector.InsertModificacionWeb(ods) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            conector.Commit();
            foreach (string ent in entregadopor) 
                CUsuario.CleanDevolucion(ent);
            ((ing)Master).SetParametros("?ods=" + TODS.Text);
            ((ing)Master).SetResultado("ODS " + TODS.Text + " editada.");
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void GRepuestos_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow) {
            if (GRepuestos.DataKeys[e.Row.RowIndex].Values["removido"].ToString() != "0000-00-00 00:00:00") {
                e.Row.CssClass += " deleted";
            }
            if (GRepuestos.DataKeys[e.Row.RowIndex].Values["solicitud_devolucion"].ToString() != "" 
                && GRepuestos.DataKeys[e.Row.RowIndex].Values["motivodevolucion"].ToString()=="") {
                e.Row.CssClass += " devolucion";
            }
        }
    }

    protected void GRepuestos_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        using (CConector conector = new CConector()) {
            Query query = new Query("solicitud_items");

            if (conector.QueryMod(query.GetDelete("ods={0} AND repuesto={1} AND removido={2}", Query.GetValor(ViewState["ods"]), Query.GetValor(e.Keys["repuesto"]), Query.GetValor(e.Keys["removido"]))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }
            GRepuestos.DataBind();
        }
    }

    protected void D_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList drop = (DropDownList)sender;
        CheckBox check= (CheckBox) drop.Parent.FindControl("A");
        Shared motivo = Shared.Get(drop.SelectedValue);
        check.Enabled = motivo.parametro1 == 1 && string.IsNullOrEmpty((string)ViewState["reparacion"]);
    }
}