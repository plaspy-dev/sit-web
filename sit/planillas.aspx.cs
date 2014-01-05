using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class sit_planillas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            TInicio.Text = Query.GetFromMySQLDate(DateTime.Now.AddHours(-8), true);
            TFin.Text = Query.GetFromMySQLDate(DateTime.Now, true);
        }
    }
    protected void BRealizar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

    }
}
