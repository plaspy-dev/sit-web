using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class estadisticas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            THasta.Text = DateTime.Now.ToShortDateString();
            TDesde.Text = DateTime.Now.AddMonths(-1).ToShortDateString();

            // BSinReparar_Click(sender, e);
            ((ingreso)Master).SetExcel(GOrdenes);
        }
    }
    protected void BSinReparar_Click(object sender, EventArgs e)
    {
        RAlertas.Visible = CAgrupar.Checked;
        GOrdenes.Visible = !CAgrupar.Checked;
    }
    protected void BSinReclamar_Click(object sender, EventArgs e)
    {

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
}
