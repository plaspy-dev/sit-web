using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class busquedas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Update(GridView grid) {

        GNombres.Visible= GListar.Visible = GRepuestos.Visible = GMIN.Visible = GIMEI.Visible = GDocumento.Visible = false;
        grid.Visible = true;
        grid.DataBind();
        LResultados.Text= grid.Rows.Count + " Resultado";
        if (grid.Rows.Count != 1)
            LResultados.Text += "s";
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        Update(GIMEI);
    }
    protected void BDocumento_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        Update(GDocumento);
    }
    protected void BMIN_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        Update(GMIN);
    }
    protected void BNombre_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        Update(GNombres);
    }
    protected void BRepuestos_Click(object sender, EventArgs e)
    {
        Update(GRepuestos);
    }
    protected void BListar_Click(object sender, EventArgs e)
    {
        Update(GListar);
    }
}
