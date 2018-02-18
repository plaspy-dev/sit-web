using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using SDG.Web.UI.WebControls;
using System.IO;
using System.Configuration;
using System.Text;
using System.Diagnostics;
using SDG.Web.UI;
using System.Text.RegularExpressions;
using System.Web.Configuration;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using SDG.EBUS.Motorola;
using Newtonsoft.Json;
using SDG.EBUS.Samsung;
using Alcatel;

public partial class sit_reparacion : CompressedPage//*/ System.Web.UI.Page
{
    public const int MaxRepuestos = 2;
    // public const int MaxLenPropiedades = 84;
    public const int MaxFileSize = 1024 * 1024;
    public const int MaxRepairLines = 50;
    public static Random random = new Random();
    public static Regex regexSpaces = new Regex("(\\s)+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public static Regex regexDuplicated = new Regex("(\\W)(\\W{2,})", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    // public CConectorMS conectorms = new CConectorMS();

    [Serializable]
    public class EstadoI {
        public string Estado { get; set; }
        public string Parametros { get; set; }
        public string Motivo { get; set; }
        public string Observaciones { get; set; }

        public EstadoI() {
            Estado = "";
            Parametros = "";
            Motivo = "";
            Observaciones = "";
        }

        public bool Equals(string estado, string parametro, string motivo, string observaciones) {
            return estado == Estado && Parametros == parametro && motivo == Motivo && observaciones == Observaciones;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        DWT.Start();

        if (!IsPostBack) {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            if (UsuarioEquipo.IsIE8orLower(Request.UserAgent))
            {
                TPropiedades.TextMode = TextBoxMode.SingleLine;
                TPropiedades.CssClass = "";
            }
            TReparacion.ReadOnly = !usuario.CanUpdate();
            RReparacion.Visible = usuario.CanUpdate();
            PR.Visible = usuario.CanAdmin() || usuario.GetPermisosRaiz("::ReparacionObservacionesReclamacion") != 0;

            if (usuario.CanUpdate()) {
                CM.Visible = true;
                CM.Checked = Request.QueryString["m"] != "0";
            }
            C2R.Visible = usuario.CanAdmin();

            STecnico.SelectParameters["usuario"].DefaultValue = usuario.CanUpdate() ? "0" : usuario.GetID();
            CUsuario.FillDropDown(DTecnico, CUsuario.Grupos.Tecnicos, STecnico.SelectParameters["usuario"].DefaultValue);
            if (usuario.CanUpdate())
                SEstado.SelectParameters["fabricante"].DefaultValue = "1";
            Shared.FillDropDown(DEstado, Shared.Tipos.EstadoFinal, SEstado.SelectParameters["fabricante"].DefaultValue, HModelo.Value, SEstado.SelectParameters["cingreso"].DefaultValue);
            Shared.FillDropDown(DMotivo, Shared.Tipos.MotivoEstadoIntemedio);
            SDevolucion.SelectParameters["cacuser"].DefaultValue = usuario.CanUpdate() ? "0" : usuario.GetCaCPrincipal();

            GEI.Columns[0].Visible = usuario.CanDelete();

            TODS.Focus();
            BAceptar.Enabled = usuario.CanInsert();

            UCTecnico.Visible = usuario.CanUpdate();

            // validador de observaciones
            CVU.Visible=
            EU.Visible =
            RU.Visible =
            RMotivo.Visible =
            RTecnicoValido.Visible =
            DTecnico.Visible = !usuario.CanUpdate();

#if DEBUG
            RFoto.Visible=
            EU.Visible=
            CVU.Visible=false;
#endif
            DTVAutorizacion.MaximunValue =
            DTVReparacion.MaximunValue =
            DTVRevision.MaximunValue = DateTime.Now;
            DWT.AddTime();

            if(!usuario.CanUpdate())
                JavaScriptUtil.RegisterScriptBlock(this, "canpaste", string.Format("$(function() {{ $('#{0},#{1}').bind('cut copy paste drop',function(e) {{e.preventDefault();return false;}}); }});", TUsuario.ClientID, TCentro.ClientID));
            else TUsuario.Attributes["iadm"] = "1";

            string separator = string.Format("{0:x4}", Shared.GetCountSeparator());
            ViewState["___c"] = separator;
            JavaScriptUtil.RegisterScriptBlock(Page, "___c", string.Format("___c=0x{0};", separator));

            using (CConector conector = new CConector())
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ods"]))
                {
                    List<Reparacion> reparacion = new List<Reparacion>();
                    if (!string.IsNullOrEmpty(Request.QueryString["modid"]))
                    {
                        UCAlerta.Visible = true;
                        string guardado = UCAlerta.SetModificacion(conector, PageState.TipoDigitacion.Reparacion);
                        ((ing)(Page.Master)).SetODS(Request.QueryString["ods"]);
                        RestoreState(conector, guardado);
                    } else {
                        TablasH tablas = new TablasH();
                        Query query = new Query("ods");

                        query += "numero";
                        query += "observacionFinal";
                        query += "observacionUsuario";
                        query += "datos";
                        query += "motorolaWorkOrder";
                        query += "samsungTicket";
                        query += "sonyOrder";
                        query += "appleTicket";
                        query += "huawei_status";
                        query += "observacionesReclamacion";
                        query += "AlcatelCaseNumber";

                        MySqlDataReader reader = conector.Query(tablas.ParseQuery(query.GetSelect("numero=" + Query.GetValor(Request.QueryString["ods"])), Request.QueryString["ods"]));
                        if (reader != null && reader.Read())
                        {
                            DWT.AddTime();
                            PD.Visible = true;
                            UCForceModelo.Visible = 
                            CUpdatePrices.Visible = 
                            UCCorreccion.Visible = usuario.CanUpdate();
                            BAceptar.Enabled = usuario.CanInsert();
                            ViewState["ods"] =
                                TODS.Text = reader["numero"].ToString();
                            if (reader["motorolaWorkOrder"] != DBNull.Value)
                                ViewState["motorolaWorkOrder"] = reader["motorolaWorkOrder"].ToString();
                            if (reader["samsungTicket"] != DBNull.Value)
                                ViewState["samsungTicket"] = reader["samsungTicket"].ToString();
                            if (reader["sonyOrder"] != DBNull.Value)
                                ViewState["sonyOrder"] = reader["sonyOrder"].ToString();
                            ViewState["huawei_status"] = reader["huawei_status"] != DBNull.Value ? reader["huawei_status"].ToString() : "0";
                            ViewState["claim_status"] = reader["huawei_status"].ToString();
                            if (reader["AlcatelCaseNumber"] != DBNull.Value)
                            {
                                PAlcatel.Visible = reader["AlcatelCaseNumber"].ToString().StartsWith(AlcatelUtils.AdvanceExchangePrefix);
#if DEBUG
                                PAlcatel.Visible=true;
#endif
                                ViewState["AlcatelCaseNumber"] = reader["AlcatelCaseNumber"].ToString();
                            }
                            PH.Visible = usuario.CanUpdate() && (string)ViewState["huawei_status"] != "0";
                            TReclamacion.Text = reader["observacionesReclamacion"].ToString();

                            TTicket.Text= reader["samsungTicket"].ToString();
                            if (TTicket.Text.Length == 0)
                                TTicket.Text= reader["appleTicket"].ToString();
                            if (TTicket.Text.Length > 0)
                                TTicket.ReadOnly = !usuario.CanUpdate();

                            ((ing)Master).SetODS(TODS.Text);

                            UCNuevaCorreccion.ODS = TODS.Text;

                            // Deshabilitamos la matriz en caso de algo.
                            if (SDG.SIT.Cache.Get("ODS_SkipMatrix_" + TODS.Text) != null)
                            {
                                CM.Visible = true;
                                CM.Enabled = usuario.CanUpdate();
                                CM.Checked = false;
                                if (!usuario.CanUpdate())
                                    CM.Text = "Omitiendo matriz de sintomas";
                            }

                            // cantidad de repuestos
                            if (SDG.SIT.Cache.Get("ODS_Skip2R_" + TODS.Text) != null)
                            {
                                C2R.Visible = true;
                                C2R.Enabled = usuario.CanAdmin();
                                C2R.Checked = false;
                                if (!usuario.CanAdmin())
                                    C2R.Text = "Sin límite de repuestos";
                            }

                            try
                            {
                                int datos_ingreso = Convert.ToInt32(reader["datos"]);
                                SEstado.SelectParameters["cingreso"].DefaultValue = datos_ingreso.ToString();
                                PDOA.Visible = (datos_ingreso & 8) == 8 || (datos_ingreso & 16) == 16;
                                if ((datos_ingreso & 8) == 8 || (datos_ingreso & 16) == 16 || (datos_ingreso & 2) == 2)
                                    ViewState["garantiain"] = 1;
                            } catch { }

                            if (usuario.CanUpdate())
                            {
                                TUsuario.Text = reader["observacionUsuario"].ToString();
                                TCentro.Text = reader["observacionFinal"].ToString();
                            } else {
                                LConsolidadasUsuario.Text = reader["observacionUsuario"].ToString();
                                LConsolidadasCentro.Text = reader["observacionFinal"].ToString();
                            }

                            // verificamos la correccion
                            if (!string.IsNullOrEmpty(Request.QueryString["corId"]))
                                UCorreccionTop.Visible = UCorreccionTop.SetCorreccion(conector, Request.QueryString["corId"], TODS.Text);

                            DateTime ingresoActual = DateTime.Now;

                            query = new Query("fechas");

                            query += "ingreso";
                            query += "reparacion";
                            query += "elaboracion";
                            query += "autorizacion";
                            query += "entrega";
                            DWT.AddTime();

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                ViewState["fecha_ingreso"] = (DateTime)reader["ingreso"];
                                ViewState["ingreso"] = Shared.GetMaximunDateTime(reader["ingreso"], usuario.CanUpdate() ? DateTime.MinValue : Shared.QuitarDiasHabiles(3));
                                JavaScriptUtil.RegisterScriptBlock(this, "ingreso", "var estadoFinal = " + (Shared.Get(DEstado.SelectedValue).nReservado == (int)Shared.Tipos.EstadoFinal ? "true" : "false") + "; var ingreso='" + Query.GetFromMySQLDate(ViewState["ingreso"], true) + "';");

                                ingresoActual = (DateTime) reader["ingreso"];
                                TRevision.Text = Query.GetFromMySQLDate(reader["elaboracion"]);
                                TAutorizacion.Text = Query.GetFromMySQLDate(reader["autorizacion"]);
                                TReparacion.Text = Query.GetFromMySQLDate(reader["reparacion"], true);

                                DTVRevision.Enabled = RRevision.Enabled = TRevision.Enabled = usuario.CanUpdate() || TRevision.Text.Length == 0;
                                DTVAutorizacion.Enabled = TAutorizacion.Enabled = usuario.CanUpdate() || TAutorizacion.Text.Length == 0;

                                UpdateValidators();
                            }

                            query = new Query("telefono");
                            query += "modelo";
                            query += "esn";
                            query += "numero";
                            query += "color";
                            query += "modelo_reparacion";
                            query += "compra";
                            query += "prestamo_imei";
                            query += "prestamo_modelo";
                            query += "solicitud";

                            DWT.AddTime();
                            string imei=null;
                            Shared modelo = null;

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                ViewState["telefono_numero"] = reader["numero"].ToString();
                                ViewState["imei"] = imei= reader["esn"].ToString().ToLower();
                                ViewState["colori"] = reader["color"].ToString();
                                HModelo.Value = reader["modelo"].ToString();

                                modelo = Shared.Get(HModelo.Value);

                                LTicket.Visible=
                                TTicket.Visible = 
                                modelo.parametro1.ToString() == SamsungUtils.IdMarcaSamsung || modelo.parametro1.ToString()==Shared.IdMarcaApple;
                                switch (modelo.parametro1.ToString()) {
                                    case SamsungUtils.IdMarcaSamsung:
                                        LTicket.Text = "Ticket Samsung";
                                        break;
                                    case Shared.IdMarcaApple:
                                        LTicket.Text = "SRO";
                                        break;
                                }

                                LModelo.Text = modelo.Nombre;

                                UCForceModelo.IdModelo = reader["modelo_reparacion"].ToString();
                                if (!string.IsNullOrEmpty(UCForceModelo.IdModelo))
                                {
                                    HModelo.Value = UCForceModelo.IdModelo;
                                    modelo = Shared.Get(HModelo.Value);
                                }
                                
                                Shared marca = Shared.Get(modelo.parametro1.ToString());
                                HMarca.Value = modelo.parametro1.ToString();

                                bool requiereFalla = Shared.Get(Shared.Tipos.CodigoFalla).Where(x => x.parametro1 == modelo.parametro1).ToList().Count > 0;
                                GR.GetGridColumn("Falla").Visible = requiereFalla;
                                if (requiereFalla)
                                    CReparacion.Text = "Por favor ingrese por lo menos un sintoma y una falla.";

                                List<Shared> obligatorios = Shared.Get(Shared.Tipos.RepuestosObligatorios).Where(x => x.Nombre == HModelo.Value).ToList();
                                string szObligatorios = "var ob= new Array();";
                                foreach (Shared obligatorio in obligatorios)
                                {
                                    szObligatorios += string.Format("ob.push(new Obligatorio({0},{1}));", obligatorio.Descripcion, obligatorio.Extra);
                                }
                                JavaScriptUtil.RegisterScriptBlock(this, "obligatorio", szObligatorios);

                                obligatorios = Shared.Get(Shared.Tipos.RepuestosObligatoriosCR).Where(x => x.Nombre == HModelo.Value).ToList();
                                szObligatorios = "var obcr= new Array();";
                                foreach (Shared obligatorio in obligatorios)
                                {
                                    szObligatorios += string.Format("obcr.push(new Obligatorio({0},{1}));", obligatorio.Descripcion, obligatorio.Extra);
                                }
                                JavaScriptUtil.RegisterScriptBlock(this, "obligatoriocr", szObligatorios);

                                string cleanIMEI = Shared.ExtractIMEI(imei);
                                Shared mensaje = Shared.Get(Shared.Tipos.IMEIMensaje).Find(x => x.Nombre == cleanIMEI);
                                if (mensaje != null) 
                                    UW.AddAlert("<i class='fa fa-warning'></i> " + HttpUtility.HtmlEncode(mensaje.Descripcion));

                                if (!string.IsNullOrEmpty(reader["prestamo_imei"].ToString())) {
                                    Shared modeloprestamo = Shared.Get(reader["prestamo_modelo"].ToString());
                                    UW.AddAlert(string.Format("<i class='fa fa-2x fa-mobile-phone'></i> Teléfono <b>{0}</b> de prestamo con <b>{1}</b>", modeloprestamo.Nombre, reader["prestamo_imei"]));
                                }

                                if(reader["solicitud"]!=DBNull.Value)
                                    UW.AddAlert(string.Format("<i class='fa fa-legal'></i> Por favor validar aplicabilidad de ley 1480 usuario solicita <b>{0}</b>.", Shared.Get(reader["solicitud"].ToString()).Nombre));

                                if ((marca.parametro1 & 2) == 2)
                                {
                                    ViewState["rcodigor"]= 1;
                                    GR.GetGridColumn("Código Repuesto").Visible = true;
                                } else {
                                    GR.GetGridColumn("Código Repuesto").Visible = false;
                                }
                                if (usuario.CanUpdate() && modelo.parametro1 != null && modelo.parametro1.ToString() == SonyUtils.SonyId && !string.IsNullOrEmpty((string)ViewState["claim_status"])) {
                                    PH.Visible = true;
                                    DAccion.SelectedValue = "2"; // ninguna
                                }
                            }

                            Shared.FillDropDown(DEstado, Shared.Tipos.EstadoFinal, SEstado.SelectParameters["fabricante"].DefaultValue, HModelo.Value, SEstado.SelectParameters["cingreso"].DefaultValue);

                            query = new Query("empleados");

                            query += "tecnico";
                            query += "sucursal";
                            query += "digitadorf";
                            query += "verificadopor";
                            DWT.AddTime();

                            string cacId = null;
                            string cacIdOriginal = null;

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                if (!Conector.SelectInComboText(DTecnico, CUsuario.GetNombre(reader["tecnico"].ToString())))
                                    Utilidades.SelectInDropDown(DTecnico, reader["tecnico"], CUsuario.GetNombre(reader["tecnico"].ToString()));
                                UCTecnico.IdTecnico = reader["tecnico"].ToString();

                                if (DTecnico.Items.FindByValue(usuario.Id) != null && reader["tecnico"].ToString() != usuario.Id && reader["tecnico"].ToString() != CUsuario.UsuarioFabricante)
                                { // el tecnico esta en la lista, no puede tener el por defecto.
                                    RTecnicoValido.InitialValue = reader["tecnico"].ToString(); // este es el tecnico inicial
                                }
                                cacIdOriginal= cacId = reader["sucursal"].ToString();

                                ViewState["digitador"] = reader["digitadorf"].ToString();
                            }

                            DWT.AddTime();

                            LEstadoEnvio.Text = EstadoODS.GetCurrentCaC(conector, TODS.Text, ref cacId);
                            ViewState["CurrentCAC"] = cacId;
                            if (BAceptar.Enabled && !usuario.CanUpdate())
                            {
                                BAceptar.Enabled = usuario.GetCaCPrincipal() == cacId || usuario["cac"].Split(',').Contains(cacId);
                            }
                            UCNuevaCorreccion.Visible = usuario.CanInsert() && !usuario.CanUpdate()
                                    && (usuario.GetCaCPrincipal() == cacId || usuario["cac"].Split(',').Contains(cacId)
                                    || usuario.GetCaCPrincipal() == cacIdOriginal || usuario["cac"].Split(',').Contains(cacIdOriginal)
                                    );

                            DWT.AddTime();

                            RepairPhoto.ReloadRepairPhotos(TODS.Text, RFotos, PP, LF);

                            query = new Query("descripcion");

                            query += "PropiedadesEx";
                            query += "estado";
                            query += "pendiente";
                            query += "nuevo_modelo";
                            query += "parametroefinal";
                            query += "digitadorEstado";
                            query += "fechaEstado";
                            query += "doa";
                            query += "doa_obs";
                            query += "precios";
                            query["unoe"]= "IF(unoe IS NULL, NULL, 1)";
                            query += "verificaciono";
                            query += "verificacionm";
                            query += "observacionesUsuario";
                            query += "alcatel_failure";

                            DWT.AddTime();

                            EstadoI estadoi = new EstadoI();

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                if (reader["doa"] != DBNull.Value)
                                {
                                    try { RDOA.SelectedValue = reader["doa"].ToString(); } catch { }
                                    TDOA.Text = reader["doa_obs"].ToString();
                                    if (RDOA.SelectedIndex != -1)
                                    {
                                        TDOA.ReadOnly = !usuario.CanUpdate();
                                        RDOA.Enabled = usuario.CanUpdate();
                                    }
                                }
                                if(reader["observacionesUsuario"]!=DBNull.Value)
                                    UW.AddAlert("<i class='fa fa-comment-o'></i> " + HttpUtility.HtmlEncode(reader["observacionesUsuario"].ToString()));

                                UCVerificacion.VerificacionesObligatorias = reader["verificacionm"].ToString();
                                UCVerificacion.VerificacionesOpcionales = reader["verificaciono"].ToString();
                                DCF.DataBind();
                                Utilidades.SelectInDropDown(DCF, reader["alcatel_failure"]);

                                ViewState["precioPendiente"] = Reparacion.SetPrecios(reader["pendiente"].ToString(), reader["precios"].ToString());

                                // esta parte se guarda por compatiblidad con versiones anteriores
                                LEstadoI.Text = Shared.Get(reader["estado"].ToString()).Nombre;
                                LPropiedades.Text = GetRepuestosPendientes();
                                LDigitadoPor.Text = string.Format("Digitador por {0} el {1}"
                                                            , CUsuario.GetNombre(reader["digitadorEstado"].ToString())
                                                            , Query.GetFromMySQLDate(reader["fechaEstado"], true));

                                bool estadofinal = false;
                                string[] estado = reader["PropiedadesEx"].ToString().Split('?');
                                if (estado.Length > 0 && estado[0].Length > 0) // estado final
                                {
                                    estadofinal = true;
                                    Utilidades.SelectInDropDown(DEstado, estado[0], Shared.Get(estado[0]).Nombre);
                                    DEstado_SelectedIndexChanged(sender, e);
                                    if (estado.Length > 1)
                                        TPropiedades.Text = estado[1];
                                    ViewState["lastIMEIUsed"]= Shared.ExtractIMEI(TPropiedades.Text);
                                    if (DEstado.SelectedValue == UNOEUtils.EstadoFinalCambioDeServicio)
                                    {
                                        ViewState["ImeiCambioServicio"] = Shared.ExtractIMEI(TPropiedades.Text);
                                        ViewState["unoe"] = reader["unoe"].ToString();
                                    }
                                } else { // es un estado intermedio
                                    Utilidades.SelectInDropDown(DEstado, reader["estado"], Shared.Get(reader["estado"].ToString()).Nombre);
                                    DEstado_SelectedIndexChanged(sender, e);
                                    TPropiedades.Text = reader["pendiente"].ToString();
                                    ViewState["estadoi"] = estadoi;
                                    estadoi.Estado = reader["estado"].ToString();
                                    estadoi.Parametros = reader["pendiente"].ToString();
                                    ViewState["pendiente"] = reader["pendiente"].ToString();
                                }

                                if (!estadofinal && usuario.CanInsert() && !usuario.CanUpdate())
                                {
                                    UCV.Comments = reader["observacionesUsuario"].ToString();
                                }

                                Utilidades.SelectInDropDown(DParametro, reader["parametroefinal"], Shared.Get(reader["parametroefinal"].ToString()).Nombre);
                                UCModelo.IdModelo = reader["nuevo_modelo"].ToString();

                                bool visibleAntiguo = LEstadoI.Text.Length > 0 && DEstado.SelectedValue != reader["estado"].ToString() && reader["digitadorEstado"].ToString().Length > 0;
                                PEstadoIAntiguo.Visible = visibleAntiguo;
                                PEstadoIHistorial.Visible = GEI.Rows.Count > 0;
                                PEstadoI.Visible = visibleAntiguo || GEI.Rows.Count > 0;

                                ViewState["estado"] = DEstado.SelectedValue;
                            }

                            if (ViewState["estadoi"] != null) // es un estado intermedio
                            {
                                query = new Query("estado_ods");

                                query += "motivo";
                                query += "observaciones";

                                reader = conector.Query(query.GetSelect("ods={0} ORDER BY id DESC LIMIT 1", null, Query.GetValor(TODS.Text)));
                                if (reader != null && reader.Read()) {
                                    estadoi.Motivo = reader["motivo"].ToString();
                                    estadoi.Observaciones = reader["observaciones"].ToString();
                                    Utilidades.SelectInDropDown(DMotivo, reader["motivo"], Shared.Get(reader["motivo"].ToString()).Nombre);
                                    TObsEstadoI.Text = reader["observaciones"].ToString();
                                }
                            }

                            DWT.AddTime();

                            /*query = new Query("movimiento");

                            query += "enviof";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                            }*/

                            query = new Query("amdocs_case");

                            query += "id";

                            reader = conector.Query(query.GetSelect("ods=" + Query.GetValor(TODS.Text)));
                            if (reader != null && reader.Read()) {
                                // Amdocs disabled
                                // ViewState["idAmdocs"] = reader["id"].ToString();
                            }
                            DWT.AddTime();

                            query = new Query("partes");

                            query += "id";
                            query["autorizado"] = "CAST(autorizado AS UNSIGNED)";
                            query += "csintoma";
                            query += "creparacion";
                            query += "numeroparte";
                            query += "ubicacion";
                            query += "cfalla";
                            query += "precio";
                            query += "codigo";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("ods=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null)
                            {
                                while (reader.Read())
                                {
                                    decimal Valor = 0m;
                                    if (!string.IsNullOrEmpty(reader["numeroparte"].ToString()))
                                    {
                                        try { Valor = Convert.ToDecimal(reader["precio"]); } catch { }
                                        if (Valor == 0)
                                            Valor = Reparacion.GetValor((List<Reparacion>)ViewState["precioPendiente"], reparacion, reader["numeroparte"].ToString());
                                    }

                                    reparacion.Add(new Reparacion(
                                        reparacion.Count
                                        , reader["id"].ToString()
                                        , reader["autorizado"].ToString() == "1"
                                        , reader["csintoma"].ToString()
                                        , reader["creparacion"].ToString()
                                        , reader["numeroparte"].ToString()
                                        , reader["cfalla"].ToString()
                                        , Valor
                                        , reader["codigo"].ToString()
                                    ));
                                }
                            }
                            query = new Query("solicitud_items");

                            query += "repuesto";
                            query += "entrega";
                            query += "legalizado";
                            query += "devuelto";
                            query += "solicitud_devolucion";

                            string entregados = "";

                            reader = conector.Query(query.GetSelect("ods={0} AND entrega IS NOT NULL", null, Query.GetValor(TODS.Text)));
                            if (reader != null) {
                                while (reader.Read()) {
                                    Repuesto repuesto = Repuesto.Get(reader["repuesto"].ToString());
                                    if (LEntregados.Text.Length > 0)
                                    {
                                        entregados += ",";
                                        LEntregados.Text += ",";
                                    }
                                    entregados += repuesto.Id;
                                    string clase = "";
                                    string texto = "";
                                    if (reader["solicitud_devolucion"] != DBNull.Value) {
                                        clase = "sd";
                                        texto = string.Format(" - en proceso de devolución {0}", reader["solicitud_devolucion"]);
                                    }
                                    if (reader["devuelto"] != DBNull.Value)
                                    {
                                        clase = "dd";
                                        texto = string.Format(" - Devuelto {0}", reader["devuelto"]);
                                    } else if (reader["legalizado"] != DBNull.Value) {
                                        clase = "le";
                                        texto = string.Format(" - Legalizado {0}", reader["legalizado"]);
                                    }
                                    LEntregados.Text += string.Format("<span title='{1} - {2}{3}' class='re {4}'>{0}</span>"
                                        , HttpUtility.HtmlEncode(repuesto.Nombre)
                                        , HttpUtility.HtmlEncode(repuesto.Descripcion)
                                        , reader["entrega"]
                                        , texto
                                        , clase);
                                }
                            }
                            ViewState["entregados"] = entregados;
                            GDevolucion.DataBind();
                            BDevolver.Visible = 
                            PDevolver.Visible = GDevolucion.Rows.Count>0 && (TReparacion.Text.Length==0 || usuario.CanUpdate());
                            PEntregados.Visible = LEntregados.Text.Length>0;

                            query = new Query("consultor");

                            query += "solicitud";

                            reader= conector.Query(query.GetSelect("ods={0} AND solicitud IS NOT NULL", null, Query.GetValor(TODS.Text)));

                            if (reader != null && reader.Read()) {
                                UW.AddAlert(string.Format("<i class='fa fa-legal'></i> Por favor validar aplicabilidad de ley 1480 usuario solicita <b>{0}</b>.", Shared.Get(reader["solicitud"].ToString()).Nombre));
                            }
                            // Ahora buscamos los reingresos
                            string reingresotext = GetReingresoText(conector, imei, ingresoActual);
                            if (!string.IsNullOrEmpty(reingresotext))
                            {
                                UW.AddAlert("<i class='fa fa-mail-reply'></i> " + reingresotext);
                                reingresotext = GetReingresosText(conector, imei, ingresoActual);
                                if (!string.IsNullOrEmpty(reingresotext))
                                {
                                    UW.AddAlert("<i class='fa fa-mail-reply-all'></i> " + reingresotext);
                                }
                            }

                            

                            // Antiguos IMEIs
                            RIMEI.DataBind();
                            PIMEI.Visible = RIMEI.Items.Count>0;

                            DWT.AddTime();
                            UpdateReparacion(reparacion);
                            DWT.AddTime();

                            // sacamos los valores de los repuestos
                            // DropDownList repuestos = (DropDownList)GR.Rows[0].FindControl("DI");

                            string valores = "var repuestos=new Array();";
                            for (int i = 0; i < GRepuestos.Rows.Count; i++)
                            {
                                if (!string.IsNullOrEmpty(GRepuestos.DataKeys[i].Values["id"].ToString()))
                                    valores += string.Format("repuestos[{0}]={1:F0};", GRepuestos.DataKeys[i].Values["id"], Reparacion.GetValor((List<Reparacion>)ViewState["precioPendiente"], reparacion, GRepuestos.DataKeys[i].Values["id"].ToString()));
                            }
                            JavaScriptUtil.RegisterScriptBlock(this, "repuestos", valores);
                            DWT.AddTime();

                            // quitamos los validadores para los usuarios que pueden editar.
                            if (RRevision.Enabled)
                                RRevision.Enabled = !usuario.CanUpdate();

                            RFoto.Visible = !usuario.CanUpdate();
#if DEBUG
                            RFoto.Visible=false;
#endif
                            if (S3Bucket.DisableS3)
                                PSubirImagenes.Visible = false;
                            else PSubirImagenes.Visible = TReparacion.Text.Length == 0 || usuario.CanUpdate();
                            RTecnico.Enabled = !usuario.CanUpdate();
                            REstado.Enabled = !usuario.CanUpdate();

                            if (BAceptar.Enabled)
                                BAceptar.Enabled = usuario.CanUpdate() || (usuario.CanInsert() && TReparacion.Text.Length == 0);
                            if (!BAceptar.Enabled)
                            {
                                Shared.DisableAllControls(Page.Master.FindControl("c").Controls, TODS, RFotos, UCNuevaCorreccion, TReclamacion, BReclamacion);
                            }

                            ViewState["original"] = Serializar.Compress(UTF8Encoding.UTF8.GetBytes(PageState.SaveState(Controls, "", LConsolidadasUsuario.ID, LConsolidadasCentro.ID)));
                        }
                    }
                }
            }
        }
        JavaScriptUtil.RegisterStartUpBlock(this);
        DWT.Stop();
    }

    protected string GetReingresosText(Conector conector, string imei, DateTime ingresoActual)
    {
        string resultado = "";
        Query query = new Query("telefono");
        int reingresos = 0;

        query += "telefono.id";
        query += "fechas.ingreso";

        MySqlDataReader reader= conector.Query(query.GetSelect("telefono.id<{0} AND telefono.esn={1} ORDER BY telefono.id DESC"
            , "LEFT JOIN fechas ON (fechas.id=telefono.id)"
            , Query.GetValor(TODS.Text), Query.GetValor(imei)));
        if (reader != null) {
            reader.Read(); // Omitimos la primera ODS
            while (reader.Read()) {
                reingresos++;
                resultado+= string.Format("<b><a href='{0}{1}' target='_blank'>{1}</a></b> {2}<br/>"
                    , ResolveClientUrl("~/ODS/Reparacion/?ods=")
                    , reader["id"]
                    , reader["ingreso"]
                    );
            }
        }
        if (reingresos == 0)
            return null;
        return "<a href='#dcrei' id='arei'>"
            + string.Format("<b>{0} Reingreso{1}</b>", reingresos, reingresos == 1 ? "" : "s")
            + "<span class='pull-right'><i class='fa fa-chevron-down'></i></span></a>"
            + "<div class='hidet' id='dcrei'>"
            + resultado
            + "</div>"
            ;
    }

    protected string GetReingresoText(Conector conector, string imei, DateTime ingresoActual) {

        Query query = new Query("telefono");

        string ods;

        query += "id";

        string ingresoods = conector.QueryString(query.GetSelect("id<{0} AND esn={1} ORDER BY id DESC LIMIT 1", null, Query.GetValor(TODS.Text), Query.GetValor(imei)));

        query = new Query("descripcion");

        query += "id";

        string cambioods= conector.QueryString(query.GetSelect("id<{0} AND newimei={1} ORDER BY id DESC LIMIT 1", null, Query.GetValor(TODS.Text), Query.GetValor(Shared.ExtractIMEI(imei))));

        if (string.IsNullOrEmpty(ingresoods) && string.IsNullOrEmpty(cambioods)) {
            return null;
        } else if (string.IsNullOrEmpty(ingresoods)) {
            ods = cambioods;
        } else if (string.IsNullOrEmpty(cambioods)) {
            ods = ingresoods;
        } else if(Convert.ToInt32(cambioods)> Convert.ToInt32(ingresoods)) {
            ods = cambioods;
        } else {
            ods = ingresoods;
        }

        string fecha = "";
        int dias = 0;
        string entregado = "";
        int diasentregado = 0;

        query = new Query("fechas");

        query += "reparacion";
        query += "salidaFinal";

        MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(ods)));
        if (reader != null && reader.Read()) {

            DateTime reparacion = (DateTime)reader["reparacion"];
            dias = (int)(ingresoActual - reparacion).TotalDays;
            fecha = reparacion.ToString();
            try
            {
                DateTime entrega = (DateTime)reader["salidafinal"];
                diasentregado = (int)(ingresoActual - entrega).TotalDays;
                entregado = "Entregado el " + entrega.ToString();
            } catch { }
        }

        if (string.IsNullOrEmpty(entregado)) { // es una regional
            query = new Query("movimiento");

            query += "llegadaf";
            reader = conector.Query(query.GetSelect("id=" + Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                try
                {
                    DateTime entrega = (DateTime)reader["llegadaf"];
                    diasentregado = (int)(ingresoActual - entrega).TotalDays;
                    entregado = "Devuelto el " + entrega.ToShortDateString();
                }
                catch { }
            }
        }

        query = new Query("descripcion");

        query += "PropiedadesEx";

        string estadoFinal = conector.QueryString(query.GetSelect("id=" + Query.GetValor(ods)));

        List<string> sintomas = new List<string>();
        List<string> reparaciones = new List<string>();
        List<string> partes = new List<string>();

        query = new Query("partes");

        query["sintoma"] = "sintoma.descripcion";
        query["reparacion"] = "reparacion.descripcion";
        query["partes"] = "CONCAT(items.nombre, '-', SUBSTRING_INDEX(items.descripcion, ';', 1))";

        reader = conector.Query(query.GetSelect("partes.ods=" + Query.GetValor(ods), "LEFT JOIN shared AS sintoma ON (sintoma.id=partes.csintoma)"
                + " LEFT JOIN shared AS reparacion ON (reparacion.id=partes.creparacion)"
                + " LEFT JOIN items ON (items.id=partes.numeroparte)"
                ));

        if (reader != null) {
            while (reader.Read()) {
                if (!sintomas.Contains(reader["sintoma"].ToString()))
                    sintomas.Add(reader["sintoma"].ToString());
                string reparacion = reader["reparacion"].ToString().Split('?')[0];
                if (!reparaciones.Contains(reparacion))
                    reparaciones.Add(reparacion);
                reparacion = reader["partes"].ToString();
                if (!string.IsNullOrEmpty(reparacion) && !partes.Contains(reparacion))
                    partes.Add(reparacion);
            }
        }

        string szSintomas = JoinStrings(sintomas);
        string szReparacion = JoinStrings(reparaciones);
        string szPartes= JoinStrings(partes);

        if (!string.IsNullOrEmpty(szSintomas))
            szSintomas = "<b>Síntomas</b>: " + szSintomas;
        if (!string.IsNullOrEmpty(szReparacion))
            szReparacion = "<b>Reparación</b>: " + szReparacion;
        if (!string.IsNullOrEmpty(szPartes))
            szPartes = "<b>Repuestos</b>: " + szPartes;

        return string.Format("<b>{3}</b>, diagnosticado el {2} en la ODS <b><a href='{1}{0}' target='_blank'>{0}</a></b> hace <b>{7}</b> días.<br/>{8} hace <b>{9}</b> días.<br/>{4}<br/>{5}<br/>{6}"
                                    , ods
                                    , ResolveUrl("~/ODS/Reparacion?ods=")
                                    , fecha
                                    , Shared.Get(estadoFinal.Split('?')[0]).Nombre
                                    , szSintomas
                                    , szReparacion
                                    , szPartes
                                    , dias
                                    , entregado
                                    , diasentregado
                                    );
    }

    public string JoinStrings(List<string> values) {
        string result = "";
        for (int i = 0; i < values.Count; i++)
        {
            if (i > 0)
            {
                if (i == values.Count - 1)
                    result += " y ";
                else result += ", ";
            }
            result += values[i];
        }
        return result;
    }
    protected void DS_SelectedIndexChanged(object sender, EventArgs e) {

        if (string.IsNullOrEmpty(Request.QueryString["modid"]))
            GR_DataBind(GetReparacion().Where(x => x.Eliminado == false).ToList());
    }

    public void GR_DataBind(List<Reparacion> lista) {

        DWT.AddTime();
        List<Reparacion> dataSource = new List<Reparacion>();
        bool inicial = !string.IsNullOrEmpty(Request.QueryString["modid"]);
        for (int i = 0; i < lista.Count; i++)
        {
            if (string.IsNullOrEmpty(lista[i].IdSintoma))
            {
                if (inicial)
                    continue;
                inicial = true;
            }
            dataSource.Add(lista[i]);
        }
        GR.DataSource = dataSource;
        GR.DataBind();
        if (dataSource.Count == 0)
            return;

        Shared estado = Shared.Get(DEstado.SelectedValue);
        bool requireFalla = GR.GetGridColumn("Falla").Visible;

        foreach (GridViewRow Row in GR.Rows)
        {
            Reparacion reparacion = (Reparacion)Row.DataItem;
            if (reparacion == null) // correccion para el mono
            {
                // List<Reparacion> lista = GetReparacion();
                reparacion = lista.Find(x => x.Id.ToString() == GR.DataKeys[Row.RowIndex].Values["Id"].ToString());
            }

            DropDownList dropSintoma = (DropDownList)Row.FindControl("DS");
            Shared.FillDropDown(dropSintoma, Shared.Tipos.Sintomas, HMarca.Value);
            string id = reparacion.IdSintoma;
            if (id == null)
                id = "";
            Utilidades.SelectInDropDown(dropSintoma, id, Shared.Get(id).Nombre + " - " + Shared.Get(id).Descripcion);

            DropDownList drop = (DropDownList)Row.FindControl("DF");
            Shared.FillDropDown(drop, Shared.Tipos.CodigoFalla, CM.Checked ? dropSintoma.SelectedValue : HMarca.Value);
            id = reparacion.IdFalla;
            if (id == null)
                id = "";
            Utilidades.SelectInDropDown(drop, id, Shared.Get(id).Nombre + " - " + Shared.Get(id).Descripcion);

            drop = (DropDownList)Row.FindControl("DR");
            Shared.FillDropDown(drop, Shared.Tipos.CodigosReparacion, CM.Checked ? dropSintoma.SelectedValue : HMarca.Value);
            id = reparacion.IdReparacion;
            if (id == null)
                id = "";
            Utilidades.SelectInDropDown(drop, id, Shared.Get(id).Nombre + " - " + Shared.Get(id).Descripcion);

            DropDownList dropRepuesto = (DropDownList)Row.FindControl("DI");
            SqlDataSource srepuesto= (SqlDataSource)Row.FindControl("SRepuesto");
            srepuesto.SelectParameters["reparacionc"].DefaultValue = string.IsNullOrEmpty(Shared.Get(id).szParametro1) ? "-1" : Shared.Get(id).szParametro1;
            Repuesto.FillDropDown(dropRepuesto, HMarca.Value, HModelo.Value, drop.SelectedValue);
            id = reparacion.IdRepuesto;
            if (id == null)
                id = "";
            Utilidades.SelectInDropDown(dropRepuesto, id, Repuesto.Get(id).Nombre + " - " + Repuesto.Get(id).Descripcion);

            RequiredFieldValidator RReparacion = (RequiredFieldValidator)Row.FindControl("RR");
            RReparacion.Enabled = dropRepuesto.SelectedValue != "" || (dropSintoma.SelectedValue != "" && estado.nReservado == (int)Shared.Tipos.EstadoFinal);
            ((RequiredFieldValidator)Row.FindControl("RF")).Visible = requireFalla;

            TextBox tcodigo = (TextBox)Row.FindControl("TC");
            tcodigo.Text = reparacion.CodigoFabricante;
            RequiredFieldValidator requericodigo = (RequiredFieldValidator)Row.FindControl("RC");
            requericodigo.Enabled = dropRepuesto.SelectedValue != "";
            requericodigo.Visible = ViewState["rcodigor"]!=null;
        }

        LTotal.Text = string.Format("{0:C0}", lista.Where(x => !x.Eliminado && x.Autoriza).Sum(x => x.Valor));
        DWT.AddTime();
    }

    protected void DR_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList drop= (DropDownList)sender;
        string id = drop.SelectedValue;
        GridViewRow Row = (GridViewRow)drop.Parent.Parent;

        DropDownList dropRepuesto = (DropDownList)Row.FindControl("DI");
        SqlDataSource srepuesto = (SqlDataSource)Row.FindControl("SRepuesto");
        srepuesto.SelectParameters["reparacionc"].DefaultValue = string.IsNullOrEmpty(Shared.Get(id).szParametro1) ? "0" : Shared.Get(id).szParametro1;
        Repuesto.FillDropDown(dropRepuesto, HMarca.Value, HModelo.Value, drop.SelectedValue);
    }

    protected List<Reparacion> GetReparacion()
    {
        List<Reparacion> reparacion = (List<Reparacion>)ViewState["partes"];
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        for (int i = 0; i < GR.Rows.Count; i++)
        {
            DropDownList dsintoma = (DropDownList)GR.Rows[i].FindControl("DS");
            DropDownList dreparacion = (DropDownList)GR.Rows[i].FindControl("DR");
            DropDownList drepuesto = (DropDownList)GR.Rows[i].FindControl("DI");
            DropDownList dfalla = (DropDownList)GR.Rows[i].FindControl("DF");
            TextBox textbox = (TextBox)GR.Rows[i].FindControl("TC");
            CheckBox caut = (CheckBox)GR.Rows[i].FindControl("CA");

            Reparacion info = reparacion.Where(x => x.Id.ToString() == GR.DataKeys[i].Values["Id"].ToString()).ToList().First();
            info.Autoriza = caut.Checked;
            if (string.IsNullOrEmpty(info.IdTabla) || usuario.CanUpdate())
            {
                if (!string.IsNullOrEmpty(Request.QueryString["modid"]))
                {
                    info.IdSintoma = dsintoma.SelectedValue;
                    info.IdReparacion = dreparacion.SelectedValue;
                    info.IdRepuesto = drepuesto.SelectedValue;
                    info.IdFalla = dfalla.SelectedValue;
                    info.CodigoFabricante = drepuesto.SelectedValue!="" ? textbox.Text : "";
                    info.UpdateValue((List<Reparacion>)ViewState["precioPendiente"], reparacion);
                } else {
                    info.IdSintoma = Request.Form[dsintoma.UniqueID];
                    info.IdReparacion = Request.Form[dreparacion.UniqueID];
                    info.IdRepuesto = Request.Form[drepuesto.UniqueID];
                    info.IdFalla = Request.Form[dfalla.UniqueID];
                    info.CodigoFabricante = Request.Form[textbox.UniqueID];
                    info.UpdateValue((List<Reparacion>)ViewState["precioPendiente"], reparacion);
                }
            } else {
                if (!info.ReparacionSaved)
                    info.IdReparacion = Request.Form[dreparacion.UniqueID];
                // info.IdReparacion = dreparacion.SelectedValue;
                if (!info.RepuestoSaved)
                {
                    info.IdRepuesto = Request.Form[drepuesto.UniqueID];
                    info.CodigoFabricante= Request.Form[textbox.UniqueID];
                    info.UpdateValue((List<Reparacion>)ViewState["precioPendiente"], reparacion);
                }
                // info.IdRepuesto = drepuesto.SelectedValue;
                if (!info.FallaSaved)
                    info.IdFalla = Request.Form[dfalla.UniqueID];
            }
        }
        return reparacion;
    }

    protected bool RestoreState(Conector conector, string guardado)
    {
        PD.Visible = true;
        BAceptar.Enabled = false;
        List<Reparacion> reparacion = new List<Reparacion>();
        for (int i = 0; i < MaxRepairLines; i++)
            reparacion.Add(new Reparacion(i) { IdSintoma = "0" });
        UpdateReparacion(reparacion);
        PageState.RestoreState(Page.Controls, "", guardado);

        reparacion = GetReparacion();
        for (int i = 0; i < reparacion.Count; i++)
        {
            if (string.IsNullOrEmpty(reparacion[i].IdSintoma) || reparacion[i].IdSintoma == "0")
            {
                reparacion.RemoveAt(i);
                i--;
            }
        }
        UpdateReparacion(reparacion);

        Shared.DisableAllControls(Page.Master.FindControl("c").Controls, TODS, RFotos, UCNuevaCorreccion, TReclamacion, BReclamacion); // volvemos a desactivar los campos porque enablefields activa algunos

        string valores = "var repuestos=new Array();";
        if (GR.Rows.Count > 0)
        {
            DropDownList repuestos = (DropDownList)GR.Rows[0].FindControl("DI");
            for (int i = 0; i < repuestos.Items.Count; i++)
            {
                if (repuestos.Items[i].Value.Length > 0)
                    valores += string.Format("repuestos[{0}]={1:F0};", repuestos.Items[i].Value, Reparacion.GetValor((List<Reparacion>)ViewState["precioPendiente"], reparacion, repuestos.Items[i].Value));
            }
        }
        JavaScriptUtil.RegisterScriptBlock(this, "repuestos", valores);

        string szObligatorios = "var ob= new Array();";
        JavaScriptUtil.RegisterScriptBlock(this, "obligatorio", szObligatorios);

        Shared modelo = Shared.Get(HModelo.Value);
        bool requiereFalla = Shared.Get(Shared.Tipos.CodigoFalla).Where(x => x.parametro1 == modelo.parametro1).ToList().Count > 0;
        GR.GetGridColumn("Falla").Visible = requiereFalla;
        if (requiereFalla)
            CReparacion.Text = "Por favor ingrese por lo menos un sintoma y una falla.";

        // correccion para algunos estados que muestran los parametros sin necesidad.
        Shared estado = Shared.Get(DEstado.SelectedValue);
        RParametro.Visible= 
        DParametro.Visible = DParametro.Items.Count>1;
            UCModelo.Visible =
            estado.nReservado == (int)Shared.Tipos.EstadoFinal && (estado.parametro1&1) == 1;

        return true;
    }

    protected void UpdateReparacion(List<Reparacion> reparacion) {

        for (int i = reparacion.Count; i < MaxRepairLines; i++)
            reparacion.Add(new Reparacion(reparacion.Count)); // agregamos uno en blanco
        GR_DataBind(reparacion.Where(x => x.Eliminado == false).ToList());
        ViewState["partes"] = reparacion;
    }

    protected void BBuscar_Clicked(object sender, EventArgs e)
    {
        // buscamos la ods
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    public void UpdateValidators() {

        DTVAutorizacion.MaximunValue =
            DTVReparacion.MaximunValue =
            DTVRevision.MaximunValue = DateTime.Now;

        Shared estado = Shared.Get(DEstado.SelectedValue);
        RParametro.Enabled = DParametro.Items.Count > 1;
        RModelo.Enabled = estado.nReservado == (int)Shared.Tipos.EstadoFinal && (estado.parametro1&1) == 1; // es un estado final que exige cambio modelo y parametro.
        RMotivo.Visible = RObsMotivo.Visible = estado.nReservado == (int)Shared.Tipos.EstadoIntermedio && (estado.parametro1 & 2) == 2; // es un estado intermedio

        RD.Enabled=  // doa
        CVU.Enabled=
        RU.Enabled= 
        EU.Enabled = estado.nReservado == (int)Shared.Tipos.EstadoFinal;

        RD2.Enabled = RD.Enabled && RDOA.SelectedValue == "0"; // motivo DOA, solo cuando es no.

        CheckFotoValidator();
        RReparacion.Enabled = estado.nReservado == (int)Shared.Tipos.EstadoFinal; // es un estado final
        // cambiamos el valor de los validadores segun las variables.
        DTVRevision.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"]);
        DTVAutorizacion.MinumunValue = Shared.GetMaximunDateTime(ViewState["ingreso"], TRevision.Text);
        DTVReparacion.MinumunValue = Usuario.GetInstance().CanUpdate()
            ? Shared.GetMaximunDateTime(ViewState["ingreso"], TRevision.Text, TAutorizacion.Text)
            : DateTime.Now.AddMinutes(-15);

        // agregamos la reparacion
        for (int i = 0; i < GR.Rows.Count; i++)
        {
            DropDownList dsintoma = (DropDownList)GR.Rows[i].FindControl("DS");
            DropDownList drepuesto = (DropDownList)GR.Rows[i].FindControl("DI");
            DropDownList dreparacion = (DropDownList)GR.Rows[i].FindControl("DR");
            RequiredFieldValidator val = (RequiredFieldValidator)GR.Rows[i].FindControl("RR");
            val.Enabled = drepuesto.SelectedValue != "" || (dsintoma.SelectedValue != "" && estado.nReservado == (int)Shared.Tipos.EstadoFinal);
            val = (RequiredFieldValidator)GR.Rows[i].FindControl("RSintoma");
            val.Enabled = dreparacion.SelectedValue != "";
            val = (RequiredFieldValidator)GR.Rows[i].FindControl("RF");
            val.Enabled = dreparacion.SelectedValue != "";
        }
    }

    protected void AddRepuestoObligatorio(string repuestoId) {
        bool found = false;
        for (int j = 0; j < GR.Rows.Count; j++)
        {
            DropDownList drep = (DropDownList)GR.Rows[j].FindControl("DI");
            if (drep.SelectedValue == repuestoId)
            {
                found = true;
                break;
            }
        }
        // agregamos el repuesto.
        if (!found)
        {
            for (int j = 0; j < GR.Rows.Count; j++)
            {
                DropDownList dsintoma = (DropDownList)GR.Rows[j].FindControl("DS");
                if (dsintoma.SelectedValue == "")
                {
                    Utilidades.SelectInDropDown((DropDownList)GR.Rows[j].FindControl("DI"), repuestoId);
                    break;
                }
            }
        }
    }

    public bool UpdateRequisicionUnoE(CConector conector, string ods)
    {
        if (SITVersion.DisableUNOE)
            return true;
        List<string> oldRepuestos = ((string)ViewState["pendiente"] ?? "").Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        List<string> newRepuestos = TPropiedades.Text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        
        SolicitudUNOE solicitud = new SolicitudUNOE();
        solicitud.AlmacenId = (string)ViewState["CurrentCAC"];
        Shared cac = Shared.Get((string)ViewState["CurrentCAC"]);
        if (string.IsNullOrEmpty(cac.szParametro4)) // solo los cacs que tienen configurado el almacen de sistema uno
            return true;
        solicitud.Repuestos = new List<RepuestoUNOE>();

        foreach (string repuesto in newRepuestos) {
            if (!oldRepuestos.Contains(repuesto)) {

                Repuesto info= Repuesto.GetNombre(repuesto);
                if(info!=null && !string.IsNullOrEmpty(info.Id) && !string.IsNullOrEmpty(info.IdUnoE))
                    solicitud.Repuestos.Add(new RepuestoUNOE() { Id= info.Id, IdUNOE= info.IdUnoE });
            }
        }

        if (solicitud.Repuestos.Count > 0)
        {
            if (!ESB.InsertWebService(conector, ods, JsonConvert.SerializeObject(solicitud, SITVersion.JSONFormating), ESB.NombreWebService.UNOERequisionGT))
            {
                LMensaje.Text = conector.LastError;
                return false;
            }
        }
        return true;
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        GR_DataBind(GetReparacion().Where(x => x.Eliminado == false).ToList());
        using (CConector conector = new CConector())
        {
            LMensaje.Text = "";
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            Shared estado = Shared.Get(DEstado.SelectedValue);
            bool requiereRepuestos = usuario.GetPermisosRaiz("::ReparacionNoRequiereRepuestos")==0;
            // repuestos validos
            int totalrepuestos = 0;
            List<Shared> obligatorios = Shared.Get(Shared.Tipos.RepuestosObligatorios).Where(x => x.Nombre == HModelo.Value).ToList();
            List<Shared> obligatoriosCR = Shared.Get(Shared.Tipos.RepuestosObligatoriosCR).Where(x => x.Nombre == HModelo.Value).ToList();

            string []repuestosEntregados= conector.QueryString(
                                    "SELECT GROUP_CONCAT(repuesto) FROM solicitud_items WHERE ods={0} AND entrega IS NOT NULL AND devuelto IS NULL"
                                    , Query.GetValor(TODS.Text))
                                        .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            if(requiereRepuestos && usuario.CanUpdate() && (repuestosEntregados.Length==0 || (repuestosEntregados.Length==1 && string.IsNullOrEmpty(repuestosEntregados[0]))))
                requiereRepuestos = false;

            List<string> repuestosUsados = new List<string>();
            for (int i = 0; i < GR.Rows.Count; i++)
            {
                // revisamos que los codigos de reparacion no obliguen ningun estado final.
                DropDownList dreparacion = (DropDownList)GR.Rows[i].FindControl("DR");
                /*Shared reparacion = Shared.Get(dreparacion.SelectedValue);
                if (reparacion.parametro2 != null)
                {
                    if (DEstado.SelectedValue != reparacion.parametro2.ToString())
                    {
                        LMensaje.Text = "Por favor seleccione el estado final '" + Shared.Get(reparacion.parametro2.ToString()).Nombre + "'.";
                        return;
                    }
                }*/
                // obligatorios por codigo de reparacion
                if (dreparacion.SelectedValue.Length > 0) {
                    foreach (Shared obligatorio in obligatoriosCR.Where(x => x.Descripcion == dreparacion.SelectedValue))
                    {
                        totalrepuestos--; // necesita otro repuestos obligatorio
                        AddRepuestoObligatorio(obligatorio.Extra);
                    }
                }

                // revisamos los repuestos obligatorios
                DropDownList dpartes = (DropDownList)GR.Rows[i].FindControl("DI");
                if (dpartes.SelectedValue.Length > 0)
                {
                    totalrepuestos++;
                    if (!usuario.CanUpdate())
                    {
                        foreach (Shared obligatorio in obligatorios.Where(x => x.Descripcion == dpartes.SelectedValue))
                        {
                            totalrepuestos--; // necesita otro repuestos obligatorio
                            AddRepuestoObligatorio(obligatorio.Extra);
                        }
                    }
                    if (requiereRepuestos && estado.nReservado == (int)Shared.Tipos.EstadoFinal 
                        && !repuestosEntregados.Contains(dpartes.SelectedValue)
                        && Repuesto.Get(dpartes.SelectedValue).Inventario) {
                        // el repuesto no exite
                        string nombre = dpartes.SelectedItem.Text;
                        if(nombre.Length>40)
                            nombre= nombre.Substring(0, 40);
                        if (nombre.Length > 39)
                            nombre += "...";
                        LMensaje.Text = "Repuesto <b>" + nombre + "</b>, no entregado.";
                        return;
                    }
                    repuestosUsados.Add(dpartes.SelectedValue);
                }
            }

            if (estado.nReservado == (int)Shared.Tipos.EstadoFinal)
            {
                // verificamos que no tenga repuestos por entregar
                string nodevueltos = conector.QueryString(
                        "SELECT GROUP_CONCAT(items.nombre) FROM solicitud_items LEFT JOIN items ON (items.id=solicitud_items.repuesto) WHERE ods={0} AND entrega IS NOT NULL AND devuelto IS NULL AND solicitud_devolucion IS NOT NULL"
                        , Query.GetValor(TODS.Text));
                if (!string.IsNullOrEmpty(nodevueltos))
                {
                    LMensaje.Text = "Por favor devuelva los repuestos " + nodevueltos;
                    return;
                }

                if (PDevolver.Visible)
                {
                    for (int i = 0; i < GDevolucion.Rows.Count; i++) {
                        CheckBox check = (CheckBox)GDevolucion.Rows[i].FindControl("CR");
                        if (check.Checked) {
                            LMensaje.Text = "No se pueden devolver repuestos y realizar reparación simultaneamiente.";
                            return;
                        }
                    }
                }

                if (requiereRepuestos) // tiene que reparar con todos los repuestos solicitados
                {
                    for (int i = 0; i < repuestosEntregados.Length; i++)
                    {
                        if (!repuestosUsados.Contains(repuestosEntregados[i]))
                        {
                            Repuesto repuesto = Repuesto.Get(repuestosEntregados[i]);
                            string nombre = repuesto.Nombre + " - " + repuesto.Descripcion;
                            if (nombre.Length > 40)
                                nombre = nombre.Substring(0, 40);
                            if (nombre.Length > 39)
                                nombre += "...";
                            LMensaje.Text = "Repuesto <b>" + nombre + "</b>, no usado";
                            return;
                        }
                    }
                }
            }

            if (C2R.Checked && totalrepuestos > MaxRepuestos && !Usuario.GetInstance().CanAdmin())
            {
                LMensaje.Text = string.Format("Se ha superado el número máximo de repuestos a usar ({0}).", MaxRepuestos);
                return;
            }

            TUsuario.Text = regexDuplicated.Replace(
                regexSpaces.Replace(TUsuario.Text.Trim(), "$1"), "$1");

            UpdateValidators();
            Validate("");
            if (!IsValid)
                return;

            if (DEstado.SelectedItem.Text.ToLower()!="facturado" && TPropiedades.Text.ToLower().IndexOf(ViewState["imei"].ToString())!=-1) {
                LMensaje.Text = "El " + ViewState["imei"].ToString().ToUpper() + ", es el mismo del ingreso.";
                return;
            }

            if (!UCVerificacion.IsValid()) {

                LMensaje.Text = "Por favor realice todas las validaciones.";
                return;
            }

            if (!UCCorreccion.IsValid())
            {
                LMensaje.Text = "Por favor seleccione un tipo de correción.";
                return;
            }

            List<Reparacion> lReparacion = GetReparacion();

            if (DEstado.SelectedValue != "" && CM.Checked) {
            
                if (estado.nReservado == (int)Shared.Tipos.EstadoFinal) { // es un estado final
                    List<string> estadosValidos= null;
                    for (int i = 0; i < lReparacion.Count; i++)
                    {
                        if (string.IsNullOrEmpty(lReparacion[i].IdReparacion) || lReparacion[i].Eliminado)
                            continue;

                        Shared codigoReparacion = Shared.Get(lReparacion[i].IdReparacion);
                        string[] estadosfinales = codigoReparacion.szParametro2.Split(',');
                        if (estadosValidos == null)
                        {
                            estadosValidos = estadosfinales.ToList();
                        } else {
                            estadosValidos= estadosValidos.Intersect(estadosfinales).ToList();
                        }
                    }
                    if (estadosValidos == null || estadosValidos.Find(x => x == estado.Id)==null) {

                        if (estadosValidos == null || estadosValidos.Count == 0)
                        {
                            LMensaje.Text = "Códigos de reparación no coherentes.";
                        } else {
                            string nombre="";
                            foreach(string i in estadosValidos) {
                                if (i == "0")
                                    continue;
                                if(nombre.Length>0)
                                    nombre+=", ";
                                nombre += Shared.Get(i).Nombre;
                            }
                            LMensaje.Text = "Por favor seleccione un estado final valido (" + nombre + ").";
                            DEstado.Focus();
                        }
                        return;
                    }
                }
            }

            // validamos primero el imei que se encuentre en la lista
            if (UCModelo.Visible)
            {
                List<Shared> imeis = Shared.Get(Shared.Tipos.Imeis).Where(x => x.parametro1.ToString() == UCModelo.IdModelo).ToList();
                if (imeis.Count > 0)
                {
                    bool coincide = false;
                    foreach (Shared imei in imeis)
                    {
                        Regex regex = new Regex("IMEI:" + imei.Nombre.Replace("*", ".*") + "$", RegexOptions.IgnoreCase);
                        if (regex.IsMatch(TPropiedades.Text))
                        {
                            coincide = true;
                            break;
                        }
                    }
                    if (!coincide)
                    {
                        LMensaje.Text = "Por favor ingrese un IMEI para el modelo valido.";
                        TPropiedades.Focus();
                        return;
                    }
                }
            }

            conector.StartTransaction();
            Query query = new Query("ods");
            string id = ViewState["ods"].ToString();

            string szCentro = TCentro.Text.Trim();
            string szUsuario = TUsuario.Text.Trim();
            Shared modelo = Shared.Get(HModelo.Value);

            if (!usuario.CanUpdate())
            {
                if (LConsolidadasCentro.Text.Length != 0)
                    szCentro = LConsolidadasCentro.Text.Trim() + "\r\n" + szCentro;
                if (LConsolidadasUsuario.Text.Length != 0)
                    szUsuario = LConsolidadasUsuario.Text.Trim() + "\r\n" + szUsuario;
            }
            query["observacionFinal"] = szCentro.ToUpper().Trim();
            query["observacionUsuario"] = szUsuario.ToUpper().Trim();
            if(PR.Visible)
                query["observacionesReclamacion"] = TReclamacion.Text.ToUpper().Trim();

            switch (modelo.parametro1.ToString())
            {
                case SamsungUtils.IdMarcaSamsung:
                    query["samsungTicket"] = TTicket.Text;
                    break;
                case Shared.IdMarcaApple:
                    query["appleTicket"] = TTicket.Text;
                    break;
            }

            if (conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id)))==-1) {
                LMensaje.Text = conector.LastError;
                return;
            }

            if (usuario.CanUpdate())
            {
                query = new Query("telefono");

                query["modelo_reparacion"] = UCForceModelo.IdModelo;

                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            query = new Query("fechas");

            string fechaReparacion = (!usuario.CanUpdate() && estado.nReservado == (int)Shared.Tipos.EstadoFinal && TReparacion.Text.Length == 0) 
                ? Query.GetMySQLDateFormat(DateTime.Now, true) 
                : Query.GetMySQLDateFormat(TReparacion.Text, true);
            query["reparacion"] = fechaReparacion;
            query["reparacionv"]= fechaReparacion; // si se desea habilitar el retrazo de las ODS es necesario eliminar este campo.
            query["elaboracion"] = Query.GetMySQLDateFormat(TRevision.Text);
            query["autorizacion"] = Query.GetMySQLDateFormat(TAutorizacion.Text);
            query["lastAccess"] = "SYSDATE()";

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1) {
                LMensaje.Text = conector.LastError;
                return;
            }

            query = new Query("empleados");

            query["tecnico"]= UCTecnico.Visible ? UCTecnico.IdTecnico : DTecnico.SelectedValue;
            query["digitadorf"] = usuario.GetID();

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            List<string> devoluciones = new List<string>();
            // Guardamos las devoluciones
            if (PDevolver.Visible)
            {
                query = new Query("solicitud_items");

                query["solicitud_devolucion"] = "SYSDATE()";

                for (int i = 0; i < GDevolucion.Rows.Count; i++)
                {
                    CheckBox check = (CheckBox)GDevolucion.Rows[i].FindControl("CR");
                    if (check.Checked)
                    { // hacer la devolucion
                        devoluciones.Add(GDevolucion.DataKeys[i].Values["entregadopor"].ToString());
                        if (conector.QueryMod(query.GetUpdate("ods={0} AND repuesto={1} AND removido='0000-00-00 00:00:00' AND entrega IS NOT NULL AND devuelto IS NULL AND solicitud_devolucion IS NULL", Query.GetValor(id), Query.GetValor(GDevolucion.DataKeys[i].Values["repuesto"]))) == -1)
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                }
            }

            // Almacennamos el ultimo IMEI usado
            string lastIMEIUsed = (string)ViewState["lastIMEIUsed"];
            if (!string.IsNullOrEmpty(lastIMEIUsed) && lastIMEIUsed != Shared.ExtractIMEI(TPropiedades.Text))
            {

                query = new Query("reparacion_imei");

                query["ods"] = id;
                query["imei"] = lastIMEIUsed;
                query["fecha"] = "SYSDATE()";

                if (conector.QueryMod(query.GetInsertUpdate()) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            query = new Query("descripcion");

            query["PropiedadesEx"] = "";
            query["newimei"] = "";

            if (DEstado.SelectedValue != "")
            {
                if (estado.nReservado == (int)Shared.Tipos.EstadoFinal)
                { // es un estado final
                    query["PropiedadesEx"] = DEstado.SelectedValue + "?" + TPropiedades.Text;
                    query["newimei"] = Shared.ExtractIMEI(TPropiedades.Text);
                    if (CUpdatePrices.Checked)
                        query["precios"] = "";
                    query["verificacionm"]= UCVerificacion.VerificacionesObligatorias;
                    query["verificaciono"] = UCVerificacion.VerificacionesOpcionales;
                    query["alcatel_failure"] = DCF.SelectedValue;
                } else {
                    query["estado"] = DEstado.SelectedValue;
                    query["pendiente"] = TPropiedades.Text;
                    query["precios"] = CUpdatePrices.Checked ? "" : Reparacion.GetPrecios((List<Reparacion>)ViewState["precioPendiente"]);

                    if ((string)ViewState["pendiente"] != TPropiedades.Text) {
                        if (!UpdateRequisicionUnoE(conector, id))
                            return;
                    }

                    if (GEI.Rows.Count==0 && Shared.Get(DEstado.SelectedValue).nReservado == (int)Shared.Tipos.EstadoIntermedio && ViewState["estado"].ToString() != DEstado.SelectedValue) // aqui guardamos el quien escribio el estado intermedio si antes estaba en blanco.
                    {
                        query["digitadorEstado"] = usuario.GetID();
                        query["fechaEstado"] = "SYSDATE()";
                    }

                    if (PRepuestos.Visible) // solo cuando los repuestos estan pendientes
                    {
                        bool repuestos = false;
                        for (int i = 0; i < GRepuestos.Rows.Count; i++)
                        {
                            if (((CheckBox)GRepuestos.Rows[i].FindControl("CR")).Checked)
                            {
                                repuestos = true;
                                break;
                            }
                        }

                        if (repuestos) // actualizamos la actual, porque hay por lo menos un repuesto pendiente
                        {
                            int key = random.Next();

                            // List<RepuestoUNOE> solicitudes = new List<RepuestoUNOE>();
                            // agregamos los repuestos nuevamente
                            Query solicitud = new Query("solicitud_items");

                            solicitud["ods"] = id;
                            solicitud["solicitante"] = usuario.Id;
                            solicitud["generated"] = key;
                            solicitud["removido"] = "0000-00-00 00:00:00";

                            for (int i = 0; i < GRepuestos.Rows.Count; i++)
                            {
                                if (((CheckBox)GRepuestos.Rows[i].FindControl("CR")).Checked)
                                {
                                    string idRepuesto = GRepuestos.DataKeys[i].Values["id"].ToString();
                                    Repuesto repuesto = Repuesto.Get(idRepuesto);
                                    solicitud["repuesto"] = repuesto.Id;
                                    // solicitudes.Add(new RepuestoUNOE(repuesto.Id, repuesto.IdUnoE));

                                    if (conector.QueryMod(solicitud.GetInsertUpdate()) == -1)
                                    {
                                        LMensaje.Text = conector.LastError;
                                        return;
                                    }
                                }
                            }

                            /*ESB.InsertWebService(conector, id
                                , JsonConvert.SerializeObject(new SolicitudUNOE(usuario.GetCaCPrincipal(), HMarca.Value, solicitudes), ESB.JSONFormating)
                                , ESB.NombreWebService.UNOESalida);*/

                            // eliminamos los repuestos que se han removido en los pendientes
                            solicitud = new Query("solicitud_items");

                            solicitud["removido"] = "SYSDATE()";

                            if (conector.QueryMod(solicitud.GetUpdate("ods={0} AND removido='0000-00-00 00:00:00' AND (`generated` IS NULL OR `generated`!={1})", Query.GetValor(id), Query.GetValor(key))) == -1)
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }

                            // limpiamos el ID actual
                            solicitud = new Query("solicitud_items");

                            solicitud["generated"] = "";

                            if (conector.QueryMod(solicitud.GetUpdate("ods={0}", Query.GetValor(id), Query.GetValor(key))) == -1)
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }
                    }
                }
            } else {
                query["estado"] = "";
                query["pendiente"] = "";
                query["digitadorEstado"] = "";
                query["fechaEstado"] = "";
                query["verificacionm"] = "";
                query["verificaciono"] = "";
            }
            query["nuevo_modelo"]= UCModelo.IdModelo;
            query["parametroefinal"]= DParametro.SelectedValue;
            if (DEstado.SelectedValue.Length == 0) {
                query["doa"] = "";
                query["doa_obs"] = "";
            } else if (PDOA.Visible) {
                query["doa"] = RDOA.SelectedValue;
                query["doa_obs"] = TDOA.Text;
            }

            if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            for (int i = 0; i < lReparacion.Count; i++) {

                if (string.IsNullOrEmpty(lReparacion[i].IdSintoma))
                {
                    if (usuario.CanDelete() && !string.IsNullOrEmpty(lReparacion[i].IdTabla))
                    {
                        lReparacion[i].Eliminado=true;
                    } else {
                        continue;
                    }
                }

                query = new Query("partes");
                if (lReparacion[i].Eliminado) {
                    if (!string.IsNullOrEmpty(lReparacion[i].IdTabla)) {
                        if (conector.QueryMod(query.GetDelete("id=" + Query.GetValor(lReparacion[i].IdTabla))) == -1)
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                    continue;
                }

                query["autorizado"] = lReparacion[i].Autoriza ? "1" : "2"; // el dos no se porque va?
                query["csintoma"] = lReparacion[i].IdSintoma;
                query["creparacion"] = lReparacion[i].IdReparacion;
                query["numeroparte"] = lReparacion[i].IdRepuesto;
                query["cfalla"] = lReparacion[i].IdFalla;
                query["codigo"] = lReparacion[i].CodigoFabricante;
                if (CUpdatePrices.Checked)
                    query["precio"] = "";
                else query["precio"] = lReparacion[i].Valor;
                query["ubicacion"] = "";

                if (string.IsNullOrEmpty(lReparacion[i].IdTabla))
                {
                    // verificamos que no exista
                    if (!string.IsNullOrEmpty(conector.QueryString("SELECT 1 FROM partes WHERE ods={0} AND csintoma={1} AND generatedkey={2}", Query.GetValor(id), Query.GetValor(lReparacion[i].IdSintoma), lReparacion[i].GeneratedKey))) // ya existe
                        continue;

                    query["ods"] = id;
                    query["generatedkey"] = lReparacion[i].GeneratedKey.ToString();
                    if (conector.QueryMod(query.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                } else {
                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(lReparacion[i].IdTabla))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
            }

            // guardamos el estado intermedio
            if (estado.nReservado == (int)Shared.Tipos.EstadoIntermedio) { 

                EstadoI estadoi = (EstadoI)ViewState["estadoi"];
                if (estadoi == null || !estadoi.Equals(estado.Id, TPropiedades.Text, DMotivo.SelectedValue, TObsEstadoI.Text)) {

                    query = new Query("estado_ods");
                    query["ods"] = id;
                    query["estado"] = estado.Id;
                    query["parametro"] = TPropiedades.Text;
                    query["fecha"] = "SYSDATE()";
                    query["digitador"] = usuario.Id;
                    query["motivo"] = DMotivo.SelectedValue;
                    query["observaciones"] = TObsEstadoI.Text.Trim();

                    if (conector.QueryMod(query.GetInsert()) == -1) {

                        LMensaje.Text = conector.LastError;
                        return;
                    }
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
                if (DEstado.SelectedValue != "")
                {
                    if (!string.IsNullOrEmpty(estado.szParametro2)) // solo cambiamos el estado si en amdocs esta sin estado
                    {
                        List<Amdocs.UpdateCase.FlexibleAttributeVO> atributosFlexibles = new List<Amdocs.UpdateCase.FlexibleAttributeVO>();
                        AmdocsHelpers.TipoSolicitud tipoSolicitud = AmdocsHelpers.TipoSolicitud.Rep;

                        string estadoamdocs = LEstadoI.Text.ToLower();
                        if (DEstado.SelectedItem != null) {
                            if (DEstado.SelectedItem.Text.ToLower().Contains("1480"))
                                estadoamdocs = DEstado.SelectedItem.Text.ToLower();
                        }
                        if (estadoamdocs.Contains("1480"))
                        {
                            if (estadoamdocs.Contains("cambio"))
                                tipoSolicitud = AmdocsHelpers.TipoSolicitud.CambEqp;
                            else tipoSolicitud = AmdocsHelpers.TipoSolicitud.DevValPagado;
                        }

                        atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_SistRepa", flexAttriValue = "SIT" });
                        if (!string.IsNullOrEmpty(UCModelo.IdModelo))
                        {
                            Shared nuevomodelo = Shared.Get(UCModelo.IdModelo);
                            Shared marca = Shared.Get(modelo.parametro1.ToString());
                            atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_Marca", flexAttriValue = marca.Nombre }); // marca
                            atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_Modelo", flexAttriValue = nuevomodelo.Descripcion }); // modelo
                        }
                        atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_MSISDN", flexAttriValue = ViewState["telefono_numero"].ToString() }); // min
                        atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_TipoSolicitud", flexAttriValue = tipoSolicitud.ToString() }); // un listado de atributos
                        if (TPropiedades.Text.Contains("IMEI:"))
                        {
                            int pos = TPropiedades.Text.IndexOf("IMEI:");
                            atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_NuevoIMEI", flexAttriValue = TPropiedades.Text.Substring(pos + 5).Trim().Substring(0, 15) });
                            atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_CausaRepa", flexAttriValue = "329" }); // este es un elemento estatico para los cambios de servicio
                            string color = (string)ViewState["colori"];
                            color= Shared.Get(color).Nombre;
                            if (string.IsNullOrEmpty(color))
                                color = "GENERICO";
                            atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_Color", flexAttriValue = color }); // no usamos color para la devolucion
                        }
                        if (!string.IsNullOrEmpty(fechaReparacion))
                        {
                            atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_FechaRepa", flexAttriValue = fechaReparacion });
                            try
                            {
                                TimeSpan ts = Query.GetFromMySQLDate(fechaReparacion) - (DateTime)ViewState["fecha_ingreso"];
                                atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_DiasExtGarant", flexAttriValue = ts.Days.ToString() }); // extension de garantia
                            } catch { }
                        }
                        // atributosFlexibles.Add(new Amdocs.UpdateCase.FlexibleAttributeVO() { flexAttrName = "ServTec_Costo", flexAttriValue = "" }); // el costo de la reparacion

                        if (!ESB.UpdateCaseAmdocs(conector, (string)ViewState["idAmdocs"], id, AmdocsStatus.GetEnumEstado(estado.szParametro2), atributosFlexibles))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                }
                if (TUsuario.Text.Length > 0)
                {
                    if (!ESB.AmdocsAddNotesToCase(conector, (string)ViewState["idAmdocs"], id, TUsuario.Text))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
            }


            /*if (!string.IsNullOrEmpty((string)ViewState["samsungTicket"]))
            {
                string estadoSamsung = fechaReparacion.Length>0 ? "ST035;HL005" : "";
                if (estado.nReservado == (int)Shared.Tipos.EstadoIntermedio)
                    estadoSamsung = Shared.Get(estado.parametro2.ToString()).Extra;

                if (!ESB.InsertWebService(conector, id, estadoSamsung, ESB.NombreWebService.SamsungUpdate))
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }*/

            if (!string.IsNullOrEmpty(SonyUtils.EndPoint) && !string.IsNullOrEmpty((string)ViewState["sonyOrder"]))
            {
                int status = 0;
                int.TryParse((string)ViewState["claim_status"], out status);
                if (string.IsNullOrEmpty((string)ViewState["claim_status"]))
                {
                    if (string.IsNullOrEmpty((string)ViewState["estado"]) && DEstado.SelectedValue != "")
                    {
                        if (!ESB.InsertWebService(conector, id, status.ToString(), ESB.NombreWebService.SonyUpdateEvent))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }

                    if ((string.IsNullOrEmpty((string)ViewState["estado"]) && DEstado.SelectedValue != "")
                        || (Shared.Get((string)ViewState["estado"]).nReservado == (int)Shared.Tipos.EstadoIntermedio && estado.nReservado == (int)Shared.Tipos.EstadoFinal))
                    { // cambio de estado intermedio a estado final o tiene un nuevo estado intermedio
                        if (!ESB.InsertWebService(conector, id, status.ToString(), ESB.NombreWebService.SonyRepair, true))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                        if (estado.nReservado == (int)Shared.Tipos.EstadoFinal)
                        {
                            query = new Query("ods");
                            query["huawei_status"] = status;
                            if (conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id))) == -1)
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }
                    }
                } else if (PH.Visible) {
                    if (DAccion.SelectedValue == "0")
                    { // actualizar
                        if (!ESB.InsertWebService(conector, id, status.ToString(), ESB.NombreWebService.SonyRepair, true))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                    else if (DAccion.SelectedValue == "1")
                    { // nuevo caso
                        status++;
                        if (!ESB.InsertWebService(conector, id, status.ToString(), ESB.NombreWebService.SonyCreateInitial))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                        if (!ESB.InsertWebService(conector, id, status.ToString(), ESB.NombreWebService.SonyUpdateEvent))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                        if (!ESB.InsertWebService(conector, id, status.ToString(), ESB.NombreWebService.SonyRepair, true))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                        query = new Query("ods");
                        query["huawei_status"] = status;
                        if (conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id))) == -1)
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                }

            }

            /*if (!string.IsNullOrEmpty((string)ViewState["motorolaWorkOrder"]))
            {
                if (fechaReparacion.Length > 0) // actualizamos motorola
                {
                    if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.MotorolaUpdateCase))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                    if (!string.IsNullOrEmpty(MotorolaUtil.MotorolaRepairURLTest) && !ESB.InsertWebService(conector, id, null, ESB.NombreWebService.MotorolaUpdateCaseTest)) {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                } else if (!string.IsNullOrEmpty(MotorolaUtil.MotorolaEndPointWS) && estado.nReservado == (int)Shared.Tipos.EstadoIntermedio) { // esta pendiente

                    string repuestos= GetRepuestosPendientes(false);
                    if (string.IsNullOrEmpty(repuestos)) // esta pendiente por telefono
                        repuestos = modelo.szParametro3;

                    if (!ESB.InsertWebService(conector, id, repuestos, ESB.NombreWebService.MotorolaPartsHold))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
            }*/

            if (!string.IsNullOrEmpty(HuaweiUtils.EndPoint) && modelo.parametro1 != null && modelo.parametro1.ToString() == HuaweiUtils.IdMarca)
            {
                bool save = false;
                int status = 0;
                int.TryParse((string)ViewState["huawei_status"], out status);
                if (string.IsNullOrEmpty(fechaReparacion)) { // es una revision
                    if (status == 0) { // ejecute la accion
                        save = true;
                    }
                } else {
                    if (status < 2 || status % 2 == 1 || (PH.Visible && DAccion.SelectedValue == "0"))
                    {
                        if(status==0)
                            status=1;
                        save = true;
                    } else if (PH.Visible && DAccion.SelectedValue == "1") {// nuevo
                        status++;
                        save = true;
                    }
                }
                if (save) {// ya no depende de la fecha de reparación con solo tocar la reparacion entonces se envia una actualizacion
                    if (!ESB.InsertWebService(conector, id, status > 2 ? status.ToString() : null, ESB.NombreWebService.HuaweiUpdate))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
                if (save || DAccion.SelectedValue == "1") // nuevo
                {
                    if (DAccion.SelectedValue == "1" && status % 2 == 1 && string.IsNullOrEmpty(fechaReparacion)) // es impar, entonces lo volvemos par
                        status++;
                    else if (DAccion.SelectedValue == "0" && status%2==0) // mantenemos el mimso numero no lo aumentamos, si es par
                        status--;
                    query = new Query("ods");
                    query["huawei_status"] = ++status;
                    if (conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
            }

            if (!string.IsNullOrEmpty(ViewState["AlcatelCaseNumber"] as string)) {
                string caseId = ViewState["AlcatelCaseNumber"] as string;
                if (caseId.StartsWith(AlcatelUtils.AdvanceExchangePrefix))
                {
                    if (estado.nReservado == (int)Shared.Tipos.EstadoFinal)
                    {
                        if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.AlcatelConfirmationReceivedDeviceCustomer))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                } else if (estado.Id == Alcatel.AlcatelUtils.Presupuesto) {
                    if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.AlcatelNotifyInvalidWarranty))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
                else
                {
                    if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.AlcatelInRepairProcess))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                    if (estado.nReservado == (int)Shared.Tipos.EstadoFinal)
                    {
                        if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.AlcatelRepairComplete))
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                }
            }

            if (!SITVersion.DisableUNOE)
            {
                // Ya se ha entregado un telefono
                /*if (!string.IsNullOrEmpty((string)ViewState["unoe"]) && !string.IsNullOrEmpty(UNOEUtils.Usuario))
                {
                    string antiguoIMEI = (string)ViewState["ImeiCambioServicio"];
                    if (!string.IsNullOrEmpty((antiguoIMEI)))
                    {
                        if (antiguoIMEI != Shared.ExtractIMEI(TPropiedades.Text))
                        { // cambio el IMEI es necesario hacer una devolucion
                            ESB.InsertWebService(conector, id
                                , JsonConvert.SerializeObject(new SolicitudUNOE(usuario.GetCaCPrincipal(), new List<RepuestoUNOE>() { new RepuestoUNOE(null, null, antiguoIMEI) }), SITVersion.JSONFormating)
                                , ESB.NombreWebService.UNOEEntrada);
                        }
                    }
                }*/

                Shared cac = Shared.Get(usuario.GetCaCPrincipal());
                if (!string.IsNullOrEmpty(cac.szParametro4) && !string.IsNullOrEmpty(UNOEUtils.Usuario))
                {
                    if (DEstado.SelectedValue == UNOEUtils.EstadoFinalCambioDeServicio && (string)ViewState["ImeiCambioServicio"] != Shared.ExtractIMEI(TPropiedades.Text))
                    { // es un cambio de servicio
                        Shared newmodel = Shared.Get(UCModelo.IdModelo);
                        if (!string.IsNullOrEmpty(newmodel.szParametro4))
                        {
                            ESB.InsertWebService(conector, id
                                , JsonConvert.SerializeObject(new SolicitudUNOE(usuario.GetCaCPrincipal(), SolicitudUNOE.TipoDocumento.RG, new List<RepuestoUNOE>() { new RepuestoUNOE(null, null, Shared.ExtractIMEI(TPropiedades.Text), UCModelo.IdModelo) }), SITVersion.JSONFormating)
                                , ESB.NombreWebService.UNOESalida);
                        }
                    }
                }
            }


            if (!string.IsNullOrEmpty((string)ViewState["digitador"]))
            {
                LMensaje.Text = UCCorreccion.InsertCorrecciones(conector, id, ViewState["digitador"].ToString(), usuario.GetID(), "2");
                if (LMensaje.Text.Length != 0) // salio un error en la inserccion
                    return;
            }

            if (!PageState.SaveODS(conector, (string)ViewState["ods"], usuario.Id, PageState.TipoDigitacion.Reparacion, (byte[])ViewState["original"]))
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            // actualizamos las tablas de la ODS
            if (!ODS.Update(conector, id)) {
                LMensaje.Text = conector.LastError;
                return;
            }

            conector.Commit();

            if (PSubirImagenes.Visible) {
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    try
                    {
                        if (Request.Files[i].ContentLength <= 0)
                            continue;
                        TransferUtility fileTransferUtility = new TransferUtility(S3Bucket.amazonS3Client);
                        TransferUtilityUploadRequest request = new TransferUtilityUploadRequest()
                        {
                            StorageClass = Amazon.S3.S3StorageClass.StandardInfrequentAccess,
                            InputStream = Request.Files[i].InputStream,
                            BucketName = S3Bucket.BucketName + "/" + S3Bucket.CarpetaFotosReparacion,
                            Key = RepairPhoto.GetPhotoName(id, i + RFotos.Items.Count, Path.GetExtension(Request.Files[i].FileName))
                        };
                        fileTransferUtility.Upload(request);
                    }
                    catch (Exception ex)
                    {
                        LMensaje.Text = "<br/>Error subiendo la foto" + (i + 1) + ": " + ex.Message;
                        return;
                    }
                }
            }

            foreach (string devolucion in devoluciones)
                CUsuario.CleanDevolucion(devolucion);

            if (usuario.CanUpdate() && !CM.Checked)
                SDG.SIT.Cache.Set("ODS_SkipMatrix_" + id, "1");
            else SDG.SIT.Cache.Remove("ODS_SkipMatrix_" + id);

            if(usuario.CanAdmin() && !C2R.Checked)
                SDG.SIT.Cache.Set("ODS_Skip2R_" + id, "1");
            else SDG.SIT.Cache.Remove("ODS_Skip2R_" + id);

            ((ing)Master).SetParametros("?ods=" + id);
            ((ing)Master).SetResultado("Orden de servicio " + id + " editada.");
        }
    }

    protected void DRepuesto_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<Reparacion> reparacion = (List<Reparacion>)ViewState["partes"];
        DropDownList repuesto = (DropDownList)sender;
        GridViewRow row = (GridViewRow)repuesto.Parent.Parent;
        Label label= (Label)row.FindControl("LV");
        label.Text = string.Format("{0:C0}", repuesto.SelectedValue=="" ? 0 : Reparacion.GetValor((List<Reparacion>)ViewState["precioPendiente"], reparacion, repuesto.SelectedValue));
    }

    public void CheckFotoValidator() {
        try
        {
            CVFoto.ErrorMessage =
            RFoto.ErrorMessage = "Por favor seleccione una imagen con el número de la ODS y con formato JPG o ZIP (Max: 1MB).";
            Shared estadomarca = Shared.Get(Shared.Tipos.ParametrosEstadoFinal).Where(x => x.szReservado == HMarca.Value && x.Nombre == DEstado.SelectedValue).FirstOrDefault();
            RFoto.Enabled = estadomarca!=null && estadomarca.parametro2 != null && estadomarca.parametro2.Value > 0 && ViewState["garantiain"] != null;

            int fotos = ViewState["garantiain"] != null && estadomarca!=null ? estadomarca.parametro2.Value : 0;
            fotos -= RFotos.Items.Count;
            RFoto.Enabled = fotos > 0;
            CVFoto.Attributes["nf"] = fotos<1 ? "1" : fotos.ToString();
            if (fotos > 1) {
                RFoto.ErrorMessage =
                CVFoto.ErrorMessage = "Por favor seleccione por lo menos " + fotos + " imágenes con el número de la ODS y con formato JPG o ZIP (Max: 1MB).";
            }
        } catch { }
    }

    public string GetRepuestosPendientes(bool format=true) {

        string repuestos = "";

        List<Reparacion> pendientes = (List<Reparacion>)ViewState["precioPendiente"];
        if (pendientes != null)
        {
            foreach (Reparacion repuesto in pendientes)
            {
                if (!string.IsNullOrEmpty(repuestos))
                    repuestos += ",";
                if (format)
                    repuestos += string.Format("<span title='{1} - {2:C0}'>{0}</span>", HttpUtility.HtmlEncode(repuesto.NombreRepuesto), HttpUtility.HtmlEncode(repuesto.DescripcionRepuesto), repuesto.Valor);
                else repuestos += repuesto.NombreRepuesto;
            }
            if(format)
                LTotalP.Text = string.Format("{0:C0}", pendientes.Sum(x => x.Valor));
        }
        return repuestos;
    }

    protected void DEstado_SelectedIndexChanged(object sender, EventArgs e) {

        Shared estado= Shared.Get(DEstado.SelectedValue);

        // es un estado final
        UCModelo.Visible= 
            estado.nReservado == (int)Shared.Tipos.EstadoFinal && (estado.parametro1&1) == 1;
        RMotivo.Visible= RObsMotivo.Visible= 
        DMotivo.Visible = estado.nReservado == (int)Shared.Tipos.EstadoIntermedio && (estado.parametro1 & 2) == 2;

        // es un estado intermedio.
        RRevision.Enabled = estado.nReservado == (int)Shared.Tipos.EstadoIntermedio;
        RFoto.Enabled = false;

        DCF.Visible =
        CVU.Enabled=
        RU.Enabled=
        EU.Enabled = estado.nReservado == (int)Shared.Tipos.EstadoFinal;

        PRepuestos.Visible =
        BRepuestos.Visible = 
            estado.nReservado == (int)Shared.Tipos.EstadoIntermedio && (estado.parametro1&1) == 1;

        CReparacion.Enabled = DEstado.SelectedValue != "";

        if (string.IsNullOrEmpty(estado.Nombre))
            estado.Nombre = "";

        SParametro.SelectParameters["nReservado"].DefaultValue = estado.Extra;
        switch (estado.Extra) {
            case "33":
                LParametro.Text="Cambio realizado";
                Shared.FillDropDown(DParametro, Shared.Tipos.ParametrosCambioDeServicio);
                break;
            case "34":
                LParametro.Text= "Motivo";
                Shared.FillDropDown(DParametro, Shared.Tipos.ParametrosFacturados);
                break;
            case "62":
                LParametro.Text = "Motivo";
                Shared.FillDropDown(DParametro, Shared.Tipos.ParametrosFueraDeGarantia);
                break;
            default:
                LParametro.Text= "Parámetro";
                DParametro.Items.Clear();
                break;
        }
        RParametro.Visible= 
        DParametro.Visible = DParametro.Items.Count > 1;

        string propiedades = estado.Descripcion;
        if (propiedades == null)
            propiedades = "";

        if (estado.Nombre!=null && estado.Nombre.ToLower() == "cambio de servicio") {
            Shared marca = Shared.Get(HMarca.Value);
            propiedades= marca.Descripcion.Replace("?","");
        }

        Shared modelo = Shared.Get(HModelo.Value);
        LVerifacion.Visible=
        UCVerificacion.InternalVisible = estado.nReservado == (int)Shared.Tipos.EstadoFinal && (estado.parametro1&2)==2;
        if (modelo.Descripcion.ToLower().Contains("modem ") || modelo.Descripcion.ToLower().Contains("planta "))
            LVerifacion.Visible = UCVerificacion.InternalVisible = false; // No lo activamos para plantas o nombre

        // verificamos si la marca tiene parametros adiciones
        try
        {
            propiedades = Shared.Get(Shared.Tipos.ParametrosEstadoFinal).Where(x => x.szReservado == HMarca.Value && x.Nombre == estado.Id).First().Descripcion;
            CheckFotoValidator();
        } catch { }

        RPropiedades.Enabled = DEstado.SelectedValue != "";
        if (BRepuestos.Visible) // los repuestos estan visibles
        {
            RPropiedades.ErrorMessage = "Por favor seleccione un repuesto pendiente.";
            LTotalP.Visible = 
            LRepuestos.Visible = true;
            TPropiedades.ReadOnly = true;
            TPropiedades.CssClass += " hide";

            LRepuestos.Text = GetRepuestosPendientes();
            propiedades = "";
        } else {
            RPropiedades.ErrorMessage = "Por favor ingrese una propiedad.";
            LTotalP.Visible =
            LRepuestos.Visible = false;
            TPropiedades.ReadOnly = false;
            TPropiedades.CssClass = TPropiedades.CssClass.Replace(" hide", "");
            RPropiedades.Enabled = !string.IsNullOrEmpty(propiedades.Trim());
        }

        RFormatoPropiedades.Enabled= !string.IsNullOrEmpty(propiedades);
        RFormatoPropiedades.ValidationExpression = "^" + propiedades + "$";
        TPropiedades.Text = "";

        List<string> mascaras = new List<string>();

        // TPropiedades.Rows = propiedades.Replace("\\", "").Length > MaxLenPropiedades ? 2 : 1;
        JavaScriptUtil.RegisterScriptBlock(UPropiedades, "prop", "$(function() { estadoFinal=" + (estado.nReservado == (int)Shared.Tipos.EstadoFinal ? "true" : "false") + "; " 
            + JavaScriptUtil.GetJavaScriptInputMask(TPropiedades, propiedades, false) 
            +  " setTimeout(function() { $('#" 
            + RReparacion.ClientID + "').enableValidator(estadoFinal); var $prop= $('#" 
            + TPropiedades.ClientID + "'); $prop.attr('rows', $prop.val().length>84 ? 2: 1); },1000); });");
    }

    public void OnValidate_Observaciones(object sender, ServerValidateEventArgs args)
    {
        args.IsValid = Shared.GetCountFromMD5(TCU.Text, (string)ViewState["___c"]) > 199;
        if (TUsuario.Text.Length > 200 && !args.IsValid) {
            Logs.WriteLog("Error Validando observaciones: " + (string)ViewState["___c"]  + "\n" + Logs.DumpPage(HttpContext.Current.Server, Request));
        }
    }
    public void OnValidate_DEstado(object sender, ServerValidateEventArgs args)
    {
        args.IsValid = TReparacion.Text.Length == 0 || Shared.Get(args.Value).nReservado == (int)Shared.Tipos.EstadoFinal;
    }

    public void OnValidate_IMEI(object sender, ServerValidateEventArgs args)
    {
        string imei = Shared.ExtractIMEI(args.Value);
        args.IsValid = string.IsNullOrEmpty(imei) || Shared.LuhnChk(imei);
        /*args.IsValid = true;
        int pos= args.Value.IndexOf("IMEI:");
        if (pos != -1)
            args.IsValid = Shared.LuhnChk(args.Value.Substring(pos+5).Trim().Substring(0, 15));*/
    }
    public void OnValidate_Pendientes(object sender, ServerValidateEventArgs args) {
        
        args.IsValid = false;
        for (int i = 0; i < GRepuestos.Rows.Count; i++) {
            CheckBox check = (CheckBox)GRepuestos.Rows[i].FindControl("CR");
            if (check.Checked) {
                args.IsValid = true;
                break;
            }
        }
    }
    public void OnValidate_Reparacion(object sender, ServerValidateEventArgs args)
    {
        args.IsValid = false;
        for (int i = 0; i < GR.Rows.Count; i++)
        {
            DropDownList drop = (DropDownList)GR.Rows[i].FindControl("DS");
            if (drop.SelectedValue != "") {
                args.IsValid = true;
                break;
            }
        }
        if (GR.GetGridColumn("Falla").Visible)
        {
            args.IsValid = false;
            for (int i = 0; i < GR.Rows.Count; i++)
            {
                DropDownList drop = (DropDownList)GR.Rows[i].FindControl("DF");
                if (drop.SelectedValue != "")
                {
                    args.IsValid = true;
                    break;
                }
            }
        }
    }

    public void BAgregar_OnClicked(object sender, EventArgs e)
    {
        Validate("pendientes");
        DEstado_SelectedIndexChanged(sender, e);
        if (!IsValid)
            return;

        string entregados = (string)ViewState["entregados"];
        if (!string.IsNullOrEmpty(entregados)) {
            List<string> Entregados = entregados.Split(',').ToList();
            for (int i = 0; i < GRepuestos.Rows.Count; i++) {
                if (Entregados.Contains(GRepuestos.DataKeys[i].Values["id"].ToString())) {
                    CheckBox check = (CheckBox)GRepuestos.Rows[i].FindControl("CR");
                    check.Checked = true;
                }
            }
        }

        // primero verificamos los repuestos obligatorios.
        List<Shared> obligatorios = Shared.Get(Shared.Tipos.RepuestosObligatorios).Where(x => x.Nombre == HModelo.Value).ToList();
        for (int i = 0; i < GRepuestos.Rows.Count; i++)
        {
            CheckBox check = (CheckBox)GRepuestos.Rows[i].FindControl("CR");
            if (check.Checked)
            {
                foreach (Shared repuesto in obligatorios) {
                    if (Repuesto.Get(repuesto.Descripcion).Nombre == GRepuestos.DataKeys[i].Values["referencia"].ToString()) {
                        string obligatorio = Repuesto.Get(repuesto.Extra).Nombre;
                        foreach (GridViewRow item in GRepuestos.Rows) {
                            if(obligatorio== GRepuestos.DataKeys[item.RowIndex].Values["referencia"].ToString()) {
                                ((CheckBox)item.FindControl("CR")).Checked=true;
                                break;
                            }
                        }
                    }
                }
            }
        }

        TPropiedades.Text = "";
        for (int i = 0; i < GRepuestos.Rows.Count; i++)
        {
            CheckBox check = (CheckBox)GRepuestos.Rows[i].FindControl("CR");
            if (check.Checked)
            {
                if (TPropiedades.Text.Length > 0)
                    TPropiedades.Text += ",";
                TPropiedades.Text += GRepuestos.DataKeys[i].Values["referencia"].ToString();
            }
        }
        ViewState["precioPendiente"] = Reparacion.RebuildPrecios((List<Reparacion>)ViewState["precioPendiente"], (List<Reparacion>)ViewState["partes"], TPropiedades.Text);
        LRepuestos.Text = GetRepuestosPendientes();
    }

    protected int? GetRepuestosDisponibles(object repuestoId) {
        /*if (SITVersion.DisableUNOE)
            return null;*/
        if (SITVersion.IsDebug)
            return null;
        using(CConectorMS conectorms= new CConectorMS())
            return UnoE.GetCantidad(conectorms, (string)ViewState["CurrentCAC"], repuestoId.ToString());
    }

    protected void GRepuestos_RowDataBound(object sender, GridViewRowEventArgs e) {
        if (e.Row.RowIndex != -1) {
            string[] valores = TPropiedades.Text.Split(',');
            for (int i = 0; i < valores.Length; i++)
            {
                if (GRepuestos.DataKeys[e.Row.RowIndex].Values["referencia"].ToString() == valores[i])
                {
                    CheckBox check = (CheckBox)e.Row.FindControl("CR");
                    check.Checked = true;
                }
            }
        }
    }

    protected void GR_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        List<Reparacion> reparacion = GetReparacion();
        Reparacion info = reparacion.Find(x => x.Id.ToString() == GR.DataKeys[e.RowIndex].Values["Id"].ToString());
        if (info == null)
            return;
        if (string.IsNullOrEmpty(info.IdTabla))
        {
            info.IdRepuesto =
                info.IdSintoma =
                info.IdReparacion = "";
            info.Autoriza = false;
        } else {
            if (!Usuario.GetInstance().CanDelete()) 
                return;
            info.Eliminado = true;
            reparacion.Add(new Reparacion(reparacion.Count));
        }
        UpdateReparacion(reparacion);
    }

    protected void CM_CheckedChanged(object sender, EventArgs e) {

        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text + "&corId=" + Request.QueryString["corId"] + "&m=" + (CM.Checked ? 1 : 0));
    }
    
    protected void CVFoto_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid=false;
        if (CVFoto.Attributes["nf"]== null)
            return;
        int fotos= Convert.ToInt32(CVFoto.Attributes["nf"]);
        if(Request.Files.Count>=fotos) {
            for (int i = 0; i < Request.Files.Count; i++ )
            {
                if (Request.Files[i].ContentLength == 0)
                    continue;
                if (Request.Files[i].ContentLength > MaxFileSize)
                    return;
                if (!Request.Files[i].FileName.StartsWith(ViewState["ods"].ToString()))
                    return;
                if (!Request.Files[i].FileName.ToLower().EndsWith(".jpg") 
                    && !Request.Files[i].FileName.ToLower().EndsWith(".jpeg")
                    && !Request.Files[i].FileName.ToLower().EndsWith(".pdf")
                    && !Request.Files[i].FileName.ToLower().EndsWith(".zip"))
                    return;
            }
            args.IsValid = true;
        }
    }

    protected void GEI_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        Query query= new Query("estado_ods");
        using (CConector conector = new CConector())
        {
            if (conector.QueryMod(query.GetDelete("id={0}", e.Keys["id"].ToString())) == -1) {
                LMensaje.Text = conector.LastError;
                return;
            }
            Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
        }
    }

    protected void BF_Click(object sender, EventArgs e)
    {
        string archivo = ((LinkButton)sender).CommandArgument;
        int posicion = RepairPhoto.GetPosition(archivo);

        List<string> archivos = S3Bucket.ListFiles(S3Bucket.CarpetaFotosReparacion + "/" + TODS.Text).OrderBy(x => RepairPhoto.GetPosition(x)).ToList();
        for (int i = posicion; i < archivos.Count; i++)
        {
            try
            {
                DeleteObjectRequest request = new DeleteObjectRequest
                {
                    BucketName = S3Bucket.BucketName,
                    Key = archivos[i]
                };
                S3Bucket.amazonS3Client.DeleteObject(request);
            }
            catch (Exception ex)
            {
                LMensaje.Text = "No se pudo eliminar el archivo: " + RepairPhoto.GetPhotoName(TODS.Text, i, Path.GetFileName(archivos[i]));
                return;
            }

            if (i == archivos.Count - 1)
                break;

            try
            {
                CopyObjectRequest copiar = new CopyObjectRequest()
                {
                    SourceBucket = S3Bucket.BucketName,
                    DestinationBucket = S3Bucket.BucketName,
                    SourceKey = archivos[i + 1],
                    DestinationKey = S3Bucket.CarpetaFotosReparacion + "/" + RepairPhoto.GetPhotoName(TODS.Text, i, Path.GetExtension(archivos[i + 1]))
                };
                CopyObjectResponse response = S3Bucket.amazonS3Client.CopyObject(copiar);
            }
            catch (Exception ex)
            {
                LMensaje.Text = "No se pudo renombrar el archivo: " + Path.GetFileName(archivos[i + 1]);
                return;
            }
        }

        RepairPhoto.ReloadRepairPhotos(TODS.Text, RFotos, PP, LF);
        ScriptManager.RegisterClientScriptBlock(UF, UF.GetType(), "reloadphotos", "$('img.lazy').lazyload({event : 'loadphotos'}).trigger('loadphotos');", true);
    }

    protected void BReclamacion_Click(object sender, EventArgs e)
    {
        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Query query = new Query("ods");
            string id = ViewState["ods"].ToString();
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            query["observacionesReclamacion"] = TReclamacion.Text.ToUpper().Trim();
            if (conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id))) == -1)
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            if (!PageState.SaveODS(conector, (string)ViewState["ods"], usuario.Id, PageState.TipoDigitacion.Reparacion, (byte[])ViewState["original"]))
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            conector.Commit();

            ((ing)Master).SetParametros("?ods=" + id);
            ((ing)Master).SetResultado("Orden de servicio " + id + " editada.");
        }
    }
}
