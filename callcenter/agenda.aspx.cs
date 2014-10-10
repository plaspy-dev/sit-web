using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class callcenter_agenda : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ((ing)Master)._ImprimirClicked += new EventHandler(OnImprimir);
        UCDomicilio.BAceptarClicked += new EventHandler(BAceptarDomicilio_Click);
        if (!IsPostBack) {
            CUsuario usuario = (CUsuario)Usuario.GetInstance();
            usuario.CheckURLCallCenter();
            ((ing)Master).SetPrintFile("agenda.html");
        }
    }

    protected void BAceptarDomicilio_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        // la version estandar
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();

            if (conector.QueryMod("DELETE FROM seguimiento_domicilio WHERE seguimiento=" + TId.Text) == -1)
            {
                // LMensaje.Text = conector.GetLastError();
                return;
            }

            if (!UCDomicilio.GuardarDomicilio(conector, TId.Text))
            {
                // LMensaje.Text = conector.GetLastError();
                return;
            }

            conector.Commit();
            UCDomicilio.Hide();
            ScriptManager.RegisterStartupScript(UDomicilio, typeof(String), "dom", "$('#calendar').fullCalendar('refetchEvents');", true);
            // Response.Redirect(Request.Url.ToString() + "?m=domicilio modificado");
            // $('#calendar').fullCalendar('refetchEvents');
        }
    }

    protected void BVer_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;
        UCDomicilio.Show(TId.Text);
    }

    protected void OnImprimir(object sender, EventArgs e) {

        PrintEventArgs print = (PrintEventArgs)e;
        Utilidades.SelectInDropDown(DMensajero, Request.QueryString["m"]);
        Utilidades.SelectInDropDown(DCiudad, Request.QueryString["c"]);
        DateTime desde, hasta;
        try
        {
            desde = new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(Convert.ToInt32(Request.QueryString["s"]));
            hasta = new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(Convert.ToInt32(Request.QueryString["e"])).AddDays(-1);
        }
        catch
        {
            throw new HttpException(404, "Page not found");
        }
        string fecha = "";
        string tipo = "";
        switch (Request.QueryString["v"]) {
            case "agendaWeek":
                tipo = "Semanal";
                fecha = desde.Day.ToString();
                if (desde.Month != hasta.Month)
                    fecha += desde.ToString(" 'de' MMMM");
                if (desde.Year != desde.Year)
                    fecha += desde.ToString(" 'de' yyyy");
                fecha+=" - " + hasta.ToString("d 'de' MMMM 'de' yyyy");
                break;
            case "agendaDay":
                tipo = "Diaria";
                fecha = desde.ToString("dddd, d 'de' MMMM 'de' yyyy");
                break;
            case "month":
                tipo = "Mensual";
                fecha = desde.ToString("MMMM 'de' yyyy");
                break;
        }
        print.Contenido= print.Contenido.Replace("$szFecha$", fecha);
        print.Contenido = print.Contenido.Replace("$szTipo$", tipo);
        GAgenda.Visible = true;

        Utilidades.GetGridColumn(GAgenda, "Mensajero").Visible = DMensajero.SelectedValue == "0";
        Utilidades.GetGridColumn(GAgenda, "Ciudad").Visible = DCiudad.SelectedValue == "0";

        SAgenda.SelectParameters.Add("desde", Query.GetMySQLDateFormat(desde, true));
        SAgenda.SelectParameters.Add("hasta", Query.GetMySQLDateFormat(hasta.AddDays(1), true));
    }
}
