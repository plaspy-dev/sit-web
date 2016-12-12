using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class sit_ctrl_warnings : System.Web.UI.UserControl
{
    protected List<Miscelaneos> _Alerts = new List<Miscelaneos>();
    public void AddAlert(string alert) {
        if (string.IsNullOrEmpty(alert))
            return;
        _Alerts.Add(new Miscelaneos("", alert));
        R.DataSource = _Alerts;
        R.DataBind();
    }
    protected void Page_Load(object sender, EventArgs e)
    {

    }
}