using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class sit_envio : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            BAceptar.Enabled = usuario.CanInsert();
            
            DTVEntrega.MaximunValue =
                DTVEnvio.MaximunValue =
                DTVRegreso.MaximunValue =
                DTVLlegada.MaximunValue =
                DTVDevolucion.MaximunValue = DateTime.Now;

            TGuiaDevol.MaxLength = TGuiaEnvio.MaxLength = Shared.GetMaxLength(Shared.GetConfiguracion("guia").szReservado);
            RGuiaDevol.ValidationExpression = RGuiaEnvio.ValidationExpression = Shared.GetRegularExpression(Shared.GetConfiguracion("guia").szReservado);

            // creamos la mascara de las factura
            RFactura.ValidationExpression = RFactura2.ValidationExpression = "^" + Shared.GetConfiguracion("formatofactura").szReservado + "$";

            List<string> mascaras = new List<string>();
            string factura = Shared.ReplaceMask(Shared.GetConfiguracion("formatofactura").szReservado, ref mascaras);

            string extension = "";
            for (int i = 0; i < mascaras.Count; i++)
            {
                if (extension.Length != 0)
                    extension += ",";
                extension += "'" + Convert.ToChar(i + 97).ToString() + "': { validator: '" + mascaras[i].ToLower() + "', cardinality: 1, casing: 'upper' } ";
            }

            if (extension.Length > 0)
                extension = "$.extend($.inputmask.defaults.definitions, { " + extension + " });";
            ClientScript.RegisterClientScriptBlock(typeof(string), "factura", "$(function() { " + extension + " $('.factura').inputmask('" + factura + "', {clearMaskOnLostFocus:false}); });", true);

            using (CConector conector = new CConector())
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ods"]))
                {
                    Query query = new Query("ods");

                    query += "numero";
                    query += "factura";
                    query += "factura2";
                    query += "valorf";
                    query += "valorf2";
                    query += "observacionesEnvio";

                    MySqlDataReader reader = conector.Query(query.GetSelect("numero=" + Query.GetValor(Request.QueryString["ods"])));
                    if (reader != null && reader.Read())
                    {
                        PDatos.Visible = true;
                        ViewState["ods"] =
                            SDomicilio.SelectParameters["ods"].DefaultValue= 
                            TODS.Text= reader["numero"].ToString();
                        ((ing)Master).SetParametros("?ods=" + TODS.Text);

                        if (usuario.CanUpdate())
                        {
                            TObservaciones.Text= reader["observacionesEnvio"].ToString();
                        } else LObservaciones.Text = reader["observacionesEnvio"].ToString();

                        TFactura.Text= reader["factura"].ToString();
                        TFactura2.Text= reader["factura2"].ToString();
                        try { TValor.Text = Convert.ToDouble(reader["valorf"]).ToString(CultureInfo.InvariantCulture); } catch { }
                        try { TValor2.Text = Convert.ToDouble(reader["valorf2"]).ToString(CultureInfo.InvariantCulture); } catch { }

                        query = new Query("fechas");

                        query+= "ingreso";
                        query += "reparacion";
                        query += "salidafinal";

                        reader = conector.Query(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])));
                        if (reader != null && reader.Read())
                        {
                            ClientScript.RegisterClientScriptBlock(typeof(string), "ingreso", "var ingreso='" + Conector.GetFromMySQLDate(reader["ingreso"], true) + "';", true);
                            ViewState["ingreso"] = reader["ingreso"];
                            ClientScript.RegisterClientScriptBlock(typeof(string), "reparacion", "var reparacion='" + Conector.GetFromMySQLDate(reader["reparacion"], true) + "';", true);
                            ViewState["reparacion"] = reader["reparacion"];

                            TEntrega.Text = Conector.GetFromMySQLDate(reader["salidafinal"], true);
                            LDisponible.Text = "Disponible: " + Conector.GetFromMySQLDate(reader["reparacion"], true);
                        }

                        query = new Query("empleados");

                        query += "sucursal";
                        query += "entregadopor";
                        query += "digitadorEnvio";

                        reader = conector.Query(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])));
                        if (reader != null && reader.Read())
                        {
                            CConector.SelectInDropDown(DEntregadoPor, reader["entregadopor"]);
                        }

                        query = new Query("descripcion");
                        query+= "inconsistencia";
                        query += "observaciones";
                        reader = conector.Query(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])));
                        if (reader != null && reader.Read())
                        {
                            TInconsistencias.Text = reader["observaciones"].ToString();
                            Conector.SelectInComboText(DIncosistencias, "inconsistencia");
                        }

                        query = new Query("movimiento");
                        
                        query += "id";
                        query += "ciudad";
                        query += "ciudadf";
                        query += "enviadopor";
                        query += "devueltopor";
                        query += "guia";
                        query += "guiaf";
                        query += "envio";
                        query += "enviof";
                        query += "llegada";
                        query += "llegadaf";

                        reader = conector.Query(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])));
                        if (reader != null && reader.Read())
                        {
                            ViewState["id"] = reader["id"].ToString();
                            
                            Conector.SelectInDropDown(DDestino,reader["ciudad"]);
                            Conector.SelectInDropDown(DDevolucion,reader["ciudadf"]);
                            Conector.SelectInDropDown(DEnviadoPor,reader["enviadopor"]);
                            Conector.SelectInDropDown(DDevueltoPor,reader["devueltopor"]);
                            TGuiaEnvio.Text = reader["guia"].ToString();
                            TGuiaDevol.Text = reader["guiaf"].ToString();
                            TEnvio.Text= CConector.GetFromMySQLDate(reader["envio"]);
                            TLlegada.Text = CConector.GetFromMySQLDate(reader["enviof"]);
                            TRegreso.Text = CConector.GetFromMySQLDate(reader["llegada"], true);
                            TDevolucion.Text = CConector.GetFromMySQLDate(reader["llegadaf"]);

                            if (TEnvio.Text.Length != 0)
                            {
                                if(TRegreso.Text.Length==0)
                                    LDisponible.Text = "";
                                else LDisponible.Text = "Disponible: " + TRegreso.Text;
                            }
                        }

                        query = new Query("telefono");
                        query += "modelo";
                        reader = conector.Query(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])));
                        if (reader != null && reader.Read())
                        {
                            LModelo.Text = Shared.Get(reader["modelo"].ToString()).Nombre;
                        }

                        PDomicilio.Visible = GDomicilio.Rows.Count > 0;
                        int agendamiento= Utilidades.GetGridColumnIndex(GDomicilio, "Agendamiento");
                        for (int i = 0; i < GDomicilio.Rows.Count; i++) {

                            if (GDomicilio.Rows[i].Cells[agendamiento].Text.Length != 0) {

                                string texto= HttpUtility.HtmlDecode(GDomicilio.Rows[i].Cells[Utilidades.GetGridColumnIndex(GDomicilio, "Status")].Text).Trim();
                                if (texto.Length == 0 || usuario.CanUpdate()) {
                                    ViewState["iddomicilio"] = GDomicilio.DataKeys[i].Value.ToString();
                                    PStatus.Visible = true;
                                }
                                Conector.SelectInComboText(DStatus, texto);
                                texto= HttpUtility.HtmlDecode(GDomicilio.Rows[i].Cells[Utilidades.GetGridColumnIndex(GDomicilio, "Observaciones")].Text).Trim();
                                Conector.SelectInComboText(DObservaciones, texto);
                            }
                        }

                        UpdateValidators();
                    }
                }
            }
        }
    }

    protected void TODS_TextChanged(object sender, EventArgs e)
    {
        // buscamos la ods
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void UpdateValidators() {

        DTVEnvio.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], ViewState["reparacion"]);
        DTVLlegada.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], ViewState["reparacion"], TEnvio.Text);
        DTVDevolucion.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], ViewState["reparacion"], TEnvio.Text, TLlegada.Text);
        DTVRegreso.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], ViewState["reparacion"], TEnvio.Text, TLlegada.Text, TDevolucion.Text);
        DTVEntrega.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], ViewState["reparacion"], TEnvio.Text, TLlegada.Text, TDevolucion.Text, TRegreso.Text);
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        UpdateValidators();
        Validate();
        if (!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            conector.StartTransaction();
            Query query = new Query("ods");
            string id = ViewState["ods"].ToString();

            query["factura"]= TFactura.Text;
            query["factura2"]= TFactura2.Text;
            query["valorf"]= TValor.Text.Replace("$", "").Replace(",", "");
            query["valorf2"]= TValor2.Text.Replace("$", "").Replace(",", "");
            string temp=TObservaciones.Text;
            if(LObservaciones.Text.Length>=0)
                temp= LObservaciones.Text+"\r\n" + temp;
            query["observacionesEnvio"]=temp;

            if(conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id)))==-1) {

                LMensaje.Text = conector.GetLastError();
                return;
            }

            query = new Query("fechas");

            query["salidafinal"]= Conector.GetMySQLDateFormat(TEntrega.Text, true);

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return;
            }

            query = new Query("empleados");

            query["entregadopor"]= DEntregadoPor.SelectedValue;

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.GetLastError();
                return;
            }

            query = new Query("descripcion");
            query["inconsistencia"]= DIncosistencias.SelectedValue;
            query["observaciones"]=TInconsistencias.Text;

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
            {

                LMensaje.Text = conector.GetLastError();
                return;
            }

            query = new Query("movimiento");
            
            query["ciudad"]= DDestino.SelectedValue;
            query["ciudadf"]= DDevolucion.SelectedValue;
            query["enviadopor"]= DEnviadoPor.SelectedValue;
            query["devueltopor"]= DDevueltoPor.SelectedValue;
            query["guia"]= TGuiaEnvio.Text;
            query["guiaf"]= TGuiaDevol.Text;
            query["envio"]= Conector.GetMySQLDateFormat(TEnvio.Text);
            query["enviof"]= Conector.GetMySQLDateFormat(TLlegada.Text);
            query["llegada"] = Conector.GetMySQLDateFormat(TRegreso.Text, true);
            query["llegadaf"] = Conector.GetMySQLDateFormat(TDevolucion.Text);

            if (string.IsNullOrEmpty((string)ViewState["id"]))
            {
                query["id"] = id;
                if (conector.QueryMod(query.GetInsert()) == -1)
                {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
            } else {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
            }

            if (!string.IsNullOrEmpty((string)ViewState["iddomicilio"])) {

                query = new Query("seguimiento_telefonico");

                query["status"] = DStatus.SelectedValue;
                query["status_obs"] = DObservaciones.SelectedValue;

                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.GetLastError();
                    return;
                }
            }

            conector.Commit();
            ((ing)Master).SetResultado("Orden de servicio " + id + " editada.");
        }
    }
}
