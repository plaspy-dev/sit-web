using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class callcenter_pqr : System.Web.UI.UserControl
{
    public event EventHandler BAceptarClicked = null;
    public event EventHandler BCancelarClicked = null;
    public void Show(string idSeguimiento)
    {
        Show(idSeguimiento, null);
    }

    public void Show(string idSeguimiento, string ods)
    {
        if ((string)ViewState["seguimientopqr"] != idSeguimiento)
        {
            if (string.IsNullOrEmpty(idSeguimiento))
            {
                ViewState["idSeguimiento"] = idSeguimiento;
                ViewState["ods"] = ods;
                BAceptarPQR.Enabled = Usuario.GetInstance().CanInsert();
            }
            else
            {
                BAceptarPQR.Enabled = Usuario.GetInstance().CanUpdate();
                Query query = new Query("seguimiento_pqr");
                using (CConector conector = new CConector())
                {
                    query += "titular";
                    query += "telefono";
                    query += "email";
                    query += "motivo";

                    MySqlDataReader reader = conector.Query(query.GetSelect("seguimiento=" + idSeguimiento));
                    if (reader != null && reader.Read())
                    {
                        ViewState["seguimientopqr"] = idSeguimiento;
                        TTitular.Text = reader["titular"].ToString();
                        TTelefonoPQR.Text = reader["telefono"].ToString();
                        TEmail.Text = reader["email"].ToString();
                        TMotivo.Text = reader["motivo"].ToString();
                        if (string.IsNullOrEmpty(ods))
                            ods = conector.QueryString("SELECT ods FROM seguimiento_telefonico WHERE id=" + idSeguimiento);
                        ViewState["ods"] = ods;
                    }
                }
            }
        }
        PPQR.Visible = true;
        ScriptManager.RegisterStartupScript(PPQR, typeof(String), "show", "addDialog('#" + PPQR.ClientID + "', '#dPQR');", true);
    }
    public void Hide()
    {
        PPQR.Visible = false;
    }

    public TextBox _TTitular { get { return TTitular; } }
    public TextBox _TTelefonoPQR { get { return TTelefonoPQR; } }
    public TextBox _TEmail { get { return TEmail; } }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) { 
            
        }
    }

    public bool GuardarPQR(CConector conector, string idSeguimiento)
    {
        Query query = new Query("seguimiento_pqr");

        query["titular"] = TTitular.Text.ToUpper();
        query["telefono"] = TTelefonoPQR.Text.ToUpper();
        query["email"] = TEmail.Text.ToLower();
        query["motivo"] = TMotivo.Text.ToUpper();
        query["seguimiento"] = idSeguimiento;

        if (conector.QueryMod(query.GetInsert()) == -1)
        {
            return false;
        }
        return true;
    }

    protected void BAceptarPQR_Click(object sender, EventArgs e)
    {
        if (BAceptarClicked != null)
            BAceptarClicked(sender, e);
    }

    protected void BCancelarPQR_Click(object sender, EventArgs e)
    {
        if (BCancelarClicked != null)
            BCancelarClicked(sender, e);
        Hide();
    }
}
