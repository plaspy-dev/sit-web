using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public partial class contrasena : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if(Request.QueryString["v"]=="1") 
            Page.MasterPageFile = "~/vacia.master";
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack) {

            m_EActual.Focus();
            PCerrar.Visible=Request.QueryString["close"] == "true" && Request.QueryString["v"] != "1";
        }
    }

    protected void m_BCambiar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        CConector conector = new CConector();
        string login = "";
        string id = "";
        Query query = new Query("user");

        if (Request.QueryString["v"] == "1")  {
            login = Request.QueryString["usuario"];
            id = Request.QueryString["id"];
        } else {
            CUsuario usuario = (CUsuario)Usuario.GetUsuario();
            login = usuario.GetLogin();
            id = usuario.GetID();
        }

        conector.QueryMod("USE mysql;");
        string passwd;
        if (System.Configuration.ConfigurationSettings.AppSettings["BaseDeDatos"].ToString() == "sitp")
            passwd= conector.QueryString("SELECT password FROM user WHERE user=CONCAT('p', LEFT(MD5('" + login.ToLower() + "'),14)) AND password=PASSWORD(" + Query.GetValor(m_EActual.Text) + ")");
        else passwd = conector.QueryString("SELECT password FROM user WHERE user=LEFT(MD5('" + login.ToLower() + "'),15) AND password=PASSWORD(" + Query.GetValor(m_EActual.Text) + ")");
        if (string.IsNullOrEmpty(passwd)) {
            
            m_EActual.Focus();
            m_SMensaje.Text = "La contraseña actual no coincide";
            System.Threading.Thread.Sleep(3000);
            return;
        }
        
        if (System.Configuration.ConfigurationSettings.AppSettings["BaseDeDatos"].ToString() == "sitp")
            conector.QueryMod("UPDATE user SET password=PASSWORD(" + Query.GetValor(m_EConfirmar.Text) + ") WHERE user=CONCAT('p', LEFT(MD5(" + Query.GetValor(login.ToLower()) + "),14));");
        else conector.QueryMod("UPDATE user SET password=PASSWORD(" + Query.GetValor(m_EConfirmar.Text) + ") WHERE user=LEFT(MD5(" + Query.GetValor(login.ToLower()) + "),15);");
        conector.QueryMod("FLUSH PRIVILEGES;");

        conector.QueryMod("USE " + System.Configuration.ConfigurationSettings.AppSettings["BaseDeDatos"].ToString());
        conector.QueryMod("UPDATE usuarios SET ucambio=SYSDATE() WHERE id='" + id + "';");

        string url = "~/contrasena.aspx?close=true";
        if (Request.QueryString["v"] == "1")
            url += "&v=1";
        Response.Redirect(url);
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string url = "~/contrasena.aspx";
        if (Request.QueryString["v"] == "1")
            url += "?v=1";
        Response.Redirect(url);
    }
}
