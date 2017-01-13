using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Collections;
using SDG.Componentes;

public partial class fabricante_imei : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT;
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();

        
        string idmarcas = "-1";
        if (!usuario.CanAdmin()) {
            List<Shared> marcas = Shared.Get(Shared.Tipos.Marcas);
            foreach (Shared marca in marcas)
            {
                if (usuario.CanAccessMark(marca.Id)) {
                    idmarcas += "," + marca.Id;
                }
            }
        } else idmarcas = "0";

        SResultados.SelectCommand = SResultados.SelectCommand.Replace("@marca", idmarcas);

        if (!IsPostBack)
            LMensaje.Text = Request["mensaje"];
    }

    protected void Buscar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        GResultados.Visible = false;
        if (TIMEI.Text.Length == 0 && TMIN.Text.Length == 0 && TDocumento.Text.Length == 0)
            return;
        GResultados.Visible = true;
        ((ing)Master).SetPrintFilePost(
            GridUtils.GetRowsCount(GResultados, LMensaje) > 0
            ? "~/fabricante/busquedas.html"
            : null
            );
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        PrintEventArgs print = (PrintEventArgs)e;
        print.Contenido
            .Replace("$szFechaActual$", DateTime.Now.ToString())
            ;
    }
}
