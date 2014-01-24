using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class inicio : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!((CUsuario)CUsuario.GetInstance()).EquipoRegistrado())
            Title = "Este equipo no se encuentra registrado.";
        else if(!((CUsuario)CUsuario.GetInstance()).HorarioHabil())
            Title = "Su usuario no tiene acceso en este horario.";
    }
}
