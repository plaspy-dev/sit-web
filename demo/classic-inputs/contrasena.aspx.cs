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
        
    }

    protected void m_BCambiar_Click(object sender, EventArgs e)
    {
        CConector conector = new CConector();
        CUsuario usuario = (CUsuario)Usuario.GetUsuario();
        Query query = new Query("");
        bool existe = false;

        
        MySqlDataReader reader = conector.Query("SELECT contrasena FROM usuariosweb WHERE id='" + usuario.GetID() + "' AND (estado IS NULL OR estado!=-1)");
        if (reader != null)
        {
            while (reader.Read())
            {
                if (reader["contrasena"].ToString() == m_EActual.Text)
                {
                    query.SetTabla("usuariosweb");
                    existe = true;
                    break;
                }
            }
        }

        query["contrasena"] = m_EConfirmar.Text;
        if (existe)
        {
            if (conector.QueryMod(query.GetUpdate("id=" + usuario.GetID())) == -1)
            {
                m_SMensaje.Text = conector.GetLastError();
            }
            else
            {
                Response.Redirect("~/ods.aspx?mensaje=Clave de usuario Cambiada.");
            }
        }
        else
        { // usuario no existente
            m_EActual.Focus();
            m_SMensaje.Text = "contraseña equivocada.";
            System.Threading.Thread.Sleep(3000);
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ods.aspx");
    }
}
