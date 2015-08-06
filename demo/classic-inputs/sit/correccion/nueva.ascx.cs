using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class sit_correccion_nueva : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) { 
        }
    }

    public string ODS { get { return (string)ViewState["ods"]; } set { ViewState["ods"]=value; } }
    public string Seccion { get; set; }
    
    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) 
            return;
        using (CConector conector = new CConector())
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            Query query = new Query("solicitud_correccion");

            query["ods"] = ODS;
            query["usuario"] = usuario.Id;
            query["seccion"] = Seccion;
            query["comentarios"] = TMotivo.Text.ToUpper();
            query["creacion"] = "SYSDATE()";

            if (conector.QueryMod(query.GetInsert()) == -1)
                return;

            Session["parametros"] = "?ods=" + ODS;
            Session["szMensaje"] = "Corrección " + ODS + " solicitada.";
            Response.Redirect(Request.Url.AbsolutePath);
        }
    }
    protected void BCorreccion_Click(object sender, EventArgs e)
    {
        PNC.Visible = true;
        ScriptManager.RegisterClientScriptBlock(UP, UP.GetType(), "nuevaCorreccion", "addDialog('#" + UP.ClientID + "', '#" + PNC.ClientID + "', true, '400px');", true);
    }
}