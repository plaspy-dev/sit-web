using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using SDG.Web.UI.WebControls;

public partial class callcenter_pendientes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        string estados = usuario["estados"];
        if (string.IsNullOrEmpty(estados))
            estados = Configuracion.GetEstados();

        SEstado.SelectCommand = SEstado.SelectCommand.Replace("@estados", Configuracion.GetEstados()).Replace("@usuario_estados", estados);
        SResultados.SelectCommand = SResultados.SelectCommand.Replace("@estados", Configuracion.GetEstados()).Replace("@usuario_estados", estados);
        if (!IsPostBack) {
            usuario.CheckURLCallCenter();

            ((ing)Master).SetPrintFile("pendientes.html", true);
            if (((ing)Master).RestoreState())
            {
                // quitamos el limite de 40 resultados
                SResultados.SelectCommand = SResultados.SelectCommand.Replace("LIMIT 40", "");
            }

            GResultados.GetGridColumn("Estado intermedio").Visible =
                GResultados.GetGridColumn("Estado final").Visible =
            LEstado.Visible=
            DEstado.Visible= usuario.CanAdmin();
            DEstado.DataBind();

            Utilidades.SelectInDropDown(DCAC, Conector.GetCookie("p_cac"));
            Utilidades.SelectInDropDown(DStatus, Conector.GetCookie("p_status"));
            if (usuario.CanAdmin())
                Utilidades.SelectInDropDown(DEstado, Conector.GetCookie("p_estado"));

            BBuscar_Click(sender, e);
        }
    }
    protected void BBuscar_Click(object sender, EventArgs e) {

        Conector.SetCookie("p_cac", DCAC.SelectedValue);
        Conector.SetCookie("p_estado", DEstado.SelectedValue);
        Conector.SetCookie("p_status", DStatus.SelectedValue);

        /*int total= Utilidades.GetRowsCount(GResultados);
        string totalreal;*/
        using (CConector conector = new CConector()) {
            Query query = new Query("seguimiento_telefonico_en_proceso");
            conector.QueryMod(query.GetDelete("fecha<DATE_ADD(SYSDATE(), INTERVAL -15 MINUTE)"));

            /*if (total == 40)
            {
                string consulta = SResultados.SelectCommand;
                int from = consulta.IndexOf("FROM");
                int ast = consulta.IndexOf("AS t");
                if (from != -1 && ast != -1)
                {
                    consulta = consulta.Substring(from + 4, ast - from)
                        .Trim()
                        .Replace("LIMIT 40", "")
                        .Replace("ORDER BY fechas.ingreso", "")
                        .Replace("ORDER BY seguimiento_telefonico.fecha", "")
                        .Trim()
                        .Replace(",fechas.ingreso AS fecha", " AS id")
                        .Replace(",seguimiento_telefonico.fecha", "")
                        ;
                    foreach (ControlParameter i in SResultados.SelectParameters)
                    {
                        DropDownList drop = (DropDownList)PBuscar.FindControl(i.ControlID);
                        consulta = consulta.Replace("@" + i.Name, drop.SelectedValue);
                    }
                    consulta = "SELECT COUNT(DISTINCT id) FROM " + consulta;
                }
                totalreal = conector.QueryString(consulta);
            }
            else totalreal = total.ToString();*/
        }
        // LTotal.Text = string.Format("{0} de {1} Resultado{2}", total, totalreal, totalreal == "1" ? "" : "s");
    }

    protected void OnImprimir(object sender, EventArgs e)
    {
        PrintEventArgs print = (PrintEventArgs)e;
    }
}
