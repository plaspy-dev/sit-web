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
        if (!IsPostBack) {
            BBuscar_Click(sender, e);
        }
    }
    protected void BBuscar_Click(object sender, EventArgs e) {

        using (CConector conector = new CConector()) {
            Query query = new Query("seguimiento_telefonico_en_proceso");
            conector.QueryMod(query.GetDelete("fecha<DATE_ADD(SYSDATE(), INTERVAL -15 MINUTE)"));
        }
        Utilidades.GetRowsCount(GResultados, LTotal);
    }
}
