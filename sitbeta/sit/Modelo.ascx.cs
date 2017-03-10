using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class sit_Modelo : System.Web.UI.UserControl
{
    [CssClassProperty]
    public string CssClass {

        get { return TModelo.CssClass; }
        set { TModelo.CssClass = value; }
    }

    public bool AutoPostBack {
        get { return TModelo.AutoPostBack; }
        set { TModelo.AutoPostBack = value; }
    }

    public bool ReadOnly {
        get { return TModelo.ReadOnly; }
        set { TModelo.ReadOnly = TModeloID.ReadOnly = value; }
    }

    public event EventHandler TextChanged;

    public string IdModelo
    {
        set
        {
            TModelo.Text = "";
            TModeloID.Text = "";
            if (!string.IsNullOrEmpty(value))
            {
                Shared modelo = Shared.Get(value);
                TModeloID.Text = modelo.Id;
                TModelo.Text = modelo.Nombre + " - " + modelo.Descripcion;
            }
        }
        get { return TModeloID.Text; }
    }

    public string ModeloName {
        get {
            return TModelo.Text;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.ClientScript.IsClientScriptIncludeRegistered("modeloSimple"))
            Page.ClientScript.RegisterClientScriptInclude("modeloSimple",SDG.Componentes.HtmlUtil.GetAbsoluteURLVersion("~/sit/modelo.js"));
        Page.ClientScript.RegisterClientScriptBlock(typeof(string), "modelo" + ID, "initModelo('" + TModelo.ClientID + "', '" + TModeloID.ClientID + "');", true);
    }
    
    protected void TModelo_TextChanged(object sender, EventArgs e)
    {
        if (TextChanged != null)
            TextChanged(sender, e);
    }
}
