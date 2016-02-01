using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class almacen_solicitudes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            TDesde.Text = Query.GetFromMySQLDate(DateTime.Now.AddHours(-6), true);
            THasta.Text = Query.GetFromMySQLDate(DateTime.Now, true);
        }
    }

    protected void BActualizar_Click(object sender, EventArgs e)
    {
        GResultados.DataBind();
    }
}