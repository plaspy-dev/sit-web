using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class sit_correcciones : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            TDesde.Text = Query.GetFromMySQLDate(DateTime.Now.AddDays(-1), true);
            THasta.Text = Query.GetFromMySQLDate(DateTime.Now.AddMinutes(1), true);
            CUsuario.FillDropDown(DDigitador, CUsuario.Grupos.Digitadores, "correcciones");
            if (!usuario.CanUpdate())
            {
                DEstado.SelectedValue = Conector.GetCookie("ecs", "-1");
                Utilidades.SelectInDropDown(DDigitador, usuario.Id, usuario.Nombre);
                DDigitador.Enabled = false;
            } else {
                DEstado.SelectedValue = Conector.GetCookie("ecs", "0");
            }
            BActualizar_Click(sender, e);
        }
    }

    protected void BActualizar_Click(object sender, EventArgs e)
    {
        Conector.SetCookie("ecs", DEstado.SelectedValue);
        GResultados.DataBind();
    }
}