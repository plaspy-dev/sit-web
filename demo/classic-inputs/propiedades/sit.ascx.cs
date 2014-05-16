using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class propiedades_sit : System.Web.UI.UserControl
{
    public string ODS
    {
        set {
            SModificaciones.SelectParameters["ods"].DefaultValue=
                SImpresiones.SelectParameters["ods"].DefaultValue =
                SCorrecciones.SelectParameters["ods"].DefaultValue = 
                SResumen.SelectParameters["ods"].DefaultValue = value;

            DResumen.DataBind();
            GModificaciones.DataBind();
            GCorrecciones.DataBind();
            GImpresiones.DataBind();

            PModificaciones.Visible = GModificaciones.Rows.Count>0;
            PImpresiones.Visible = GImpresiones.Rows.Count>0;
            PCorrecciones.Visible = GCorrecciones.Rows.Count>0;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) { 

        }
    }
}
