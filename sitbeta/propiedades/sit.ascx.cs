using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class propiedades_sit : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            Page.ClientScript.RegisterClientScriptBlock(typeof(string), "modificacionesI", "$(function() { if($('#" + IL.ClientID + "').is(':visible')) $('#" + BUpdate.ClientID + "').click(); });", true);
        }
    }

    protected void BUpdate_Clicked(object sender, EventArgs e) {
        
        BUpdate.Visible = false;
        IL.Visible = false;

        SModificaciones.SelectParameters["ods"].DefaultValue =
                SImpresiones.SelectParameters["ods"].DefaultValue =
                SCorrecciones.SelectParameters["ods"].DefaultValue =
                SActualizaciones.SelectParameters["ods"].DefaultValue =
                SResumen.SelectParameters["ods"].DefaultValue = Request.QueryString["ods"];

        DResumen.DataBind();
        GModificaciones.DataBind();
        GCorrecciones.DataBind();
        GImpresiones.DataBind();
        
        DResumen.Visible = true;
        PModificaciones.Visible = GModificaciones.Rows.Count > 0;
        PImpresiones.Visible = GImpresiones.Rows.Count > 0;
        PCorrecciones.Visible = GCorrecciones.Rows.Count > 0;

        if (CUsuario.GetInstance().Grupo == 0) { // solo los administradores
            GActualizaciones.DataBind();
            PActualizaciones.Visible = GActualizaciones.Rows.Count > 0;
        }
        ScriptManager.RegisterClientScriptBlock(UM, UM.GetType(), "updatesize", "$('#apropiedades').parent().css('min-width', $('#apropiedades').next().width());", true);
    }

    protected void GModificaciones_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex != -1)
        {
            if (e.Row.DataItem!=null && DataBinder.Eval(e.Row.DataItem, "id").ToString() == Request.QueryString["modid"])
                e.Row.CssClass = "GridSelRow";
        }
    }
    protected void GActualizaciones_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex != -1) {
            HyperLink hyperlink= (HyperLink) e.Row.FindControl("H");
            ESB.NombreWebService servicio= (ESB.NombreWebService)Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "tipo"));
            hyperlink.Text = ESB.GetNombreServicio(servicio);
            switch (DataBinder.Eval(e.Row.DataItem, "nResultado").ToString()) { 
                case "0":
                    break;
                case "": // no hay respuesta
                    hyperlink.BackColor = Color.Yellow;
                    break;
                default:
                    hyperlink.BackColor = Color.Red;
                    hyperlink.ForeColor = Color.White;
                    break;
            }
        }
    }
}
