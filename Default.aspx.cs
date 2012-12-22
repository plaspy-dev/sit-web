using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string end = Request.QueryString["end"];
            if (end == "1")
            {
                Session.RemoveAll();
                Response.Redirect("http://org-21.example.test");
                Response.End();
            }
            m_EUsuario.Text = CConector.GetCookie("usuario");
            if (Request.Form["m_EUsuario"] != null && Request.Form["m_EContrasena"] != null)
            {
                m_EUsuario.Text = Request.Form["m_EUsuario"].ToString();
                m_EContrasena.Text = Request.Form["m_EContrasena"].ToString();
                m_BIngresar_Click(sender, e);
            }
        }
    }

    protected void m_BIngresar_Click(object sender, EventArgs e)
    {
        CUsuario pUsuario = (CUsuario)Usuario.Validate(m_EUsuario.Text, m_EContrasena.Text);
        if (pUsuario != null)
        {
            string url = Request.QueryString["from"];
            if (url == null || url.Length == 0)
                pUsuario.Redirect();
            else Response.Redirect(url);
            Response.End();
        }
        m_EContrasena.Text = "";
        m_EUsuario.Focus();
        m_SMensaje.Text = "Usuario o contraseña equivocada.";
        System.Threading.Thread.Sleep(3000);

        /*CConector conector = new CConector();
        string usuario = m_EUsuario.Text;
        string contrasena = m_EContrasena.Text;
        if (contrasena.Length > 0 && usuario.Length > 0)
        {
            int grupo = 0;
            string id = "";
            string marcas="";
            MySqlDataReader reader = conector.Query("SELECT id,nombre,contrasena,grupo,marcas FROM usuariosweb WHERE usuario='" + usuario + "' AND (estado IS NULL OR estado!=-1)");
            if (reader != null)
            {
                while (reader.Read())
                {
                    if (reader["contrasena"].ToString() == contrasena)
                    {
                        usuario = reader["nombre"].ToString();
                        id = reader["id"].ToString();
                        grupo = Convert.ToInt32(reader["grupo"].ToString());
                        marcas = reader["marcas"].ToString();
                        break;
                    }
                }
            }
            if (id != "")
            {
                CConector.SetCookie("usuario", m_EUsuario.Text);
                CUsuario pUsuario = new CUsuario(id, usuario, grupo, marcas);
                conector.QueryMod("UPDATE usuariosweb SET ingreso=SYSDATE() WHERE id=" + id);
                string url = Request.QueryString["from"];
                if (url == null || url.Length == 0)
                    pUsuario.Redirect();
                else Response.Redirect(url);
                Response.End();
                return;
            }
        }
        m_EContrasena.Text = "";
        m_EUsuario.Focus();
        m_SMensaje.Text = "Usuario o contraseña equivocada.";
        System.Threading.Thread.Sleep(3000);*/
    }
}
