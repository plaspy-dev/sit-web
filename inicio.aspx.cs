using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class inicio : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        if (!usuario.EquipoRegistrado())
        {
            Title = "Este equipo no se encuentra registrado.";
            // Logs.WriteLog("Equipo no registrado");
            Logs.DumpPage(Server, Request);
        } else if (!usuario.HorarioHabil()) {
            Title = "Su usuario no tiene acceso en este horario.";
        }

        if (usuario.ContrasenaExpiraEn < 7 && usuario.ContrasenaExpiraEn > -1)
            HContrasena.Text = string.Format("Su contraseña expirará en {0} día{1} ({2}).<br/>", usuario.ContrasenaExpiraEn, usuario.ContrasenaExpiraEn == 1 ? "" : "s", usuario.ContrasenaExpira);
        if (usuario.CuentaExpiraEn < 7 && usuario.CuentaExpiraEn>-1)
            LExpira.Text = string.Format("Su cuenta de usuario expirará en {0} día{1} ({2:d}).<br/>", usuario.CuentaExpiraEn, usuario.CuentaExpiraEn == 1 ? "" : "s", usuario.CuentaExpira);
    }
}
