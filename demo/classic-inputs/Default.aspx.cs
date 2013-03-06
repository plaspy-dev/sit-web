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
                CConector.SetCookie("password", "");
                /*Response.Redirect("~/");
                Response.End();*/
            } else {
                CUsuario.CheckVariables();
                CUsuario pUsuario = (CUsuario)Usuario.Validate();
                if (pUsuario != null)
                {
                    string url = Request.QueryString["from"];
                    if (url == null || url.Length == 0)
                        pUsuario.Redirect();
                    else Response.Redirect(url);
                    Response.End();
                }
            }
            m_EUsuario.Text = CConector.GetCookie("usuario");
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
    }
}
