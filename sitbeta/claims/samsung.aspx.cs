using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class claims_samsung : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            BBuscar_Click(sender, e);
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        GridUtils.GetRowsCount(GResultados, LTotal);
    }
}