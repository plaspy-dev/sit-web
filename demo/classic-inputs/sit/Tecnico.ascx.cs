using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class sit_Tecnico : System.Web.UI.UserControl
{
    [CssClassProperty]
    public string CssClass
    {

        get { return TTecnico.CssClass; }
        set { TTecnico.CssClass = value; }
    }

    public bool ReadOnly
    {
        get { return TTecnico.ReadOnly; }
        set { TTecnico.ReadOnly = TTecnicoID.ReadOnly = value; }
    }

    public string IdTecnico
    {
        set
        {
            TTecnico.Text = "";
            TTecnicoID.Text = "";
            if (!string.IsNullOrEmpty(value))
            {
                TTecnicoID.Text = value;
                TTecnico.Text = CUsuario.GetNombre(value);
            }
        }
        get { return TTecnicoID.Text; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.ClientScript.IsClientScriptIncludeRegistered("tecnicoSimple"))
            Page.ClientScript.RegisterClientScriptInclude("tecnicoSimple", ResolveUrl("~/sit/tecnico.ascx.js"));
        Page.ClientScript.RegisterClientScriptBlock(typeof(string), "tecnico" + ID, "initTecnico('" + TTecnico.ClientID + "', '" + TTecnicoID.ClientID + "');", true);
    }
}
