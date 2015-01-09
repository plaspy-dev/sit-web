using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class sit_Alerta : System.Web.UI.UserControl
{
    public string SetModificacion(CConector conector, PageState.TipoDigitacion tipo) {

        string guardado = null;
        Query query = new Query("digitacion");

        query["contenido"] = "CAST(UNCOMPRESS(contenido) AS CHAR)";
        query += "fecha";
        query += "digitadori";
        query += "digitadorf";

        MySqlDataReader reader = conector.Query(query.GetSelect(string.Format("id={0} AND ods={1} AND tipo={2}"
            , Query.GetValor(Request.QueryString["modid"])
            , Query.GetValor(Request.QueryString["ods"])
            , (int)tipo)));

        if (reader != null && reader.Read())
        {
            guardado = reader["contenido"].ToString();
            PAlerta.Visible = true;
            string digitadori = CUsuario.GetNombre(reader["digitadori"].ToString());
            string digitadorf = CUsuario.GetNombre(reader["digitadorf"].ToString());
            LA.Text = string.Format("Modificación del <b>{0}</b><br/>digitado por <b>{1}</b>, modificado por <b>{2}</b>."
                , reader["fecha"].ToString(), digitadori, digitadorf);
            H.NavigateUrl = Request.Url.AbsolutePath + "?ods=" + Request.QueryString["ods"];
        }

        if (string.IsNullOrEmpty(guardado)) // devolvemos a la ODS original
            Response.Redirect(Request.Url.AbsolutePath + "?ods=" + Request.QueryString["ods"]);

        Shared.DisableAllControls(Page.Master.FindControl("c").Controls);

        PageState.RestoreState(Page.Controls, "", guardado);
        return guardado;
    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }
}
