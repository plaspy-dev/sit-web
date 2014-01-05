using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class callcenter_domicilio : System.Web.UI.UserControl
{
    public event EventHandler BAceptarClicked=null;
    public void Show(string idSeguimiento)
    {
        Show(idSeguimiento, null);
    }

    public void Show(string idSeguimiento, string ods) {

        if ((string)ViewState["idSeguimiento"] != idSeguimiento)
        {
            if (string.IsNullOrEmpty(idSeguimiento))
            {
                ViewState["idSeguimiento"] = idSeguimiento;
                ViewState["fechaminima"] = DateTime.Now;
                ViewState["ods"] = ods;
                BAceptarDomicilio.Enabled = Usuario.GetInstance().CanInsert();
            }
            else
            {
                BAceptarDomicilio.Enabled = Usuario.GetInstance().CanUpdate();
                Query query = new Query("seguimiento_domicilio");
                using (CConector conector = new CConector())
                {
                    query += "contato";
                    query += "direccion";
                    query += "barrio";
                    query += "ciudad";
                    query += "telefono";
                    query += "fecha";
                    query += "mensajero";
                    query += "observaciones";

                    MySqlDataReader reader = conector.Query(query.GetSelect("seguimiento=" + idSeguimiento));
                    if (reader != null && reader.Read())
                    {
                        ViewState["idSeguimiento"] = idSeguimiento;
                        ViewState["fechaminima"] = ((DateTime)reader["fecha"]);
                        TNombreContacto.Text = reader["contato"].ToString();
                        TDireccion.Text = reader["direccion"].ToString();
                        TBarrio.Text = reader["barrio"].ToString();
                        TTelefono.Text = reader["telefono"].ToString();
                        TFecha.Text = ((DateTime)reader["fecha"]).ToShortDateString() + " " + ((DateTime)reader["fecha"]).ToString("HH:mm");
                        TObservaciones.Text = reader["observaciones"].ToString();
                        Utilidades.SelectInDropDown(DCiudad, reader["ciudad"], Shared.Get(reader["ciudad"].ToString()).Nombre);
                        DMensajero.DataBind();
                        Utilidades.SelectInDropDown(DMensajero, reader["mensajero"], Shared.Get(reader["mensajero"].ToString()).Nombre);
                        if (string.IsNullOrEmpty(ods))
                            ods = conector.QueryString("SELECT ods FROM seguimiento_telefonico WHERE id=" + idSeguimiento);
                        ViewState["ods"] = ods;
                    }
                }
            }
        }
        PDomicilio.Visible = true;
        ScriptManager.RegisterStartupScript(PDomicilio, typeof(String), "id", "ShowCallendar('" + (ViewState["idSeguimiento"] == null ? "Temporal" : ViewState["idSeguimiento"].ToString()) + "');", true);
    }

    /*public static string ReplaceContenido(ControlCollection controles, string contenido)
    {
        for (int i = 0; i < controles.Count; i++)
        {
            if (controles[i].Controls.Count > 0
                && (controles[i].GetType() != typeof(GridView))
                && (controles[i].GetType() != typeof(CheckBoxList))
                )
            {
                contenido = ReplaceContenido(controles[i].Controls, contenido);
            }
            string valor = controles[i].ClientID;
            string id = "<%= " + controles[i].ID + ".ClientID %>";
            contenido = contenido.Replace(id, valor);
        }
        return contenido;
    }*/

    public void Hide()
    {
        PDomicilio.Visible = false;
    }

    public DropDownList _DCiudad { get { return DCiudad;  } }
    public TextBox _TNombreContacto { get { return TNombreContacto;  } }
    public TextBox _TTelefono { get { return TTelefono; } }
    public TextBox _TDireccion { get { return TDireccion; } }
    public TextBox _TFecha { get { return TFecha; } }
    public TextBox _TBarrio { get { return TBarrio; } }
    public TextBox _TObservaciones { get { return TObservaciones; } }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
        }
    }

    public bool GuardarDomicilio(CConector conector, string idSeguimiento) {

        // if (!Usuario.GetInstance().CanAdmin())
        {
            try
            {
                DateTime fecha = Convert.ToDateTime(TFecha.Text);
                if (ViewState["fechaminima"] == null)
                    ViewState["fechaminima"] = DateTime.Now;
                DateTime minimo = (DateTime)ViewState["fechaminima"];
                if (fecha < minimo)
                {
                    TFecha.Focus();
                    LMensaje.Text = string.Format("Por favor ingrese una fecha valida, mayor o igual a {0}.", minimo.ToString());
                    ScriptManager.RegisterStartupScript(PDomicilio, typeof(String), "id", "ShowCallendar('" + (ViewState["idSeguimiento"] == null ? "Temporal" : ViewState["idSeguimiento"].ToString()) + "');", true);
                    return false;
                }
                if (fecha.Hour < 8 || fecha.Hour > 18) {
                    TFecha.Focus();
                    LMensaje.Text = string.Format("Por favor ingrese una hora hábil valida.");
                    ScriptManager.RegisterStartupScript(PDomicilio, typeof(String), "id", "ShowCallendar('" + (ViewState["idSeguimiento"] == null ? "Temporal" : ViewState["idSeguimiento"].ToString()) + "');", true);
                    return false;
                }
            }
            catch { }
        }

        Query query = new Query("seguimiento_domicilio");

        query["contato"] = TNombreContacto.Text.ToUpper();
        query["direccion"] = TDireccion.Text.ToUpper();
        query["barrio"] = TBarrio.Text.ToUpper();
        query["ciudad"] = DCiudad.SelectedValue;
        query["telefono"] = TTelefono.Text.ToUpper();
        query["observaciones"] = TObservaciones.Text.ToUpper();
        query["fecha"] = Query.GetMySQLDateFormat(TFecha.Text, true);
        query["mensajero"] = DMensajero.SelectedValue;
        query["seguimiento"] = idSeguimiento;

        if (conector.QueryMod(query.GetInsert()) == -1)
        {
            ScriptManager.RegisterStartupScript(PDomicilio, typeof(String), "id", "ShowCallendar('" + (ViewState["idSeguimiento"] == null ? "Temporal" : ViewState["idSeguimiento"].ToString()) + "');", true);
            return false;
        }
        return true;
    }

    protected void BAceptarDomicilio_Click(object sender, EventArgs e)
    {
        if(BAceptarClicked!=null)
            BAceptarClicked(sender, e);
    }

    protected void BCancelarDomicilio_Click(object sender, EventArgs e)
    {
        Hide();
    }
}
