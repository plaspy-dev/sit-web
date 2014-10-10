using System;
using System.Collections.Generic;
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
                SResumen.SelectParameters["ods"].DefaultValue = Request.QueryString["ods"];

        DResumen.DataBind();
        GModificaciones.DataBind();
        GCorrecciones.DataBind();
        GImpresiones.DataBind();
        
        DResumen.Visible = true;
        PModificaciones.Visible = GModificaciones.Rows.Count > 0;
        PImpresiones.Visible = GImpresiones.Rows.Count > 0;
        PCorrecciones.Visible = GCorrecciones.Rows.Count > 0;
    }

    protected void GModificaciones_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex != -1)
        {
            if (e.Row.DataItem!=null && DataBinder.Eval(e.Row.DataItem, "id").ToString() == Request.QueryString["modid"])
                e.Row.CssClass = "GridSelRow";
        }
    }
}
