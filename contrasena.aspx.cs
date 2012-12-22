using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public partial class contrasena : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack) {

        }
    }

    protected void m_BCambiar_Click(object sender, EventArgs e)
    {
        CConector conector = new CConector();
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();
        Query query = new Query("user");
        bool existe = false;

        conector.QueryMod("USE mysql;");
        string passwd;
        if (System.Configuration.ConfigurationSettings.AppSettings["BaseDeDatos"].ToString() == "sitp")
            passwd= conector.QueryString("SELECT password FROM user WHERE user=CONCAT('p', LEFT(MD5('" + usuario.GetLogin().ToLower() + "'),15)) AND password=PASSWORD(" + Query.GetValor(m_EActual.Text) + ")");
        else passwd= conector.QueryString("SELECT password FROM user WHERE user=LEFT(MD5('" + usuario.GetLogin().ToLower() + "'),15) AND password=PASSWORD(" + Query.GetValor(m_EActual.Text) + ")");
        if (string.IsNullOrEmpty(passwd)) {
            
            m_EActual.Focus();
            m_SMensaje.Text = "La contraseña actual no coincide";
            System.Threading.Thread.Sleep(3000);
            return;
        }
        conector.QueryMod("USE ");
        conector.QueryMod("SET PASSWORD FOR " + Query.GetValor(usuario.GetLogin()) + "=PASSWORD(" + Query.GetValor(m_EConfirmar.Text) + ");");
        conector.QueryMod("UPDATE usuarios SET ucambio=SYSDATE() WHERE id='" + usuario.GetID() + "';");

        Response.Redirect("~/contrasena.aspx?mensaje=Clave de usuario Cambiada.");
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/contrasena.aspx");
    }
}
