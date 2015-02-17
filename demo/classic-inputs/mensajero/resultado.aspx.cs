using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class mensajero_resultado : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            CUsuario usuario= (CUsuario )CUsuario.GetInstance();
            string ods=Utilidades.QueryString(this, "ods");
            if (string.IsNullOrEmpty(ods)) {
                BCancelar_Click(sender, e);
            }

            using (CConector conector = new CConector())
            {
                Query query = new Query("seguimiento_telefonico");

                query += "seguimiento_telefonico.ods";
                query += "seguimiento_domicilio.seguimiento";
                query += "seguimiento_domicilio.status";
                query += "seguimiento_domicilio.status_obs";
                query += "seguimiento_domicilio.observaciones_entrega";
                query += "seguimiento_domicilio.contato";
                query += "seguimiento_domicilio.direccion";
                query["barrio"] = "CONCAT(seguimiento_domicilio.barrio,IFNULL(CONCAT(', ', seguimiento_domicilio.referencia), ''))";
                query += "seguimiento_domicilio.observaciones";

                MySqlDataReader reader = conector.Query(query.GetSelect("seguimiento_telefonico.ods={0} AND seguimiento_domicilio.seguimiento IS NOT NULL ORDER BY seguimiento_domicilio.fecha DESC"
                    , "LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)"
                    , Query.GetValor(ods)));
                if (reader != null && reader.Read()) {

                    ViewState["id"] = reader["seguimiento"].ToString();
                    ViewState["ods"] = Title = reader["ods"].ToString();
                    Session["parametros"] = "?ods=" + reader["ods"].ToString();

                    Shared.FillDropDown(DStatus, Shared.Tipos.DomicilioStatus);
                    Utilidades.SelectInDropDown(DStatus, reader["status"]);
                    Shared.FillDropDown(DObservaciones, Shared.Tipos.DomicilioObservaciones, DStatus.SelectedValue);
                    Utilidades.SelectInDropDown(DObservaciones, reader["status_obs"]);
                    TComentarios.Text = reader["observaciones_entrega"].ToString();

                    LContacto.Text = reader["contato"].ToString();
                    LInfo.Text = string.Format("{0}<br/>{1}<br/>{2}", reader["direccion"], reader["barrio"], reader["observaciones"]);

                    BAceptar.Enabled = DStatus.SelectedValue == "" ? usuario.CanInsert() : usuario.CanUpdate();
                } else {
                    BCancelar_Click(sender, e);
                }
            } 
        }
    }
    
    protected void DStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        Shared item = Shared.Get(DStatus.SelectedValue);
        if (DStatus.SelectedValue.Length == 0)
            RComentarios.Enabled = false;
        else RComentarios.Enabled = !item.parametro1.HasValue || item.parametro1.Value != 1;
        // RMensajero.Enabled = DStatus.SelectedItem.Text.ToLower() != "no entregado";
        Shared.FillDropDown(DObservaciones, Shared.Tipos.DomicilioObservaciones, DStatus.SelectedValue);
        RObservaciones.Enabled = DObservaciones.Items.Count > 1 || (DObservaciones.Items.Count > 0 && DObservaciones.Items[0].Value != "");
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        using(CConector conector= new CConector()) {

            Query query = new Query("seguimiento_domicilio");
            string ods = ViewState["ods"].ToString();
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            conector.StartTransaction();

            query["status"] = DStatus.SelectedValue;
            query["status_obs"] = DObservaciones.SelectedValue;
            query["observaciones_entrega"] = TComentarios.Text;
            // query["mensajero"] = usuario.Id;

            if(conector.QueryMod(query.GetUpdate("seguimiento={0}", Query.GetValor(ViewState["id"].ToString())))==-1) {
                LMensaje.Text= conector.LastError;
                return;
            }

            query = new Query("fechas");

            query["lastAccess"] = "SYSDATE()";

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(ods))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            query = new Query("empleados");

            query["digitadorEnvio"] = usuario.Id;

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(ods))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }
            
            conector.Commit();
            Response.Redirect("~/Mensajero/Domicilios?m=" + HttpUtility.UrlEncode("ODS " + ods + " editada"));
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Mensajero/Domicilios");
    }
}