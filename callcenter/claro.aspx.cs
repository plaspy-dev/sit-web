using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class callcenter_claro : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        if (!IsPostBack)
        {
            TDesde.Text = THasta.Text = DateTime.Now.ToShortDateString();
            TDesde.Text += " 00:00";
            THasta.Text += " 23:59";
            if (((ing)Master).RestoreState())
            {
                BBuscar_Click(sender, e);
            }
        }
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        GResultados.Visible = true;
        ((ing)Master).SetPrintFile(Utilidades.GetRowsCount(GResultados, LTotal) == 0 ? null : "claro.html", true);
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        PrintEventArgs print = (PrintEventArgs)e;
    }
}
