using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class sit_estadisticas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        if (!IsPostBack)
        {
            THasta.Text = DateTime.Now.ToShortDateString();
            TDesde.Text = DateTime.Now.AddMonths(-1).ToShortDateString();

            // BSinReparar_Click(sender, e);
        }
    }
    protected void BSinReparar_Click(object sender, EventArgs e)
    {
        RAlertas.Visible = CAgrupar.Checked;
        GOrdenes.Visible = !CAgrupar.Checked;
        ((ing)Master).SetPrintFilePost("estadisticas.html");
    }
    
    protected Control GetControl(Control parent, string id)
    {
        for (int i = 0; i < parent.Controls.Count; i++)
        {
            if (parent.Controls[i].ID != null && parent.Controls[i].ID.IndexOf(id) != -1)
                return parent.Controls[i];
        }
        return null;
    }

    protected void OnClickBA(object sender, EventArgs e)
    {
        Button boton = (Button)sender;
        Control parent = boton.Parent;

        boton.Visible = false;

        Image img = (Image)GetControl(parent, "IL");
        if (img != null)
            img.Visible = false;


        GridView gr = (GridView)parent.FindControl("GO");
        gr.DataSourceID = "SO";
        gr.DataBind();
        gr.Visible = true;
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        PrintEventArgs print = (PrintEventArgs)e;
        GOrdenes.AllowPaging = false;
        GOrdenes.Visible = true;
    }
}
