using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class sit_correcciones_mensaje : System.Web.UI.UserControl
{
    public bool SetCorreccion(CConector conector, string IdCorreccion, string ods) {

        if (string.IsNullOrEmpty(IdCorreccion))
            return false;

        if (!CUsuario.GetInstance().CanUpdate())
            return false;

        Query query = new Query("solicitud_correccion");

        query += "creacion";
        query += "estado";
        query += "comentarios";
        query += "usuario";

        MySqlDataReader reader = conector.Query(query.GetSelect("id={0} AND ods={1}", null, Query.GetValor(IdCorreccion), Query.GetValor(ods)));
        if (reader != null && reader.Read()) {
            LAlerta.Text = string.Format("{0} <b>{1}</b>: {2}", reader["creacion"], CUsuario.GetNombre(reader["usuario"].ToString()), reader["comentarios"]);
            if (reader["estado"] != DBNull.Value)
            {
                LAlerta.Text += " <b style='color:red'>(";
                LAlerta.Text += reader["estado"].ToString() == "1" ? "Aceptada" : "Rechazada";
                LAlerta.Text += ")</b>";
            }
            ViewState["idCorreccion"] = IdCorreccion;
            ViewState["ods"] = ods;
            
            Session["parametros"] = "?ods=" + ViewState["ods"].ToString() + "&corId=" + IdCorreccion;
            return true;
        }

        return false;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            BRechazar.Visible = Usuario.GetInstance().CanUpdate();
        }
    }

    public bool UpdateCorreccion(CConector conector, string motivo=null) {

        string idCorreccion = (string)ViewState["idCorreccion"];
        if (string.IsNullOrEmpty(idCorreccion))
            return true;

        Query query = new Query("solicitud_correccion");

        query["respuesta"] = motivo;
        query["estado"] = string.IsNullOrEmpty(motivo) ? "1" : "2";
        query["modificacion"] = "SYSDATE()";

        return conector.QueryMod(query.GetUpdate("id={0}", Query.GetValor(idCorreccion))) != -1;
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        using(CConector conector= new CConector()) {
            if (!UpdateCorreccion(conector, TMotivo.Text.ToUpper()))
                return;
        }

        Session["parametros"] = "?ods=" + ViewState["ods"].ToString();
        Session["szMensaje"] = "Corrección " + ViewState["ods"].ToString() + " rechazada.";
        Response.Redirect(Request.Url.AbsolutePath);
    }
}