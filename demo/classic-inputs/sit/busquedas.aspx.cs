using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using SDG.Web.UI.WebControls;

public partial class busquedas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT;
        if(!IsPostBack) {
            Usuario usuario= Usuario.GetUsuario();
            PNombre.Visible = usuario.CanAdmin();
            PRepuestos.Visible = usuario.CanInsert();

            for (int i = 2; i < GMIN.Columns.Count; i++)
                GMIN.Columns[i].Visible = usuario.GetGrupo() == 4114 || usuario.CanAdmin() || usuario.CanUpdate();

            GMIN.GetGridColumn("Observaciones reparación (CENTRO DE PRUEBA SIT)").Visible = usuario.CanInsert();
        }
    }

    protected void Update(GridView grid) {

        if(CBusquedaCompleta.Checked) {

            using (CConector conector = new CConector())
            {
                SqlDataSource sds = (SqlDataSource)Utilidades.FindControlForId(this.Controls, grid.DataSourceID);
                using (CConector conectort = new CConector())
                {
                    TablasH tablas = new TablasH();
                    sds.SelectCommand = tablas.BuildFullQuery(sds.SelectCommand);
                    if (grid == GDocumento || grid == GMIN || grid == GNombres || grid == GIMEI)
                        sds.SelectCommand += " ORDER BY ods";
                }
            }
        }
        GNombres.Visible= GListar.Visible = GRepuestos.Visible = GMIN.Visible = GIMEI.Visible = GDocumento.Visible = false;
        grid.Visible = true;
        GridUtils.GetRowsCount(grid, LResultados);
        // ((ing)Master).SetExcel(grid);
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        TDocumento.Text = TMIN.Text = TRepuestos.Text = TNombre.Text= "";
        Update(GIMEI);
    }
    protected void BDocumento_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        TIMEI.Text = TMIN.Text = TRepuestos.Text = TNombre.Text = "";
        Update(GDocumento);
    }
    protected void BMIN_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        TIMEI.Text = TDocumento.Text = TRepuestos.Text = TNombre.Text = "";
        Update(GMIN);
    }
    protected void BNombre_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        TIMEI.Text = TDocumento.Text = TMIN.Text = TRepuestos.Text = "";
        Update(GNombres);
    }
    protected void BRepuestos_Click(object sender, EventArgs e)
    {
        TIMEI.Text = TDocumento.Text = TMIN.Text = TNombre.Text = "";
        Update(GRepuestos);
    }
    protected void BListar_Click(object sender, EventArgs e)
    {
        TIMEI.Text = TDocumento.Text = TMIN.Text = TRepuestos.Text = TNombre.Text = "";
        Update(GListar);
    }
}
