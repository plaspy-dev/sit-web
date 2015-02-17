using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class contrasena : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (UsuarioEquipo.IsMobileVersion(Request.UserAgent))
            MasterPageFile = "~/movil/MasterPage.master";
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack) {
            PAyuda.Visible = !UsuarioEquipo.IsMobileVersion(Request.UserAgent);
            m_EActual.Focus();
            if (Request.QueryString["m"] == "1")
                LMensaje.Text = "Su contraseña ha expirado.";
        }
    }
    protected void m_BCambiar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        using (CConector conector = new CConector())
        {
            Usuario usuario = Usuario.GetUsuario();
            Query query = new Query("usuarios");

            String id = conector.QueryString("SELECT id FROM usuarios WHERE id='" + usuario.GetID() + "' AND contrasena=PASSWORD(" + Query.GetValor(m_EActual.Text) + ")");
            if (id.Length == 0)
            {
                m_EActual.Focus();
                LMensaje.Text = "Contraseña actual incorrecta.";
                System.Threading.Thread.Sleep(3000);
            }
            else
            {
                query.AddCampo("contrasena", "PASSWORD(" + Query.GetValor(m_EConfirmar.Text) + ")", false);
                query["ucambio"] = "SYSDATE()";
                if (conector.QueryMod(query.GetUpdate("id=" + usuario.GetID())) == -1)
                {
                    LMensaje.Text = conector.LastError;
                }
                else
                {
                    Usuario.Validate(usuario.GetLogin(), m_EConfirmar.Text);
                    ((ing)Master).SetResultado("Contraseña cambiada exitosamente.", "~/inicio.aspx");
                }
            }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/inicio.aspx");
    }
}
