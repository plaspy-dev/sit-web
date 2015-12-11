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
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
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
        GTelefonos.Visible= GNombres.Visible= GRepuestos.Visible = GMIN.Visible = GIMEI.Visible = GDocumento.Visible = false;
        grid.Visible = true;
        ((ing)Master).SetPrintFilePost(
            GridUtils.GetRowsCount(grid, LResultados) > 0 
            ? "busquedas.html"
            : null
            );
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        LT.Text = Title = "IMEI";
        LCampos.Text = string.Format("IMEI: <b>{0}</b>", TIMEI.Text);
        TDocumento.Text = TMIN.Text = TRepuestos.Text = TNombre.Text= "";
        Update(GIMEI);
    }
    protected void BDocumento_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        LT.Text = Title = "Documento";
        LCampos.Text = string.Format("Documento: <b>{0}</b>", TDocumento.Text);
        TIMEI.Text = TMIN.Text = TRepuestos.Text = TNombre.Text = "";
        Update(GDocumento);
    }
    protected void BMIN_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        LT.Text = Title = "MIN";
        LCampos.Text = string.Format("MIN: <b>{0}</b>", TMIN.Text);
        TIMEI.Text = TDocumento.Text = TRepuestos.Text = TNombre.Text = "";
        Update(GMIN);
    }
    protected void BNombre_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        LT.Text= Title = "Nombre";
        LCampos.Text = string.Format("Nombre: <b>{0}</b>", TNombre.Text);
        TIMEI.Text = TDocumento.Text = TMIN.Text = TRepuestos.Text = "";
        Update(GNombres);
    }
    protected void BRepuestos_Click(object sender, EventArgs e)
    {
        LT.Text = Title = "Repuestos";
        LCampos.Text = string.Format("Marca: <b>{0}</b><br/>Modelo: <b>{1}</b><br/>Repuesto: <b>{2}</b>", DMarcas.SelectedItem.Text, DModelos.SelectedItem.Text, TRepuestos.Text);
        TIMEI.Text = TDocumento.Text = TMIN.Text = TNombre.Text = "";
        Update(GRepuestos);
    }

    protected void BTelefonos_Click(object sender, EventArgs e) {

        TIMEI.Text = TDocumento.Text = TMIN.Text = TRepuestos.Text = TNombre.Text = "";
        LT.Text = Title = "Teléfonos";
        LCampos.Text = string.Format("Marca: <b>{0}</b>", DMarcas2.SelectedItem.Text);
        Update(GTelefonos);
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        LT.Visible =
        LCampos.Visible = true;

        PrintEventArgs print = (PrintEventArgs)e;
        print.Contenido
            .Replace("$szFechaActual$", DateTime.Now.ToString())
            ;
    }
}
