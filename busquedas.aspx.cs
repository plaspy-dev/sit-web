using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class busquedas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack) {
            Usuario usuario= Usuario.GetUsuario();
            PNombre.Visible = usuario.CanAdmin();
            CBusquedaCompleta.Visible = usuario.CanAdmin() || usuario.GetGrupo() == 4114;

            for (int i = 2; i < GMIN.Columns.Count; i++)
                GMIN.Columns[i].Visible = usuario.GetGrupo() == 4114 || usuario.CanAdmin();
        }
    }
    protected void Update(GridView grid) {

        if(CBusquedaCompleta.Checked) {
            
            CConector conector= new CConector();
            string algo= conector.QueryString("SELECT nombre FROM shared WHERE nReservado=22;");

            SqlDataSource sds = (SqlDataSource)Utilidades.FindControlForId(this.Controls, grid.DataSourceID);
            TablasH tablas= new TablasH(new CConector());
            sds.SelectCommand = tablas.BuildFullQuery(sds.SelectCommand);
        }
        GNombres.Visible= GListar.Visible = GRepuestos.Visible = GMIN.Visible = GIMEI.Visible = GDocumento.Visible = false;
        grid.Visible = true;
        Utilidades.GetRowsCount(grid, LResultados);
        ((ingreso)Master).SetExcel(grid);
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
