using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class inicio : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (UsuarioEquipo.IsMobileVersion(Request.UserAgent))
            MasterPageFile = "~/movil/MasterPage.master";
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        if (!usuario.EquipoRegistrado())
        {
            Title = "Este equipo no se encuentra registrado.";
        } else if (!usuario.HorarioHabil()) {
            Title = "Su usuario no tiene acceso en este horario.";
        } else if(UsuarioEquipo.IsIE8orLower(Request.UserAgent)) {
            if(usuario.GetPermisosRaiz("~/App_Code/IE8.cs")==0)
                Title="Su navegador no es compatible, Intente con IE9 o superior.";
        }

        if (usuario.ContrasenaExpiraEn < 7 && usuario.ContrasenaExpiraEn > -1)
            HContrasena.Text = string.Format("Su contraseña expirará en {0} día{1} ({2}).<br/>", usuario.ContrasenaExpiraEn, usuario.ContrasenaExpiraEn == 1 ? "" : "s", usuario.ContrasenaExpira);
        if (usuario.CuentaExpiraEn < 7 && usuario.CuentaExpiraEn>-1)
            LExpira.Text = string.Format("Su cuenta de usuario expirará en {0} día{1} ({2:d}).<br/>", usuario.CuentaExpiraEn, usuario.CuentaExpiraEn == 1 ? "" : "s", usuario.CuentaExpira);
        P.Visible = LExpira.Text.Length > 0 || HContrasena.Text.Length > 0;
        if (UsuarioEquipo.IsMobileVersion(Request.UserAgent)) {
            ClientScript.RegisterClientScriptBlock(typeof(string), "inicio", "$(function() {$('#nav-btn').click();});", true);
        }
    }
}
