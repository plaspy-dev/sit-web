using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class callcenter_pendientes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SEstado.SelectCommand= SEstado.SelectCommand.Replace("@estados", Configuracion.GetEstados());
        SResultados.SelectCommand = SResultados.SelectCommand.Replace("@estados", Configuracion.GetEstados());
        if (!IsPostBack) {
            DEstado.DataBind();
            BBuscar_Click(sender, e);
        }
    }
    protected void BBuscar_Click(object sender, EventArgs e) {

        int total= Utilidades.GetRowsCount(GResultados);
        string totalreal;
        using (CConector conector = new CConector()) {
            Query query = new Query("seguimiento_telefonico_en_proceso");
            conector.QueryMod(query.GetDelete("fecha<DATE_ADD(SYSDATE(), INTERVAL -15 MINUTE)"));

            if (total == 40)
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
            else totalreal = total.ToString();
        }
        LTotal.Text = string.Format("{0} de {1} Resultado{2}", total, totalreal, totalreal == "1" ? "" : "s");
    }
}
