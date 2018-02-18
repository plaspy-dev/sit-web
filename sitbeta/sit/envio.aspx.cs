using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using SDG.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Diagnostics;
using SDG.EBUS.Motorola;
using Servientrega;
using System.IO;
using Alcatel;

public partial class sit_envio : System.Web.UI.Page
{
    public static string URLServientrega = ConfigurationManager.AppSettings["Servientrega:TrackingURL"];
    public const string GuiaGenerate = "0000000000";

    [Serializable]
    public class MultipleODS {
        public string ODS {get;set;}
        public string IdMov { get; set; }
        public string MotorolaWorkOrder { get; set; }
        public string samsungTicket { get; set; }
        public MultipleODS(string ods) {
            ODS = ods;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        DWT.Start();

        if (!IsPostBack)
        {
            TODS.Focus();
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            BAceptar.Enabled = usuario.CanInsert();
            
            DTVEntrega.MaximunValue =
                DTVEnvio.MaximunValue =
                DTVRegreso.MaximunValue =
                DTVLlegada.MaximunValue =
                DTVDevolucion.MaximunValue = DateTime.Now;

            TGuiaDevol.MaxLength = TGuiaEnvio.MaxLength = Shared.GetMaxLength(Shared.GetConfiguracion("guia").szReservado);
            RFGuiaDevol.ValidationExpression = RFGuiaEnvio.ValidationExpression = JavaScriptUtil.GetRegularExpression(Shared.GetConfiguracion("guia").szReservado);

            // creamos la mascara de las factura
            RFFactura.ValidationExpression = RFFactura2.ValidationExpression = "^" + Shared.GetConfiguracion("formatofactura").szReservado + "$";

            HGD.Visible= HGE.Visible = false;
            // List<string> mascaras = new List<string>();
            // string factura = JavaScriptUtil.ReplaceMask(Shared.GetConfiguracion("formatofactura").szReservado, ref mascaras);

                /*string extension = "";
                for (int i = 0; i < mascaras.Count; i++)
                {
                    if (extension.Length != 0)
                        extension += ",";
                    extension += "'" + Convert.ToChar(i + 97).ToString() + "': { validator: '" + mascaras[i] + "', cardinality: 1, casing: 'upper' } ";
                }

                if (extension.Length > 0)
                    extension = "$.extend($.inputmask.defaults.definitions, { " + extension + " });";*/
            JavaScriptUtil.RegisterScriptBlock(this, "factura", "$(function() { " + JavaScriptUtil.GetJavaScriptInputMask(".factura", "factura", Shared.GetConfiguracion("formatofactura").szReservado, true) + " });");

            SDevuelve.SelectParameters["usuario"].DefaultValue =
            SEntrega.SelectParameters["usuario"].DefaultValue = usuario.CanUpdate() ? ("-" + usuario.Id) : usuario.Id;
            SEntrega.SelectParameters["cac"].DefaultValue = usuario.GetCaCPrincipal();

            CUsuario.FillDropDown(DEntregadoPor, CUsuario.Grupos.Digitadores, SEntrega.SelectParameters["usuario"].DefaultValue, SEntrega.SelectParameters["cac"].DefaultValue, "");
            Shared.FillDropDown(DStatus, Shared.Tipos.DomicilioStatus);
            Shared.FillDropDown(DObservaciones, Shared.Tipos.DomicilioObservaciones, DStatus.SelectedValue);
            Shared.FillDropDown(DMensajero, Shared.Tipos.DomicilioMensajero, "0");
            Shared.FillDropDown(DDestino, Shared.Tipos.Sucursales, "(Ninguno)");
            Shared.FillDropDown(DRetorno, Shared.Tipos.Sucursales, "(Ninguno)");
            CUsuario.FillDropDown(DDevueltoPor, CUsuario.Grupos.Digitadores, SDevuelve.SelectParameters["usuario"].DefaultValue);
            CUsuario.FillDropDown(DEnviadoPor, CUsuario.Grupos.Digitadores, SDevuelve.SelectParameters["usuario"].DefaultValue);
            Shared.FillDropDown(DIncosistencias, Shared.Tipos.Inconsistencias);

            DWT.AddTime();
            using (CConector conector = new CConector())
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ods"]))
                {
                    if (!string.IsNullOrEmpty(Request.QueryString["modid"]))
                    {
                        UCAlerta.Visible = true;
                        UCAlerta.SetModificacion(conector, PageState.TipoDigitacion.Envio);
                        ((ing)(Page.Master)).SetODS(Request.QueryString["ods"]);
                        RestoreState(conector);
                    }
                    else
                    {
                        Query query = new Query("ods");
                        TablasH tablas = new TablasH();

                        query += "numero";
                        query += "factura";
                        query += "factura2";
                        query += "valorf";
                        query += "valorf2";
                        query += "observacionesEnvio";
                        query += "motorolaWorkOrder";
                        query += "samsungTicket";
                        query += "AlcatelCaseNumber";

                        MySqlDataReader reader = conector.Query(tablas.ParseQuery(query.GetSelect("numero=" + Query.GetValor(Request.QueryString["ods"])), Request.QueryString["ods"]));
                        if (reader != null && reader.Read())
                        {
                            DWT.AddTime();
                            PMultiple.Visible =
                            CMultiple.Visible = false;

                            PD.Visible = true;
                            ViewState["ods"] =
                                SDomicilio.SelectParameters["ods"].DefaultValue =
                                TODS.Text = reader["numero"].ToString();
                            ((ing)Master).SetODS(TODS.Text);
                            UCCorreccion.Visible = usuario.CanUpdate();
                            BAceptar.Enabled = usuario.CanInsert();

                            UCNuevaCorreccion.ODS = TODS.Text;

                            if (usuario.CanUpdate())
                            {
                                TObservaciones.Text = reader["observacionesEnvio"].ToString();
                            }
                            else LObservaciones.Text = reader["observacionesEnvio"].ToString();

                            TFactura.Text = reader["factura"].ToString();
                            TFactura2.Text = reader["factura2"].ToString();
                            try { TValor.Text = Convert.ToDouble(reader["valorf"]).ToString(CultureInfo.InvariantCulture); }
                            catch { }
                            try { TValor2.Text = Convert.ToDouble(reader["valorf2"]).ToString(CultureInfo.InvariantCulture); } catch { }
                            if (reader["motorolaWorkOrder"] != DBNull.Value)
                                ViewState["motorolaWorkOrder"] = reader["motorolaWorkOrder"].ToString();
                            if (reader["samsungTicket"] != DBNull.Value)
                                ViewState["samsungTicket"] = reader["samsungTicket"].ToString();
                            if (reader["AlcatelCaseNumber"] != DBNull.Value)
                                ViewState["AlcatelCaseNumber"] = reader["AlcatelCaseNumber"].ToString();
                            // verificamos la correccion
                            if (!string.IsNullOrEmpty(Request.QueryString["corId"]))
                                UCorreccionTop.Visible = UCorreccionTop.SetCorreccion(conector, Request.QueryString["corId"], TODS.Text);

                            DateTime ingreso = DateTime.Now;
                            Shared cac = null;

                            query = new Query("fechas");

                            query += "ingreso";
                            query += "reparacion";
                            query += "salidafinal";
                            DWT.AddTime();
                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                ingreso = (DateTime)reader["ingreso"];
                                ViewState["ingreso"] = ingreso;
                                ViewState["reparacion"] = reader["reparacion"];

                                JavaScriptUtil.RegisterScriptBlock(this, "ingreso", "var ingreso='" + Query.GetFromMySQLDate(ViewState["ingreso"], true) + "';");
                                JavaScriptUtil.RegisterScriptBlock(this, "reparacion", "var reparacion='" + Query.GetFromMySQLDate(usuario.CanUpdate() ? null : ViewState["reparacion"], true) + "';");

                                TEntrega.Text = Query.GetFromMySQLDate(reader["salidafinal"], true);
                                if (reader["reparacion"] != DBNull.Value)
                                    LDisponible.Text = "Disponible: " + Query.GetFromMySQLDate(reader["reparacion"], true);
                                else LDisponible.Text = "Teléfono en reparación";
                            }

                            query = new Query("clienteods");

                            query += "documento";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("ods=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read()) {
                                ViewState["documento"] = reader["documento"].ToString();
                            }

                            query = new Query("empleados");

                            query += "sucursal";
                            query += "entregadopor";
                            query += "digitadorEnvio";

                            object entregadoPor = null;
                            DWT.AddTime();
                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                entregadoPor = reader["entregadopor"];
                                Utilidades.SelectInDropDown(DEntregadoPor, entregadoPor, CUsuario.GetNombre(entregadoPor.ToString()));
                                cac = Shared.Get(reader["sucursal"].ToString());
                                ViewState["cac"] = cac;
                                JavaScriptUtil.RegisterScriptBlock(this, "cac", string.Format("var cac='{1}'; var cacId={0};", cac.Id, cac.Nombre));
                                ViewState["digitador"] = reader["digitadorEnvio"].ToString();
                                UCNuevaCorreccion.Visible = usuario.CanInsert() && !usuario.CanUpdate() && (usuario.GetCaCPrincipal() == Shared.CAC_INTERNO || usuario.GetCaCPrincipal() == Shared.CAC_ABIERTO || usuario.GetCaCPrincipal() == reader["sucursal"].ToString());
                            }

                            bool cambioIMEI = false;

                            query = new Query("descripcion");
                            query += "inconsistencia";
                            query += "observaciones";
                            query += "PropiedadesEx";
                            query += "nuevo_modelo";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                TInconsistencias.Text = reader["observaciones"].ToString();
                                Conector.SelectInComboText(DIncosistencias, "inconsistencia");
                                if (reader["nuevo_modelo"] != DBNull.Value && !string.IsNullOrEmpty(Shared.ExtractIMEI(reader["PropiedadesEx"].ToString())))
                                {
                                    cambioIMEI = true;
                                }
                            }
                            DWT.AddTime();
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

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                ViewState["id"] = reader["id"].ToString();

                                if (reader["enviadopor"] != DBNull.Value)
                                    Utilidades.SelectInDropDown(DDestino, reader["ciudad"], Shared.Get(reader["ciudad"].ToString()).Nombre);
                                if (reader["devueltopor"] != DBNull.Value)
                                    Utilidades.SelectInDropDown(DRetorno, reader["ciudadf"], Shared.Get(reader["ciudadf"].ToString()).Nombre);
                                Utilidades.SelectInDropDown(DEnviadoPor, reader["enviadopor"], CUsuario.GetNombre(reader["enviadopor"].ToString()));
                                Utilidades.SelectInDropDown(DDevueltoPor, reader["devueltopor"], CUsuario.GetNombre(reader["devueltopor"].ToString()));
                                TGuiaEnvio.Text = reader["guia"].ToString().Trim();
                                TGuiaDevol.Text = reader["guiaf"].ToString().Trim();

                                TEnvio.Text = Query.GetFromMySQLDate(reader["envio"]);
                                TLlegada.Text = Query.GetFromMySQLDate(reader["enviof"]);
                                TRegreso.Text = Query.GetFromMySQLDate(reader["llegada"], true);
                                TDevolucion.Text = Query.GetFromMySQLDate(reader["llegadaf"]);

                                if (TEnvio.Text.Length != 0)
                                {
                                    if (TRegreso.Text.Length == 0)
                                        LDisponible.Text = "";
                                    else LDisponible.Text = "Disponible: " + TRegreso.Text;
                                }
                                DTVEnvio.Visible = TEnvio.Text.Length == 0;

                                UpdateGuiaText(conector, TGuiaDevol.Text, HGuiaD, DGD);
                                UpdateGuiaText(conector, TGuiaEnvio.Text, HGuiaE, DGE);
                            }
                            DWT.AddTime();
                            query = new Query("telefono");
                            query += "modelo";
                            query += "esn";
                            query += "prestamo_imei";
                            query += "prestamo_modelo";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(Request.QueryString["ods"])), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                ViewState["modelo"] = reader["modelo"].ToString();
                                string imei = reader["esn"].ToString();
                                LModelo.Text = Shared.Get(reader["modelo"].ToString()).Nombre;

                                imei = Shared.ExtractIMEI(imei);
                                Shared mensaje = Shared.Get(Shared.Tipos.IMEIMensaje).Find(x => x.Nombre == imei);
                                if (mensaje != null)
                                    UW.AddAlert("<i class='fa fa-warning'></i> " + HttpUtility.HtmlEncode(mensaje.Descripcion));

                                if (!string.IsNullOrEmpty(reader["prestamo_imei"].ToString()))
                                {
                                    Shared modeloprestamo = Shared.Get(reader["prestamo_modelo"].ToString());
                                    UW.AddAlert(string.Format("<i class='fa fa-2x fa-mobile-phone'></i> Teléfono <b>{0}</b> de prestamo con <b>{1}</b>", modeloprestamo.Nombre, reader["prestamo_imei"]));
                                }
                            }

                            query = new Query("amdocs_case");

                            query += "id";
                            query += "estado";

                            reader = conector.Query(query.GetSelect("ods=" + Query.GetValor(TODS.Text)));
                            if (reader != null && reader.Read())
                            {
                                // Amdocs Disabled
                                // ViewState["idAmdocs"] = reader["id"].ToString();
                                // ViewState["estadoAmdocs"] = reader["estado"].ToString();
                            }

                            DWT.AddTime();
                            PDomicilio.Visible = GDomicilio.Rows.Count > 0;
                            int agendamiento = GDomicilio.GetGridColumnIndex("Agendamiento");
                            if (cac != null)
                            {
                                List<Shared> ciudades = Shared.Get(Shared.Tipos.Ciudades);
                                Shared ciudad = ciudades.Find(x => x.Nombre == cac.Descripcion);
                                if (ciudad != null)
                                {
                                    SMensajero.SelectParameters["ciudad"].DefaultValue = ciudad.Id;
                                    Shared.FillDropDown(DMensajero, Shared.Tipos.DomicilioMensajero, ciudad.Id);
                                }
                            }
                            DWT.AddTime();
                            for (int i = GDomicilio.Rows.Count - 1; i >= 0; i--)
                            {
                                if (!string.IsNullOrEmpty(HttpUtility.HtmlDecode(GDomicilio.Rows[i].Cells[agendamiento].Text).Trim()))
                                {
                                    SEntrega.SelectParameters["domicilio"].DefaultValue = CUsuario.UsuarioDomicilio;
                                    CUsuario.FillDropDown(DEntregadoPor, CUsuario.Grupos.Digitadores, SEntrega.SelectParameters["usuario"].DefaultValue, SEntrega.SelectParameters["cac"].DefaultValue, CUsuario.UsuarioDomicilio);
                                    Utilidades.SelectInDropDown(DEntregadoPor, entregadoPor, CUsuario.GetNombre(entregadoPor.ToString())); // volvemos a seleccionar quien lo entrega

                                    string texto = HttpUtility.HtmlDecode(GDomicilio.Rows[i].Cells[GDomicilio.GetGridColumnIndex("Status")].Text).Trim();

                                    Conector.SelectInComboText(DStatus, texto);

                                    bool enabled = usuario.CanInsert();
                                    if (DStatus.SelectedValue.Length != 0)
                                    {
                                        Shared item = Shared.Get(DStatus.SelectedValue);
                                        enabled = usuario.CanUpdate();// || (item.parametro1 != 1 && usuario.CanInsert());
                                    }
                                    DStatus_SelectedIndexChanged(sender, e);

                                    ViewState["iddomicilio"] = GDomicilio.DataKeys[i].Value.ToString();
                                    PStatus.Visible = true;
                                    DObservaciones.Enabled =
                                    DMensajero.Enabled =
                                    TComentarios.Enabled =
                                    DStatus.Enabled = enabled;

                                    Conector.SelectInComboText(DMensajero, HttpUtility.HtmlDecode(GDomicilio.Rows[i].Cells[GDomicilio.GetGridColumnIndex("Mensajero")].Text).Trim());
                                    if (DMensajero.Enabled && !usuario.CanUpdate())
                                        DMensajero.SelectedValue = "";
                                    texto = HttpUtility.HtmlDecode(GDomicilio.Rows[i].Cells[GDomicilio.GetGridColumnIndex("Observaciones")].Text).Trim();
                                    Shared.FillDropDown(DObservaciones, Shared.Tipos.DomicilioObservaciones, DStatus.SelectedValue);
                                    Conector.SelectInComboText(DObservaciones, texto);
                                    TComentarios.Text = GDomicilio.GetGridCellText("Comentarios", i);

                                    LC.Visible = cambioIMEI;
                                }
                            }
                            SEnvios.SelectParameters["ods"].DefaultValue = ViewState["ods"].ToString();
                            GEnvios.Columns[0].Visible = usuario.CanDelete();
                            PEnvios.Visible = GEnvios.Rows.Count > 0;

                            EnableFields();
                            UpdateValidators();
                            DWT.AddTime();
                            if (!BAceptar.Enabled)
                            {
                                Shared.DisableAllControls(Page.Master.FindControl("c").Controls, TODS, UCNuevaCorreccion);
                            }
                            if (!usuario.CanUpdate() && TEnvio.Enabled)
                            {
                                TEnvio.ReadOnly = Shared.DayDiff(DateTime.Now, ingreso) > 2;
                            }

                            // establecemos los cacs definitivos
                            if (DDestino.Enabled && DDestino.SelectedValue == "")
                            {
                                HDestino.NavigateUrl = "#";
                                HDestino.Attributes["onclick"] = string.Format("$('#{0}').val('{1}').change().focus(); return false;", DDestino.ClientID, Shared.CAC_INTERNO);
                            }
                            if (DRetorno.Enabled && DRetorno.SelectedValue == "")
                            {
                                HCiudad.NavigateUrl = "#";
                                if (cac != null)
                                    HCiudad.Attributes["onclick"] = string.Format("$('#{0}').val('{1}').change().focus(); return false;", DRetorno.ClientID, cac.Id);
                            }

                            if (!string.IsNullOrEmpty(GenerarServientrega.LoginServientrega))
                            {
                                if (cac != null)
                                {
                                    Shared.CAC cacinfo = cac.Desserialize<Shared.CAC>();
                                    if (cacinfo != null && !string.IsNullOrEmpty(cacinfo.Direccion))
                                    {
                                        HGE.Visible = !TGuiaEnvio.ReadOnly && TGuiaEnvio.Enabled;
                                        HGD.Visible = !TGuiaDevol.ReadOnly && TGuiaDevol.Enabled;
                                    } else if (Cliente.GetCliente((string)ViewState["documento"]) != null) {
                                        HGD.Visible = !TGuiaDevol.ReadOnly && TGuiaDevol.Enabled;
                                    }
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty((string)ViewState["digitador"])) // la ODS ya tenia digitador
                            ViewState["original"] = Serializar.Compress(UTF8Encoding.UTF8.GetBytes(PageState.SaveState(Controls, "", LObservaciones.ID)));
                    }
                } else if (!string.IsNullOrEmpty(Request.QueryString["pg"])) {
                    List<string> guias = Request.QueryString["pg"].Split(',').ToList();
                    PG.Visible = guias.Count > 0;
                    RG.DataSource = guias.Select(x => new { Guia = x });
                    RG.DataBind();
                }
            }
        }

        JavaScriptUtil.RegisterStartUpBlock(this);
        DWT.Stop();
    }

    protected static void UpdateGuiaText(Conector conector, string guia, HyperLink link, HyperLink downloadLink) {
        if (!Guia.IsGuia(guia))
            return;
        link.NavigateUrl = string.Format(URLServientrega, guia);
        downloadLink.Visible = !string.IsNullOrEmpty(GenerarServientrega.LoginServientrega);
        downloadLink.NavigateUrl += guia + ".pdf";
        InformacionGuiaMov info = Guia.GetGuia(conector, guia);
        if (info != null)
        {
            DateTime? date = Guia.ParseDate(info.FecEst);
            string texto = "";
            if (date != null)
                texto += date.ToString() + "\n";
            texto += info.EstAct + "\n";
            texto += info.Mov.Last().NomMov;
            link.ToolTip = texto;
            // link.Text = texto;
        }
    }

    protected bool RestoreState(Conector conector) {

        PD.Visible = true;
        CMultiple.Visible = false;
        Shared cac = Shared.Get(conector.QueryString("SELECT sucursal FROM empleados WHERE id=" + Query.GetValor(TODS.Text)));
        ViewState["cac"] = cac;
        JavaScriptUtil.RegisterScriptBlock(this, "cac", string.Format("var cac='{1}'; var cacId={0};", cac.Id, cac.Nombre));
        EnableFields();
        PEnvios.Visible = false;
        BAceptar.Enabled = false;
        Shared.DisableAllControls(Page.Master.FindControl("c").Controls, UCNuevaCorreccion, TODS); // volvemos a desactivar los campos porque enablefields activa algunos

        UpdateGuiaText(conector, TGuiaDevol.Text, HGuiaD, DGD);
        UpdateGuiaText(conector, TGuiaEnvio.Text, HGuiaE, DGE);

        return true;
    }

    protected void EnableFields() {

        CUsuario usuario = (CUsuario)Usuario.GetInstance();
        Shared cac = (Shared)ViewState["cac"];
        bool reparado = ViewState["reparacion"] != DBNull.Value;
        if (cac == null)
            return;

        if (!string.IsNullOrEmpty(cac.szReservado)) { // solo si es un CAC
            // sacamos los codigos de los CACs
            string valores = "var cacs=new Array();";
            /*if (DDestino.Items.Count < 2)
                DDestino.DataBind();*/
            for (int i = 0; i < DDestino.Items.Count; i++)
            {
                if (DDestino.Items[i].Value.Length > 0)
                {
                    Shared info = Shared.Get(DDestino.Items[i].Value);
                    if (!string.IsNullOrEmpty(info.szReservado))
                        valores += string.Format("cacs[{0}]='{1}';", info.Id, info.szReservado);
                }
            }
            JavaScriptUtil.RegisterScriptBlock(this, "cacs", valores);
        }

        PInconsistencias.Visible = TEnvio.Text.Length > 0;
        PInconsistencias.Visible = TLlegada.Text.Length > 0 && (TInconsistencias.Text.Length > 0 || DIncosistencias.SelectedValue != "" || usuario.CanUpdate());
        PEntregaAlUsuario.Visible = /*cac.szReservado.Length != 0 &&*/ reparado;
        PFactura.Visible = reparado || usuario.CanUpdate();
        BAceptar.Enabled= usuario.CanUpdate() || (usuario.CanInsert() && ((cac.szReservado.Length==0 && TDevolucion.Text.Length==0) || (cac.szReservado.Length!=0 && TEntrega.Text.Length==0)));
        BAgregar.Visible = usuario.CanUpdate() && TEntrega.Text.Length == 0;

        // verificamos la fecha de reparacion
        DEntregadoPor.Enabled =
            TEntrega.Enabled =
            TFactura.Enabled =
            TValor.Enabled =
            TFactura2.Enabled =
            TValor2.Enabled = reparado || usuario.CanUpdate();

        DRetorno.Enabled =
            DDevueltoPor.Enabled =
            TGuiaDevol.Enabled =
            TDevolucion.Enabled =
            TRegreso.Enabled = reparado || usuario.CanUpdate() || usuario.GetCaCPrincipal()==cac.Id;

        REntregadoPor.Visible =
            REntrega.Visible = reparado;

        RRetorno.Visible =
            RDevueltoPor.Visible =
            RGuiaDevol.Visible =
            RDevolucion.Visible =
            RRegreso.Visible =
            reparado || usuario.GetCaCPrincipal()==cac.Id;

        RFactura.Visible = RValor.Visible = false;

        if (reparado && cac.szReservado.Length > 0 && !string.IsNullOrEmpty((string)ViewState["ods"]))
        { // es un CAC y tambien ya esta reparado.
            using (CConector conector = new CConector()) {
                string resultado= conector.QueryString(string.Format("SELECT 1 FROM partes WHERE ods={0} AND autorizado=1 LIMIT 1", Query.GetValor(ViewState["ods"].ToString())));
                if (resultado == "1")
                {
                    RFactura.Visible = RValor.Visible = true;
                    // RFactura.Enabled = RValor.Enabled = true;
                } else {
                    resultado = conector.QueryString(string.Format("SELECT 1 AS autorizado FROM descripcion LEFT JOIN shared ON (shared.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))"
                                                                + " WHERE descripcion.id={0} AND ( shared.nombre LIKE '%rep%fuer%garan%' OR shared.nombre LIKE '%revisi%on%osto%' )"
                                                                , Query.GetValor(ViewState["ods"].ToString())));
                    if (resultado == "1")
                    {
                        RFactura.Visible = RValor.Visible = true;
                        // RFactura.Enabled = RValor.Enabled = true;
                    } else {
                        resultado = conector.QueryString(string.Format("SELECT 1 AS autorizado FROM descripcion"
                                                                    + " LEFT JOIN telefono ON (telefono.id=descripcion.id)"
                                                                    + " LEFT JOIN shared ON (shared.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))"
                                                                    + " LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)"
                                                                    + " LEFT JOIN shared AS etemp ON (etemp.nReservado=21 AND etemp.szReservado=modelo.parametro1 AND etemp.nombre=shared.id)"
                                                                    + " WHERE descripcion.id={0}"
                                                                    + " AND etemp.parametro1=1;"
                                                                    + " ", Query.GetValor(ViewState["ods"].ToString())));
                        if (resultado == "1")
                        {
                            RFactura.Visible = RValor.Visible = true;
                            // RFactura.Enabled = RValor.Enabled = true;
                        }
                    }
                }
            }
        }

        // es una regional?
        DDestino.Enabled =
            DEnviadoPor.Enabled =
            TEnvio.Enabled = cac.szReservado.Length != 0 || usuario.CanUpdate();

        RDestino.Visible =
            REnviadoPor.Visible =
            REnvio.Visible = cac.szReservado.Length != 0;


        // listo ahora habilitamos segun el privilegio del usuario
        UpdateDropDown(usuario, DDestino);
        UpdateDropDown(usuario, DEnviadoPor);
        UpdateDropDown(usuario, DRetorno);
        UpdateDropDown(usuario, DDevueltoPor);
        UpdateDropDown(usuario, DEntregadoPor);
        UpdateDropDownDomicilio(usuario, DStatus);
        UpdateDropDownDomicilio(usuario, DMensajero);
        UpdateDropDownDomicilio(usuario, DObservaciones);
        UpdateTextBox(usuario, TGuiaEnvio);
        UpdateTextBox(usuario, TGuiaDevol);
        UpdateTextBox(usuario, TEnvio);
        UpdateTextBox(usuario, TRegreso);
        UpdateTextBox(usuario, TLlegada);
        UpdateTextBox(usuario, TDevolucion);
        UpdateTextBox(usuario, TEntrega);
    
        DTVRegreso.Visible = TRegreso.Enabled;
        DTVDevolucion.Visible = TDevolucion.Enabled;
    }

    protected void UpdateDropDownDomicilio(Usuario usuario, DropDownList drop) {
        if (drop.Enabled) {
            if (drop.SelectedValue.Length != 0) {
                Shared item = Shared.Get(DStatus.SelectedValue);
                drop.Enabled = usuario.CanUpdate() || (item.parametro1 != 1 && usuario.CanInsert());
            }
        }
    }

    protected void UpdateDropDown(Usuario usuario, DropDownList drop) {
        if (drop.Enabled)
            drop.Enabled = usuario.CanUpdate() || drop.SelectedValue.Length==0;
    }

    protected void UpdateTextBox(Usuario usuario, TextBox text) {
        if (text.Enabled)
            text.Enabled = usuario.CanUpdate() || text.Text.Length == 0;
    }

    protected void BBuscar_Clicked(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void BAgregar_Click(object sender, EventArgs e) {

        LMensaje.Text = "";
        UpdateValidators();
        REnvio.Enabled = true;
        RLlegada.Enabled = true;
        Validate();
        if (!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            conector.StartTransaction();
            Query query = new Query("movimientos");
            string ods =ViewState["ods"].ToString();

            query["ciudad"] = DDestino.SelectedValue;
            query["ciudadf"] = DRetorno.SelectedValue;
            query["enviadopor"] = DEnviadoPor.SelectedValue;
            query["devueltopor"] = DDevueltoPor.SelectedValue;
            query["guia"] = TGuiaEnvio.Text.Trim().ToUpper();
            query["guiaf"] = TGuiaDevol.Text.Trim().ToUpper();
            query["envio"] = Query.GetMySQLDateFormat(TEnvio.Text);
            query["enviof"] = Query.GetMySQLDateFormat(TLlegada.Text);
            query["llegada"] = Query.GetMySQLDateFormat(TRegreso.Text, true);
            query["llegadaf"] = Query.GetMySQLDateFormat(TDevolucion.Text);
            query["ods"] = ods;

            if (conector.QueryMod(query.GetInsert()) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            query = new Query("movimiento");

            if (conector.QueryMod(query.GetDelete("id=" + Query.GetValor(ods))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            conector.Commit();
            ((ing)Master).SetResultado("Orden de servicio " + ods + " editada.", Request.Url.AbsolutePath + "?ods=" + ods + "&corId=" + Request.QueryString["corId"]);
        }
    }

    protected void UpdateValidators() {

        Usuario usuario = Usuario.GetInstance();

        DTVEntrega.MaximunValue =
                DTVEnvio.MaximunValue =
                DTVRegreso.MaximunValue =
                DTVLlegada.MaximunValue =
                DTVDevolucion.MaximunValue = DateTime.Now;

        DTVEnvio.MinumunValue = usuario.CanUpdate() ? Shared.GetMaximunDateTime(ViewState["ingreso"]) : DateTime.Now.Date;
        DTVLlegada.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], TEnvio.Text);
        DTVDevolucion.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], usuario.CanUpdate() ? null : ViewState["reparacion"], TEnvio.Text, TLlegada.Text);
        DTVRegreso.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], usuario.CanUpdate() ? null : ViewState["reparacion"], TEnvio.Text, TLlegada.Text, TDevolucion.Text);
        DTVEntrega.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], usuario.CanUpdate() ? null : ViewState["reparacion"], TEnvio.Text, TLlegada.Text, TDevolucion.Text, TRegreso.Text);

        REnviadoPor.Enabled=
            RGuiaEnvio.Enabled= 
            RDestino.Enabled = TEnvio.Text.Length > 0;

        REnvio.Enabled = TLlegada.Text.Length > 0 || DDestino.SelectedValue!="" || DEnviadoPor.SelectedValue!="" || TGuiaEnvio.Text.Length>0;
        if (REnvio.Enabled)
            RGuiaEnvio.Enabled = TLlegada.Text.Length > 0;

        RLlegada.Enabled = 
            RRetorno.Enabled =
            RDevueltoPor.Enabled =
            RGuiaDevol.Enabled = TDevolucion.Text.Length > 0;

        RDevolucion.Enabled = TRegreso.Text.Length > 0 || DRetorno.SelectedValue!="" || DDevueltoPor.SelectedValue!="" || TGuiaDevol.Text.Length>0;

        RRegreso.Enabled = TEntrega.Text.Length > 0 && TEnvio.Text.Length>0;
        RMensajero.Enabled= 
        RStatus.Enabled=
            RObservaciones.Enabled=
            REntregadoPor.Enabled = TEntrega.Text.Length > 0;

        RFactura.Enabled = RValor.Enabled = TEntrega.Text.Length > 0;

        // no tiene parametros de las observaciones
        if(RObservaciones.Enabled)
            RObservaciones.Enabled = DObservaciones.Items.Count > 1 || (DObservaciones.Items.Count > 0 && DObservaciones.Items[0].Value!="");

        Shared item= Shared.Get(DStatus.SelectedValue);
        if (DStatus.SelectedValue.Length == 0)
            RComentarios.Enabled = false;
        else RComentarios.Enabled = !item.parametro1.HasValue || item.parametro1.Value != 1;
        RMensajero.Enabled = DStatus.SelectedItem.Text.ToLower() != "no entregado";

        REntrega.Enabled = DEntregadoPor.SelectedValue != "";
    }

    protected void DStatus_SelectedIndexChanged(object sender, EventArgs e) {
        
        Shared item = Shared.Get(DStatus.SelectedValue);
        if(DStatus.SelectedValue.Length==0)
            RComentarios.Enabled=false;
        else RComentarios.Enabled = !item.parametro1.HasValue || item.parametro1.Value != 1;
        RMensajero.Enabled = DStatus.SelectedItem.Text.ToLower() != "no entregado";
        Shared.FillDropDown(DObservaciones, Shared.Tipos.DomicilioObservaciones, DStatus.SelectedValue);
    }

    public static bool GenerarGuia(CConector conector, TextBox tguia, Label message, List<string> GuiasGeneradas, string ods, string observaciones, string remitente, string destino, bool cliente, string idUnidad) {

        if (tguia.Text != GuiaGenerate || !tguia.Enabled || tguia.ReadOnly)
            return true;
        if (string.IsNullOrEmpty(remitente)) {
            message.Text = "Por favor seleccione un remitente";
            return false;
        }
        if (string.IsNullOrEmpty(destino)) {
            message.Text = "Por favor seleccione un destino";
            return false;
        }
        if (remitente != Shared.CAC_INTERNO && destino != Shared.CAC_INTERNO) {
            message.Text = "No se puede generar guías para este destino";
            return false;
        }
        if (remitente == destino) {
            message.Text = "El remitente y el destino no pueden ser el mismo";
            return false;
        }
        if (string.IsNullOrEmpty(idUnidad)) {
            message.Text = "No se ha definido unidad de empaque";
            return false;
        }
        Shared unidad = Shared.Get(idUnidad);
        try
        {
            string guia = cliente ? GenerarServientrega.GenerateGuia(conector, Shared.Get(remitente), Cliente.GetCliente(destino), ods, observaciones, unidad)
                : GenerarServientrega.GenerateGuia(conector, Shared.Get(remitente), Shared.Get(destino), ods, observaciones, unidad);
            if (string.IsNullOrEmpty(guia)) {
                message.Text = "No se pudo generar guía";
                return false;
            }
            tguia.Text = guia;
            GuiasGeneradas.Add(guia);
            return true;
        }
        catch (Exception ex)
        {
            message.Text = ex.Message;
        }
        return false;
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        UpdateValidators();
        Validate("");
        if (!IsValid)
            return;

        if (!UCCorreccion.IsValid())
        {
            LMensaje.Text = "Por favor seleccione un tipo de correción.";
            return;
        }

        // verificamos que se escoja el usuario domicilio.
        if(DStatus.SelectedIndex!=-1) {
            if(DStatus.SelectedItem.Text.ToLower()=="entregado") {
                if(DEntregadoPor.SelectedValue!=CUsuario.UsuarioDomicilio) {
                    LMensaje.Text="Por favor seleccione una persona que entrega valida (" + CUsuario.GetNombre(CUsuario.UsuarioDomicilio) + ").";
                    return;
                }
            } else {
                if(DEntregadoPor.SelectedValue==CUsuario.UsuarioDomicilio) {
                    LMensaje.Text = "Por favor seleccione una persona que entrega valida, diferente a " + CUsuario.GetNombre(CUsuario.UsuarioDomicilio) + ".";
                    return;
                }
            }
        }

        using (CConector conector = new CConector())
        {
            Shared cac = (Shared)ViewState["cac"];
            List<string> GuiasGeneradas = new List<string>();
            string id = ViewState["ods"].ToString();

            if(HGE.Visible)
                if (!GenerarGuia(conector, TGuiaEnvio, LMensaje, GuiasGeneradas, id, id, cac.Id, DDestino.SelectedValue, false, DUnidad.SelectedValue))
                    return;

            if (HGD.Visible)
            {
                if (!GenerarGuia(conector, TGuiaDevol, LMensaje, GuiasGeneradas, id, id
                    , string.IsNullOrEmpty(cac.szReservado) ? Shared.CAC_INTERNO : DDestino.SelectedValue
                    , string.IsNullOrEmpty(cac.szReservado) ? (string)ViewState["documento"] : DRetorno.SelectedValue
                    , string.IsNullOrEmpty(cac.szReservado), DUnidad.SelectedValue))
                    return;
            }

            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            conector.StartTransaction();
            Query query = new Query("ods");

            query["factura"]= TFactura.Text;
            query["factura2"]= TFactura2.Text;
            query["valorf"]= TValor.Text.Replace("$", "").Replace(",", "");
            query["valorf2"]= TValor2.Text.Replace("$", "").Replace(",", "");
            string temp=TObservaciones.Text;
            if(LObservaciones.Text.Length>=0)
                temp= LObservaciones.Text+"\r\n" + temp;
            query["observacionesEnvio"] = temp.ToUpper();

            if(conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id)))==-1) {

                LMensaje.Text = conector.LastError;
                return;
            }

            query = new Query("fechas");

            query["salidafinal"]= Query.GetMySQLDateFormat(TEntrega.Text, true);
            query["lastAccess"] = "SYSDATE()";

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            query = new Query("empleados");

            query["entregadopor"]= DEntregadoPor.SelectedValue;
            query["digitadorEnvio"] = usuario.GetID();

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            query = new Query("descripcion");
            query["inconsistencia"]= DIncosistencias.SelectedValue;
            query["observaciones"]=TInconsistencias.Text.ToUpper();

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            query = new Query("movimiento");

            query["ciudad"] = DDestino.SelectedValue;
            query["ciudadf"] = DRetorno.SelectedValue;
            query["enviadopor"]= DEnviadoPor.SelectedValue;
            query["devueltopor"]= DDevueltoPor.SelectedValue;
            query["guia"] = TGuiaEnvio.Text.Trim().ToUpper();
            query["guiaf"] = TGuiaDevol.Text.Trim().ToUpper();
            query["envio"] = Query.GetMySQLDateFormat(TEnvio.Text);
            query["enviof"] = Query.GetMySQLDateFormat(TLlegada.Text);
            query["llegada"] = Query.GetMySQLDateFormat(TRegreso.Text, true);
            query["llegadaf"] = Query.GetMySQLDateFormat(TDevolucion.Text);

            if (string.IsNullOrEmpty((string)ViewState["id"]))
            {
                query["id"] = id;
                if (conector.QueryMod(query.GetInsert()) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            } else {
                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            if (!string.IsNullOrEmpty((string)ViewState["iddomicilio"])) {

                query = new Query("seguimiento_domicilio");

                query["status"] = DStatus.SelectedValue;
                query["status_obs"] = DObservaciones.SelectedValue;
                query["mensajero"] = DMensajero.SelectedValue;
                query["observaciones_entrega"] = TComentarios.Text;

                if (conector.QueryMod(query.GetUpdate("seguimiento=" + Query.GetValor(ViewState["iddomicilio"].ToString()))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            // Guardamos la correccion
            if (!UCorreccionTop.UpdateCorreccion(conector))
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            if (!string.IsNullOrEmpty((string)ViewState["idAmdocs"]))
            {
                if (TEntrega.Text.Length>0)
                {
                    AmdocsStatus.Estado estado= AmdocsStatus.GetEnumEstado(ViewState["estadoAmdocs"].ToString());
                    if (DEntregadoPor.SelectedValue == CUsuario.UsuarioDomicilio)
                        estado = AmdocsStatus.Estado.Domicilio;
                    else switch (estado)
                    {
                        case AmdocsStatus.Estado.IMEIRepaired:
                            estado = AmdocsStatus.Estado.EnviadoReparado;
                            break;
                        case AmdocsStatus.Estado.IMEIReplaced:
                            estado = AmdocsStatus.Estado.EnviadoCambiado;
                            break;
                        case AmdocsStatus.Estado.Rechazado:
                            estado = AmdocsStatus.Estado.EnviadoRechazado;
                            break;
                    }
                    
                    if (!ESB.UpdateCaseAmdocs(conector, (string)ViewState["idAmdocs"], id, estado, null))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                    
                    // este estado siempre lo rechaza
                    /*if (!ESB.UpdateCaseAmdocs(conector, (string)ViewState["idAmdocs"], id, AmdocsStatus.Estado.CerradoFinal, null))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }*/
                }
            }

            if (!string.IsNullOrEmpty(ViewState["AlcatelCaseNumber"] as string) && TLlegada.Text.Length>0) {
                string caseId = ViewState["AlcatelCaseNumber"] as string;
                if (caseId.StartsWith(AlcatelUtils.AdvanceExchangePrefix)) {
                } else if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.AlcatelDeviceSendToCustomer)) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            // Huawei no se actualiza cuando se modifica la ODS por aca.
            /*if (!string.IsNullOrEmpty(HuaweiUtils.EndPoint))
            {
                Shared modelo = Shared.Get((string)ViewState["modelo"]);
                if (modelo.parametro1 != null && modelo.parametro1.ToString() == HuaweiUtils.IdMarca)
                {
                    if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.HuaweiUpdate))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
            }*/

            /*if (!string.IsNullOrEmpty((string)ViewState["motorolaWorkOrder"])) // actualizamos motorola
            {
                if (!string.IsNullOrEmpty(cac.szReservado)) // es un cac
                {
                    if (TLlegada.Text.Length > 0 && TLlegada.Text != PageState.GetValue((byte[])ViewState["original"], TLlegada.ID))
                    {
                        if ((!string.IsNullOrEmpty(MotorolaUtil.MotorolaEndPointWS) 
                            && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.CustomShippingType.ReceiveFromL2).ToString(), ESB.NombreWebService.MotorolaShipWS))
                            || (!string.IsNullOrEmpty(MotorolaUtil.MotorolaSFTPServer) 
                                && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.EstadoArchivosPlanos.ItemsReceivedFromL2).ToString(), ESB.NombreWebService.MotorolaShip)))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                    if (TRegreso.Text.Length > 0 && TRegreso.Text != PageState.GetValue((byte[])ViewState["original"], TRegreso.ID))
                    {
                        if ((!string.IsNullOrEmpty(MotorolaUtil.MotorolaEndPointWS)
                            && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.CustomShippingType.ReceiveFromL3L4).ToString(), ESB.NombreWebService.MotorolaShipWS))
                            || (!string.IsNullOrEmpty(MotorolaUtil.MotorolaSFTPServer)
                                && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.EstadoArchivosPlanos.ItemsReceivedFromL3).ToString(), ESB.NombreWebService.MotorolaShip)))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                    if (TEnvio.Text.Length > 0 && TEnvio.Text != PageState.GetValue((byte[])ViewState["original"], TEnvio.ID))
                    {
                        if ((!string.IsNullOrEmpty(MotorolaUtil.MotorolaEndPointWS)
                            && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.CustomShippingType.ShipToL3L4).ToString(), ESB.NombreWebService.MotorolaShipWS))
                            || (!string.IsNullOrEmpty(MotorolaUtil.MotorolaSFTPServer)
                                && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.EstadoArchivosPlanos.ItemsShippedFromL2).ToString(), ESB.NombreWebService.MotorolaShip)))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                    if (TEntrega.Text.Length > 0 && TEntrega.Text != PageState.GetValue((byte[])ViewState["original"], TEntrega.ID))
                    {
                        if ((!string.IsNullOrEmpty(MotorolaUtil.MotorolaEndPointWS)
                            && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.CustomShippingType.ReturnToCustomer).ToString(), ESB.NombreWebService.MotorolaShipWS))
                            || (!string.IsNullOrEmpty(MotorolaUtil.MotorolaSFTPServer)
                                && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.EstadoArchivosPlanos.ItemsReturnedtoCustomer).ToString(), ESB.NombreWebService.MotorolaShip)))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                } else { // es una regional
                    if (TDevolucion.Text.Length > 0 && TDevolucion.Text != PageState.GetValue((byte[])ViewState["original"], TDevolucion.ID))
                    {
                        if ((!string.IsNullOrEmpty(MotorolaUtil.MotorolaEndPointWS)
                            && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.CustomShippingType.ReturnToRegional).ToString(), ESB.NombreWebService.MotorolaShipWS))
                            || (!string.IsNullOrEmpty(MotorolaUtil.MotorolaSFTPServer)
                                && !ESB.InsertWebService(conector, id, ((int)ArchivoPlano.EstadoArchivosPlanos.ItemsReturntoCustomerRegional).ToString(), ESB.NombreWebService.MotorolaShip)))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                }
            }*/

            /*if (!string.IsNullOrEmpty((string)ViewState["samsungTicket"]))
            {
                Shared cac = (Shared)ViewState["cac"];
                string estadoSamsung = "";
                if (TEntrega.Text.Length > 0 || (string.IsNullOrEmpty(cac.szReservado) && TDevolucion.Text.Length>0)) {// no es un cac
                    estadoSamsung = "ST040;HG005";
                }

                if (!ESB.InsertWebService(conector, id, estadoSamsung, ESB.NombreWebService.SamsungUpdate))
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }*/

            if (!string.IsNullOrEmpty((string)ViewState["digitador"]))
            {
                LMensaje.Text = UCCorreccion.InsertCorrecciones(conector, id, ViewState["digitador"].ToString(), usuario.GetID(), "3");
                if (LMensaje.Text.Length != 0) // salio un error en la inserccion
                    return;
            }

            if (!ODS.UpdateDomicilio(conector, id))
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            if (!PageState.SaveODS(conector, id, usuario.Id, PageState.TipoDigitacion.Envio, (byte[])ViewState["original"]))
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            conector.Commit();

            ((ing)Master).SetParametros("?ods=" + id);
            ((ing)Master).SetResultado("Orden de servicio " + id + " editada.",
                GuiasGeneradas.Count > 0 ? string.Format("~/ODS/Envio?pg=" + string.Join(",", GuiasGeneradas)) : null);
        }
    }

    protected void BBuscarM_Clicked(object sender, EventArgs e)
    {
        TODSM.Focus();
        LMultiple.Text = "";
        TODSM.Text = TODSM.Text.Trim();
        if (TODSM.Text.Length == 0)
            return;

        List<MultipleODS> odss = (List<MultipleODS>)ViewState["multiple"];
        if (odss == null)
            odss = new List<MultipleODS>();

        // verificamos que no se encuentre repetida.
        List<MultipleODS> resultado=odss.Where(x => x.ODS == TODSM.Text).ToList();
        if (resultado.Count>0)
        {
            LMultiple.Text = "ODS existente en la línea " + (odss.IndexOf(resultado[0]) + 1);
            return;
        }

        MultipleODS ods = new MultipleODS(TODSM.Text);

        using (CConector conector = new CConector())
        {
            CUsuario usuario= (CUsuario)CUsuario.GetInstance();
            Shared cac = null;
            Query query = new Query("ods");

            query += "numero";
            query += "motorolaWorkOrder";
            query += "samsungTicket";

            MySqlDataReader reader = conector.Query(query.GetSelect("numero=" + Query.GetValor(TODSM.Text)));
            if (reader != null && reader.Read())
            {
                ods.ODS= TODSM.Text = reader["numero"].ToString();
                ods.MotorolaWorkOrder = reader["motorolaWorkOrder"].ToString();
                ods.samsungTicket = reader["samsungTicket"].ToString();

                ((ing)Master).SetODS(TODSM.Text);
                BAceptarM.Enabled = usuario.CanInsert();

                query = new Query("fechas");

                query += "ingreso";
                query += "reparacion";
                query += "salidafinal";

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODSM.Text)));
                if (reader != null && reader.Read())
                {
                    if (reader["salidafinal"] != DBNull.Value) {
                        LMultiple.Text = "Orden de servicio entregada el " + Query.GetFromMySQLDate(reader["salidafinal"], true);
                        return;
                    }
                    if(ViewState["laboratorio"]==null)
                        ViewState["laboratorio"] = reader["reparacion"]==DBNull.Value;
                    if ((bool)ViewState["laboratorio"] != (reader["reparacion"] == DBNull.Value)) {
                        LMultiple.Text = reader["reparacion"] == DBNull.Value ? "Teléfono en reparación" : "Teléfono reparado";
                        return;
                    }

                    ViewState["ingreso"] = Shared.GetMaximunDateTime(ViewState["ingreso"], reader["ingreso"]);
                    JavaScriptUtil.RegisterScriptBlock(this, "ingreso", "var ingreso='" + Query.GetFromMySQLDate(ViewState["ingreso"], true) + "';");

                    if (reader["reparacion"] == DBNull.Value)
                        ViewState["reparacion"] = reader["reparacion"];
                    else ViewState["reparacion"] = Shared.GetMaximunDateTime(ViewState["reparacion"], reader["reparacion"]);
                    JavaScriptUtil.RegisterScriptBlock(this, "reparacion", "var reparacion='" + Query.GetFromMySQLDate(ViewState["reparacion"], true) + "';");
                }

                query = new Query("empleados");

                query += "sucursal";

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODSM.Text)));
                if (reader != null && reader.Read())
                {
                    if(ViewState["cac"]==null)
                        ViewState["cac"] = Shared.Get(reader["sucursal"].ToString());
                    cac= (Shared)ViewState["cac"];
                    JavaScriptUtil.RegisterScriptBlock(this, "cac", string.Format("var cac='{1}'; var cacId={0};", cac.Id, cac.Nombre));
                    if (cac.Id != reader["sucursal"].ToString())
                    {
                        LMultiple.Text = "CAC de ingreso diferente actual: " + cac.Nombre + ", nuevo: " + Shared.Get(reader["sucursal"].ToString()).Nombre;
                        return;
                    }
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

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODSM.Text)));
                if (reader != null && reader.Read())
                {
                    ods.IdMov= reader["id"].ToString();

                    if(reader["llegada"]!=DBNull.Value) {

                        LMultiple.Text = "ODS devuelta el " + Query.GetFromMySQLDate(reader["llegada"], true);
                        return;
                    }

                    if (ViewState["cacdestino"] == null)
                    {
                        Utilidades.SelectInDropDown(DDestino, reader["ciudad"], Shared.Get(reader["ciudad"].ToString()).Nombre);
                        ViewState["cacdestino"] = DDestino.SelectedValue;
                        DDestino.Enabled = DDestino.SelectedValue == "";
                    }
                    if (DDestino.SelectedValue != reader["ciudad"].ToString()) {
                        LMultiple.Text = "CAC de destino diferente.";
                        return;
                    }

                    if (ViewState["cacdevolucion"] == null)
                    {
                        Utilidades.SelectInDropDown(DRetorno, reader["ciudadf"], Shared.Get(reader["ciudadf"].ToString()).Nombre);
                        ViewState["cacdevolucion"] = DRetorno.SelectedValue;
                        DRetorno.Enabled = DRetorno.SelectedValue == "";
                    }
                    if (DRetorno.SelectedValue != reader["ciudadf"].ToString())
                    {
                        LMultiple.Text = "CAC de devolución diferente.";
                        return;
                    }
                    if (ViewState["enviadopor"] == null)
                    {
                        ViewState["enviadopor"] = reader["enviadopor"] == DBNull.Value;
                        DEnviadoPor.Enabled = reader["enviadopor"] == DBNull.Value;
                    }
                    if ((bool)ViewState["enviadopor"] != (reader["enviadopor"] == DBNull.Value)) {
                        LMultiple.Text = "ODS no coincidente en 'Enviado por'";
                        return;
                    }
                    if (ViewState["devueltopor"] == null)
                    {
                        ViewState["devueltopor"] = reader["devueltopor"] == DBNull.Value;
                        DDevueltoPor.Enabled = reader["devueltopor"] == DBNull.Value;
                    }
                    if ((bool)ViewState["devueltopor"] != (reader["devueltopor"] == DBNull.Value))
                    {
                        LMultiple.Text = "ODS no coincidente en 'Devuelto por'";
                        return;
                    }
                    if (ViewState["guia"] == null) {
                        ViewState["guia"] = reader["guia"] == DBNull.Value;
                        TGuiaEnvio.Enabled = reader["guia"] == DBNull.Value;
                    }
                    if ((bool)ViewState["guia"] != (reader["guia"] == DBNull.Value))
                    {
                        LMultiple.Text = "ODS no coincidente en 'No. Guía de envío'";
                        return;
                    }

                    if (ViewState["guiaf"] == null){ 
                        ViewState["guiaf"] = reader["guiaf"] == DBNull.Value;
                        TGuiaDevol.Enabled = reader["guiaf"] == DBNull.Value;
                    }
                    if ((bool)ViewState["guiaf"] != (reader["guiaf"] == DBNull.Value))
                    {
                        LMultiple.Text = "ODS no coincidente en 'No. Guía devolución'";
                        return;
                    }
                    if (ViewState["envio"] == null){
                        ViewState["envio"] = reader["envio"] == DBNull.Value;
                        DTVEnvio.Enabled = TEnvio.Enabled = reader["envio"] == DBNull.Value;
                    }
                    if ((bool)ViewState["envio"] != (reader["envio"] == DBNull.Value))
                    {
                        LMultiple.Text = "ODS no coincidente en 'Fecha envío'";
                        return;
                    }
                    if (ViewState["enviof"] == null){
                        ViewState["enviof"] = reader["enviof"] == DBNull.Value;
                        TLlegada.Enabled = reader["enviof"] == DBNull.Value;
                    }
                    if ((bool)ViewState["enviof"] != (reader["enviof"] == DBNull.Value))
                    {
                        LMultiple.Text = "ODS no coincidente en 'Fecha llegada'";
                        return;
                    }

                    if (ViewState["llegadaf"] == null){
                        ViewState["llegadaf"] = reader["llegadaf"] == DBNull.Value;
                        TDevolucion.Enabled = reader["llegadaf"] == DBNull.Value;
                    }
                    if ((bool)ViewState["llegadaf"] != (reader["llegadaf"] == DBNull.Value))
                    {
                        LMultiple.Text = "ODS no coincidente en 'Fecha devolución'";
                        return;
                    }

                    Utilidades.SelectInDropDown(DEnviadoPor, reader["enviadopor"], CUsuario.GetNombre(reader["enviadopor"].ToString()));
                    Utilidades.SelectInDropDown(DDevueltoPor, reader["devueltopor"], CUsuario.GetNombre(reader["devueltopor"].ToString()));
                    TGuiaEnvio.Text = reader["guia"].ToString();
                    TGuiaDevol.Text = reader["guiaf"].ToString();
                    object antigua = null;
                    if (TEnvio.Text.Length > 0)
                    {
                        try { antigua = Convert.ToDateTime(TEnvio.Text); } catch { }
                        TEnvio.Text = Query.GetFromMySQLDate(Shared.GetMaximunDateTime(reader["envio"], antigua));
                    } else TEnvio.Text = Query.GetFromMySQLDate(reader["envio"]);
                    antigua = null;
                    if (TLlegada.Text.Length > 0)
                    {
                        try { antigua = Convert.ToDateTime(TLlegada.Text); } catch {}
                        TLlegada.Text = Query.GetFromMySQLDate(Shared.GetMaximunDateTime(reader["enviof"],antigua));
                    } else TLlegada.Text = Query.GetFromMySQLDate(reader["enviof"]);
                    antigua = null;
                    if (TRegreso.Text.Length > 0)
                    {
                        try { antigua = Convert.ToDateTime(TRegreso.Text); } catch {}
                        TRegreso.Text = Query.GetFromMySQLDate(Shared.GetMaximunDateTime(reader["llegada"],antigua), true);
                    }else TRegreso.Text = Query.GetFromMySQLDate(reader["llegada"], true);
                    antigua = null;
                    if (TDevolucion.Text.Length > 0)
                    {
                        try { antigua = Convert.ToDateTime(TDevolucion.Text); } catch { }
                        TDevolucion.Text = Query.GetFromMySQLDate(Shared.GetMaximunDateTime(reader["llegadaf"], antigua));
                    } else TDevolucion.Text = Query.GetFromMySQLDate(reader["llegadaf"]);
                }

                query = new Query("telefono");
                query += "modelo";
                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODSM.Text)));
                if (reader != null && reader.Read())
                {
                    LModelo.Text = Shared.Get(reader["modelo"].ToString()).Nombre;
                }

                query = new Query("clienteods");

                query += "documento";

                reader = conector.Query(query.GetSelect("ods=" + Query.GetValor(TODSM.Text)));
                if (reader != null && reader.Read())
                {
                    if (string.IsNullOrEmpty((string)ViewState["documento"]))
                        ViewState["documento"] = reader["documento"].ToString();
                    else if ((string)ViewState["documento"] != reader["documento"].ToString())
                        ViewState["documento"] = "-1";
                }

                EnableFields();
                UpdateValidators();
            } else {
                LMultiple.Text = "ODS '" + TODSM.Text + "' no existente.";
                return;
            }

            if (!string.IsNullOrEmpty(GenerarServientrega.LoginServientrega))
            {
                if (cac != null)
                {
                    Shared.CAC cacinfo = cac.Desserialize<Shared.CAC>();
                    if (cacinfo != null && !string.IsNullOrEmpty(cacinfo.Direccion))
                    {
                        HGE.Visible = !TGuiaEnvio.ReadOnly && TGuiaEnvio.Enabled;
                        HGD.Visible = !TGuiaDevol.ReadOnly && TGuiaDevol.Enabled;
                    } else if (Cliente.GetCliente((string)ViewState["documento"]) != null) {
                        HGD.Visible = !TGuiaDevol.ReadOnly && TGuiaDevol.Enabled;
                    }
                }
            }
        }

        // establecemos los cacs definitivos
        if (DDestino.Enabled && DDestino.SelectedValue == "")
        {
            HDestino.NavigateUrl = "#";
            HDestino.Attributes["onclick"] = string.Format("$('#{0}').val('{1}').change().focus(); return false;", DDestino.ClientID, Shared.CAC_INTERNO);
        }
        else
        {
            HDestino.NavigateUrl = "";
            HDestino.Attributes.Remove("onclick");
        }

        if (DRetorno.Enabled && DRetorno.SelectedValue == "")
        {
            Shared cac = (Shared)ViewState["cac"];
            HCiudad.NavigateUrl = "#";
            HCiudad.Attributes["onclick"] = string.Format("$('#{0}').val('{1}').change().focus(); return false;", DRetorno.ClientID, cac.Id);
        }
        else
        {
            HCiudad.NavigateUrl = "";
            HCiudad.Attributes.Remove("onclick");
        }

        // cancelamos todo lo que no necesitemos
        PEntregaAlUsuario.Visible = 
            PFactura.Visible =
            PObservaciones.Visible = 
            PInconsistencias.Visible =
            BAgregar.Visible=
            PEnvios.Visible= false;

        CMultiple.Enabled = false;
        PMultiple.Visible = true;
        PD.Visible = true;
        odss.Add(ods);
        GMultiple.DataSource = odss;
        GMultiple.DataBind();

        TODSM.Text = "";
        ViewState["multiple"] = odss;
    }

    protected void BAceptarM_Click(object sender, EventArgs e) { 

        LMensaje.Text = "";
        UpdateValidators();
        RODSM.Enabled = false;
        Validate();
        if (!IsValid)
        {
            RODSM.Enabled = true;
            return;
        }

        using (CConector conector = new CConector())
        {
            List<MultipleODS> odss = (List<MultipleODS>)ViewState["multiple"];
            if (odss == null)
                odss = new List<MultipleODS>();
            Shared cac = (Shared)ViewState["cac"];
            List<string> GuiasGeneradas = new List<string>();

            if (HGE.Visible)
                if (!GenerarGuia(conector, TGuiaEnvio, LMensaje, GuiasGeneradas, odss.Count > 0 ? odss[0].ODS : " ", odss.Count + " ODSs", cac.Id, DDestino.SelectedValue, false, DUnidad.SelectedValue))
                    return;

            if (HGD.Visible)
            {
                if (!GenerarGuia(conector, TGuiaDevol, LMensaje, GuiasGeneradas, odss.Count > 0 ? odss[0].ODS : " ", odss.Count + " ODSs"
                    , string.IsNullOrEmpty(cac.szReservado) ? Shared.CAC_INTERNO : DDestino.SelectedValue
                    , string.IsNullOrEmpty(cac.szReservado) ? (string)ViewState["documento"] : DRetorno.SelectedValue, string.IsNullOrEmpty(cac.szReservado)
                    , DUnidad.SelectedValue))
                    return;
            }

            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            Query query = new Query("movimiento");
            List<ArchivoPlano.EstadoArchivosPlanos> estadosMotorola= new List<ArchivoPlano.EstadoArchivosPlanos>();
            List<ArchivoPlano.CustomShippingType> estadosMotorolaWS = new List<ArchivoPlano.CustomShippingType>();
            bool bEsCAC= !string.IsNullOrEmpty(cac.szReservado);
            // string SamsungState = "";

            if(DDestino.Enabled)
                query["ciudad"] = DDestino.SelectedValue;
            if(DRetorno.Enabled)
                query["ciudadf"] = DRetorno.SelectedValue;
            if(DEnviadoPor.Enabled)
                query["enviadopor"] = DEnviadoPor.SelectedValue;
            if(DDevueltoPor.Enabled)
                query["devueltopor"] = DDevueltoPor.SelectedValue;
            if(TGuiaEnvio.Enabled)
                query["guia"] = TGuiaEnvio.Text.Trim().ToUpper();
            if(TGuiaDevol.Enabled)
                query["guiaf"] = TGuiaDevol.Text.Trim().ToUpper();
            if (TEnvio.Enabled)
            {
                if (bEsCAC && TEnvio.Text.Length > 0)
                {
                    estadosMotorola.Add(ArchivoPlano.EstadoArchivosPlanos.ItemsShippedFromL2);
                    estadosMotorolaWS.Add(ArchivoPlano.CustomShippingType.ShipToL3L4);
                }
                query["envio"] = Query.GetMySQLDateFormat(TEnvio.Text);
            }
            if (TLlegada.Enabled)
            {
                if (bEsCAC && TLlegada.Text.Length > 0) { 
                    estadosMotorola.Add(ArchivoPlano.EstadoArchivosPlanos.ItemsReceivedFromL2);
                    estadosMotorolaWS.Add(ArchivoPlano.CustomShippingType.ReceiveFromL2);
                }
                query["enviof"] = Query.GetMySQLDateFormat(TLlegada.Text);
            }
            if (TRegreso.Enabled)
            {
                if(bEsCAC && TRegreso.Text.Length>0) { 
                    estadosMotorola.Add(ArchivoPlano.EstadoArchivosPlanos.ItemsReceivedFromL3);
                    estadosMotorolaWS.Add(ArchivoPlano.CustomShippingType.ReceiveFromL3L4);
                }
                query["llegada"] = Query.GetMySQLDateFormat(TRegreso.Text, true);
            }
            if (TDevolucion.Enabled)
            {
                if (!bEsCAC && TDevolucion.Text.Length > 0)
                {
                    estadosMotorola.Add(ArchivoPlano.EstadoArchivosPlanos.ItemsReturntoCustomerRegional);
                    estadosMotorolaWS.Add(ArchivoPlano.CustomShippingType.ReturnToRegional);
                    // SamsungState = "ST040;HG005";
                }
                query["llegadaf"] = Query.GetMySQLDateFormat(TDevolucion.Text);
            }
            if (query.Count == 0) { // no se modifico nada
                LMultiple.Text = "No se ha modificado ningun valor.";
                return;
            }

            Query empleados = new Query("empleados");
            empleados["digitadorEnvio"] = usuario.GetID();

            conector.StartTransaction();

            for (int i = 0; i < odss.Count; i++)
            {
                if (string.IsNullOrEmpty(odss[i].IdMov))
                {
                    query["id"] = odss[i].ODS;
                    if (conector.QueryMod(query.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                    query.RemoveCampo("id");
                } else {
                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(odss[i].IdMov))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                if (conector.QueryMod(empleados.GetUpdate("id=" + Query.GetValor(odss[i].ODS))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }

                if (!ODS.UpdateDomicilio(conector, odss[i].ODS))
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }

                // agregamos los estados de motorola
                /*if(!string.IsNullOrEmpty(odss[i].MotorolaWorkOrder)) {
                    if (!string.IsNullOrEmpty(MotorolaUtil.MotorolaSFTPServer)) {
                        foreach (ArchivoPlano.EstadoArchivosPlanos estado in estadosMotorola) {

                            if (!ESB.InsertWebService(conector, odss[i].ODS, ((int)estado).ToString(), ESB.NombreWebService.MotorolaShip))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(MotorolaUtil.MotorolaEndPointWS))
                    {
                        foreach (ArchivoPlano.CustomShippingType estado in estadosMotorolaWS)
                        {
                            if (!ESB.InsertWebService(conector, odss[i].ODS, ((int)estado).ToString(), ESB.NombreWebService.MotorolaShipWS))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }
                    }
                }*/
                /*if (!string.IsNullOrEmpty(odss[i].samsungTicket) && !string.IsNullOrEmpty(SamsungState)) {
                    if (!ESB.InsertWebService(conector, odss[i].ODS, SamsungState, ESB.NombreWebService.SamsungUpdate)) {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }*/
            }

            conector.Commit();
            ((ing)Master).SetResultado(string.Format("{0} orden{1} editadas.", odss.Count, odss.Count==1 ? "" : "es")
                , GuiasGeneradas.Count > 0 ? string.Format("~/ODS/Envio?pg=" + string.Join(",", GuiasGeneradas)) : null
                );
        }
    }

    protected void CMultiple_CheckedChanged(object sender, EventArgs e)
    {
        RODS.Visible= 
        BAceptar.Visible = 
        PODS.Visible = !CMultiple.Checked;

        BAceptarM.Visible = 
            IBuscarM.Visible=
            RODSM.Visible = 
        TODSM.Visible = CMultiple.Checked;


        if (CMultiple.Checked)
            TODSM.Focus();
        else TODS.Focus();
    }

    protected void GMultiple_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        List<MultipleODS> odss = (List<MultipleODS>)ViewState["multiple"];
        if (odss == null)
            odss = new List<MultipleODS>();

        odss.RemoveAll(x => x.ODS == GMultiple.DataKeys[e.RowIndex].Values["ODS"].ToString());

        if (odss.Count == 0)
            BCancelar_Click(sender, e);

        GMultiple.DataSource = odss;
        GMultiple.DataBind();
        ViewState["multiple"] = odss;
    }

    protected void LC_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        using (CConector conector = new CConector())
        {
            string ods = (string)ViewState["ods"];

            Query query = new Query("descripcion");

            query += "PropiedadesEx";
            query += "nuevo_modelo";

            MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                string imei= Shared.ExtractIMEI(reader["PropiedadesEx"].ToString());
                if (string.IsNullOrEmpty(imei)) {
                    LMensaje.Text = "No se encontro IMEI para registrar";
                    return;
                }
                string idModelo= reader["nuevo_modelo"].ToString();

                try
                {
                    byte[] bytes = Homologacion.GetCertificate(imei, idModelo);

                    Response.Clear();

                    Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlPathEncode(imei) + ".pdf");
                    Response.ContentType = "application/pdf";
                    Response.ContentEncoding = Encoding.GetEncoding("utf-8");

                    using (MemoryStream ms = new MemoryStream(bytes))
                        ms.WriteTo(Response.OutputStream);
                    Response.End();
                } catch (Exception ex) {
                    LMensaje.Text = HttpUtility.HtmlEncode(ex.Message);
                }
            }
        }
    }
}
