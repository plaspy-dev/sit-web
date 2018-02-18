using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Configuration;
using System.Text;
using System.Web.Routing;
using System.IO;
using SDG.EBUS.Motorola;
using SDG.EBUS.Samsung;
using Google.Apis.Storage.v1;
using Google.Apis.Storage.v1.Data;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Newtonsoft.Json;
using Alcatel;

public partial class sit_ingreso : System.Web.UI.Page
{
    public const int MaxFileSize = 1024 * 1024;

    protected void Page_Load(object sender, EventArgs e)
    {
        DWT.Start();
        if (!IsPostBack)
        {
            if (S3Bucket.DisableS3)
                PSubirImagenes.Visible = false;
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            SCAC.SelectCommand = SCAC.SelectCommand.Replace("@cacs", usuario["cac"]);
            if(usuario.CanUpdate() || usuario.GetCaCPrincipal()==Shared.CAC_ABIERTO)
                SCAC.SelectParameters["all"].DefaultValue = "1";
            Shared.FillDropDown(DCAC, Shared.Tipos.Sucursales, (usuario.CanUpdate() || usuario.GetCaCPrincipal() == Shared.CAC_ABIERTO).ToString(), usuario["cac"]);
            Shared.FillDropDown(DMotivo, Shared.Tipos.MotivoNoPrestamo);
            Shared.FillDropDown(DIncosistencias, Shared.Tipos.Inconsistencias);
            Shared.FillDropDown(DMemoria, Shared.Tipos.Memoria);
            Shared.FillDropDown(DServicio, Shared.Tipos.TipoServicio, "0");
            Shared.FillDropDown(DTipo, Shared.Tipos.TipoCliente);
            Shared.FillDropDown(DGarantia, Shared.Tipos.MotivoGarantia);
            Shared.FillDropDown(DSolicitud, Shared.Tipos.SolicitudReingreso);
            SRecibidoPor.SelectParameters["usuario"].DefaultValue = usuario.Id;
            CUsuario.FillDropDown(DRecibidoPor, CUsuario.Grupos.Digitadores, usuario.Id);

            PTicketClaro.Visible = usuario.CanUpdate() || usuario.GetGrupo()==(int)CUsuario.Grupos.BarraClaro;

#if DEBUG
            CVFoto.Visible=false;
#endif
            // Observaciones reparacion
            CVU.Visible=
            EU.Visible =
            RU.Visible =
            RTC.Visible = !usuario.CanUpdate();

            TODS.Focus();
            DTVEntrega.MaximunValue =
            DTVCompra.MaximunValue =
            DTVFecha.MaximunValue = DateTime.Now;
            DTVFecha.MinumunValue = DateTime.Now.AddDays(-1);
            DTVCompra.MinumunValue = DateTime.Now.AddYears(-2);

            TDocumento.MaxLength = Shared.GetMaxLength(Shared.GetConfiguracion("documento").szReservado);
            TSerialBateria.MaxLength = Shared.GetMaxLength(Shared.GetConfiguracion("bateria").szReservado);
            TTelefono.MaxLength = Shared.GetMaxLength(Shared.GetConfiguracion("telefono").szReservado);
            TMin.MaxLength = Shared.GetMaxLength(Shared.GetConfiguracion("celular").szReservado);

            RDocumento.ValidationExpression = JavaScriptUtil.GetRegularExpression(Shared.GetConfiguracion("documento").szReservado);
            RSerialBateria.ValidationExpression = JavaScriptUtil.GetRegularExpression(Shared.GetConfiguracion("bateria").szReservado);
            RTelefono.ValidationExpression = JavaScriptUtil.GetRegularExpression(Shared.GetConfiguracion("telefono").szReservado);
            RMIN.ValidationExpression = JavaScriptUtil.GetRegularExpression(Shared.GetConfiguracion("celular").szReservado);

            BAceptar.Enabled = usuario.CanInsert();

            TFecha.Text = Query.GetFromMySQLDate(DateTime.Now, true);

            Shared.FillCheckList(CCI, Shared.Tipos.CondicionIngreso);
            string excluyentes = "";
            string garantia = "";
            List<int> ids = new List<int>();

            for (int i = 0; i < CCI.Items.Count; i++)
            {
                string[] valor = CCI.Items[i].Value.Split('_');
                ids.Add(Convert.ToInt32(valor[0]));
                if ((Convert.ToInt32(valor[1]) & 1) == 1)
                {
                    if (excluyentes.Length != 0)
                        excluyentes += ",";
                    excluyentes += "#" + CCI.ClientID + "_" + i.ToString();
                }
                if ((Convert.ToInt32(valor[1]) & 2) == 2)
                {
                    if (garantia.Length != 0)
                        garantia += ",";
                    garantia += "#" + CCI.ClientID + "_" + i.ToString();
                }
            }
            JavaScriptUtil.RegisterScriptBlock(this, "garantia", "var excluyentes='" + excluyentes + "'; var garantia='" + garantia + "';");
            ids.Sort();
            for (int i = 0; i < CCI.Items.Count; i++)
            {
                for (int j = 0; j < ids.Count; j++)
                {
                    if (CCI.Items[i].Value.Split('_')[0] == ids[j].ToString())
                    {
                        CCI.Items[i].Value += "_" + Math.Pow(2, j);
                        break;
                    }
                }
            }

            string varinspeccion = "var inspeccion={};";
            foreach (Shared inspeccion in Shared.Get(Shared.Tipos.EstadoInspeccionFisica)) {
                if(inspeccion.parametro2!=null)
                    varinspeccion += string.Format("inspeccion[{0}]={1};", inspeccion.parametro1, inspeccion.parametro2);
            }
            JavaScriptUtil.RegisterScriptBlock(Page, "inspeccion", varinspeccion);

            string separator= string.Format("{0:x4}" , Shared.GetCountSeparator());
            ViewState["___c"] = separator;
            JavaScriptUtil.RegisterScriptBlock(Page, "___c", string.Format("___c=0x{0};", separator));

            // ClientScript.RegisterStartupScript(typeof(string), "inspeccion", varinspeccion, true);

            string direccionpartes = "var direccion=[];";
            foreach (Shared direccion in Shared.Get(Shared.Tipos.PartesDireccion)) 
                direccionpartes += string.Format("direccion.push('{0}');", direccion.Nombre.ToLower());
            JavaScriptUtil.RegisterScriptBlock(Page, "direccion", direccionpartes);

            Utilidades.SelectInDropDown(DCAC, usuario.GetCaCPrincipal());
            // DCAC.Enabled = usuario.CanUpdate() || usuario.GetCaCPrincipal() == Shared.CAC_ABIERTO;
            Utilidades.SelectInDropDown(DRecibidoPor, usuario.GetID());
            DRecibidoPor.Enabled = usuario.CanUpdate();

            DI.DataSourceID = "";
            DI.DataSource = Shared.Get(Shared.Tipos.InspeccionFisica).OrderBy(x => x.Descripcion);
            DI.DataBind();

            DAmdocsCase.DataBind();
            PAmdocs.Visible = DAmdocsCase.Items.Count > 1;

            DCasoClaro.DataBind();
            PCasoClaro.Visible = DCasoClaro.Items.Count > 1;

            Shared.FillCheckList(CP, Shared.Tipos.Problemas);

            if (!usuario.CanUpdate())
                JavaScriptUtil.RegisterScriptBlock(this, "canpaste", string.Format("$(function() {{ $('#{0},#{1}').bind('cut copy paste drop',function(e) {{e.preventDefault();return false;}}); }});", TUsuario.ClientID, TCentro.ClientID));
            else TUsuario.Attributes["iadm"] = "1";

            DWT.AddTime();

            using (CConector conector = new CConector())
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ods"]))
                {
                    if (!string.IsNullOrEmpty(Request.QueryString["modid"]))
                    {
                        UCAlerta.Visible = true;
                        UCAlerta.SetModificacion(conector, PageState.TipoDigitacion.Ingreso);
                        ((ing)(Page.Master)).SetODS(Request.QueryString["ods"]);
                        BAceptar.Enabled = false;
                    } else {

                        TablasH tablas = new TablasH();
                        Query query = new Query("ods");

                        query += "numero";
                        query += "datos";
                        query += "factura";
                        query += "valorf";
                        query += "observaciones";
                        query += "usuario";
                        query += "domicilio";
                        query += "motorolaWorkOrder";
                        query += "samsungTicket";
                        query += "sonyOrder";
                        query += "ticketClaro";
                        query += "observacionFinal";
                        query += "observacionUsuario";
                        query += "huawei_status";
                        query += "AlcatelCaseNumber";

                        MySqlDataReader reader = conector.Query(tablas.ParseQuery(query.GetSelect("numero=" + Query.GetValor(Request.QueryString["ods"])), Request.QueryString["ods"]));
                        if (reader != null && reader.Read())
                        {
                            DWT.AddTime();

                            if (S3Bucket.DisableS3)
                                PSubirImagenes.Visible = false;
                            else PSubirImagenes.Visible = usuario.CanUpdate();
                            CVFoto.Visible = !usuario.CanUpdate();
                            URF.Visible = true;
                            DTVCompra.Visible = false;
                            DTVFecha.Enabled = !usuario.CanUpdate();
                            REG.Visible = !usuario.CanUpdate();
                            BAceptar.Enabled = usuario.CanUpdate();
                            BEliminar.Visible = usuario.CanDelete();
                            UCCorreccion.Visible = usuario.CanUpdate();
                            PConfirmar.Visible = false;

                            TUsuario.Text = reader["observacionUsuario"].ToString();
                            TCentro.Text = reader["observacionFinal"].ToString();

                            ViewState["ods"] =
                                TODS.Text = reader["numero"].ToString();

                            UCNuevaCorreccion.ODS = TODS.Text;

                            TFactura.Text = reader["factura"].ToString();
                            try { TValor.Text = Convert.ToDouble(reader["valorf"]).ToString(CultureInfo.InvariantCulture); }
                            catch { }
                            TObservaciones.Text = reader["observaciones"].ToString();
                            DDomicilio.SelectedValue = reader["domicilio"].ToString();
                            TDocumento.Text = reader["usuario"].ToString();
                            TTicketClaro.Text = reader["ticketClaro"].ToString();
                            if (reader["motorolaWorkOrder"] != DBNull.Value)
                            {
                                HMotorola.Text = "Work Order Motorola " + reader["motorolaWorkOrder"].ToString();
                                HMotorola.NavigateUrl = "";
                            }
                            if (reader["samsungTicket"]!=DBNull.Value)
                                ViewState["samsungTicket"] = reader["samsungTicket"].ToString();
                            if (reader["sonyOrder"] != DBNull.Value)
                                ViewState["sonyOrder"] = reader["sonyOrder"].ToString();
                            int datos = Convert.ToInt32(reader["datos"]);
                            ViewState["claim_status"] = reader["huawei_status"].ToString();
                            if(reader["AlcatelCaseNumber"]!=DBNull.Value)
                                ViewState["AlcatelCaseNumber"] = reader["AlcatelCaseNumber"].ToString();

                            for (int i = 0; i < CCI.Items.Count; i++) {
                                int temp = Convert.ToInt32(CCI.Items[i].Value.Split('_')[2]);
                                if ((temp & datos) == temp)
                                    CCI.Items[i].Selected = true;
                            }

                            // verificamos la correccion
                            if (!string.IsNullOrEmpty(Request.QueryString["corId"])) 
                                UCorreccionTop.Visible = UCorreccionTop.SetCorreccion(conector, Request.QueryString["corId"], TODS.Text);

                            query = new Query("fechas");

                            query += "ingreso";
                            query += "salidafinal";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                TFecha.Text = Query.GetFromMySQLDate(reader["ingreso"], true);
                                TEntrega.Text = Query.GetFromMySQLDate(reader["salidafinal"], true);
                                // PSubirImagenes.Visible = 
                                BIngresoST.Visible = TEntrega.Text.Length == 0 || usuario.CanUpdate();
                                DTVFecha.Visible = false;
                            }

                            query = new Query("clienteods");

                            query["documento"] = "IF(fechas.ingreso+INTERVAL 1 YEAR>NOW(),documento, NULL)";
                            query["telefono"] = "IF(fechas.ingreso+INTERVAL 1 YEAR>NOW(),telefono, NULL)";
                            query["direccion"] = "IF(fechas.ingreso+INTERVAL 1 YEAR>NOW(),direccion, NULL)";
                            query["email"] = "IF(fechas.ingreso+INTERVAL 1 YEAR>NOW(),email, NULL)";
                            query += "clienteods.nombre";
                            query += "clienteods.tipo";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("clienteods.ods=" + Query.GetValor(TODS.Text), "LEFT JOIN fechas ON (fechas.id=clienteods.ods)"), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                TDocumento.Text = reader["documento"].ToString();
                                TTelefono.Text = reader["telefono"].ToString();
                                TDireccion.Text = reader["direccion"].ToString();
                                TEmail.Text = reader["email"].ToString();
                                TNombre.Text = reader["nombre"].ToString();
                                Utilidades.SelectInDropDown(DTipo, reader["tipo"], Shared.Get(reader["tipo"].ToString()).Nombre);
                            }

                            Shared cac=null;

                            query = new Query("empleados");

                            query += "sucursal";
                            query += "recibidopor";
                            query += "digitador";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                cac = Shared.Get(reader["sucursal"].ToString());
                                Utilidades.SelectInDropDown(DCAC, reader["sucursal"], cac.Nombre);
                                DCAC_SelectedIndexChanged(sender, e);
                                Utilidades.SelectInDropDown(DRecibidoPor, reader["recibidopor"], CUsuario.GetNombre(reader["recibidopor"].ToString()));
                                ViewState["digitador"] = reader["digitador"].ToString();

                                // Es barra
                                if (S3Bucket.DisableS3)
                                    PSubirImagenes.Visible = false;
                                else PSubirImagenes.Visible = usuario.CanUpdate() || (cac.parametro1 != null && TEntrega.Text.Length == 0);

                                UCNuevaCorreccion.Visible = usuario.CanInsert() && !usuario.CanUpdate() && (usuario.GetCaCPrincipal() == Shared.CAC_INTERNO || usuario.GetCaCPrincipal() == Shared.CAC_ABIERTO || usuario.GetCaCPrincipal() == reader["sucursal"].ToString());
                            }

                            query = new Query("telefono");

                            query += "modelo";
                            query += "esn";
                            query += "propiedades";
                            query += "numero";
                            query += "compra";
                            query += "color";
                            query += "prestamo_motivo";
                            query += "prestamo_imei";
                            query += "prestamo_modelo";
                            query += "servicio";
                            query += "contrasena";
                            query += "patron";
                            query += "garantia_motivo";
                            query += "solicitud";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                UCModelo.IdModelo = reader["modelo"].ToString();
                                OnModelo_TextChanged(sender, e);

                                TImei.Text = reader["esn"].ToString();
                                TImei_TextChanged(sender, e);
                                TPropiedades.Text = reader["propiedades"].ToString();
                                TMin.Text = reader["numero"].ToString();
                                TCompra.Text = Query.GetFromMySQLDate(reader["compra"]);
                                Utilidades.SelectInDropDown(DGarantia, reader["garantia_motivo"], Shared.Get(reader["garantia_motivo"].ToString()).Nombre);
                                Shared.FillDropDown(DColor, Shared.Tipos.Colores, UCModelo.IdModelo);
                                Utilidades.SelectInDropDown(DColor, reader["color"], Shared.Get(reader["color"].ToString()).Descripcion);
                                Utilidades.SelectInDropDown(DMotivo, reader["prestamo_motivo"], Shared.Get(reader["prestamo_motivo"].ToString()).Nombre);
                                Utilidades.SelectInDropDown(DServicio, reader["servicio"], Shared.Get(reader["servicio"].ToString()).Nombre);
                                DMotivo_SelectedIndexChanged(sender, e);
                                UCModeloP.IdModelo = reader["prestamo_modelo"].ToString();
                                OnModeloP_TextChanged(sender, e);
                                TIMEIP.Text = reader["prestamo_imei"].ToString();
                                TPatron.Text = reader["patron"].ToString();
                                TContrasena.Text = reader["contrasena"].ToString();
                                ViewState["motivo_prestamo"] = DMotivo.SelectedValue;
                                RReingreso.SelectedValue = reader["solicitud"].ToString() != "" ? "1" : "0";
                                Utilidades.SelectInDropDown(DSolicitud, reader["solicitud"], Shared.Get(reader["solicitud"].ToString()).Nombre);
                                if (!string.IsNullOrEmpty(TIMEIP.Text))
                                    UW.AddAlert(string.Format("<i class='fa fa-2x fa-mobile-phone'></i> Teléfono <b>{0}</b> de prestamo con <b>{1}</b>", UCModeloP.ModeloName, TIMEIP.Text));

                                if (HMotorola.NavigateUrl.Length!=0)
                                    HMotorola.NavigateUrl += "?ods=" + TODS.Text;
                                // HMotorola.Visible= usuario.CanAdmin() && Shared.Get(UCModelo.IdModelo).parametro1.ToString()==MotorolaUtil.IdMarcaMotorola;
                            }
                            DWT.AddTime();

                            query = new Query("descripcion");
                            query += "fisica";
                            query += "serial";
                            query += "problema";
                            query += "memoria";
                            query += "inconsistencia";
                            query += "observaciones";
                            query += "observacionesUsuario";
                            query += "PropiedadesEx";

                            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(TODS.Text)), TODS.Text));
                            if (reader != null && reader.Read())
                            {
                                string fisica = reader["fisica"].ToString();

                                for (int i = 0; i < fisica.Length && i < DI.Items.Count; i++)
                                {
                                    try { Utilidades.SelectInDropDown((DropDownList)DI.Items[i].FindControl("DI"), (int)fisica[Shared.GetInspeccionFisicaPos(DI.DataKeys[i])]); }
                                    catch { }
                                }
                                TSerialBateria.Text = reader["serial"].ToString();
                                int problema = Convert.ToInt32(reader["problema"]);
                                for (int i = 0; i < CP.Items.Count; i++)
                                {
                                    int temp = Convert.ToInt32(CP.Items[i].Value);
                                    if ((temp & problema) == temp)
                                        CP.Items[i].Selected = true;
                                }
                                Utilidades.SelectInDropDown(DMemoria, reader["memoria"], Shared.Get(reader["memoria"].ToString()).Nombre);
                                Utilidades.SelectInDropDown(DIncosistencias, reader["inconsistencia"], Shared.Get(reader["inconsistencia"].ToString()).Nombre);
                                string[] estado = reader["PropiedadesEx"].ToString().Split('?');
                                Utilidades.SelectInDropDown(DEstado, estado[0], Shared.Get(estado[0]).Nombre);
                                ViewState["estado"] = DEstado.SelectedValue;
                                TInconsistencias.Text = reader["observaciones"].ToString();
                                TComentarios.Text = reader["observacionesUsuario"].ToString();
                                if (estado.Length > 1)
                                    TPEF.Text = estado[1];
                                DEstado_SelectedIndexChanged(sender, e);
                            }
                            DWT.AddTime();

                            PAmdocs.Visible = usuario.CanUpdate() && DAmdocsCase.Items.Count > 1;
                            query = new Query("amdocs_case");

                            query += "id";
                            query += "creacion";
                            query += "apellido";
                            query += "nombre";

                            reader = conector.Query(query.GetSelect("ods=" + Query.GetValor(TODS.Text)));
                            if (reader != null && reader.Read())
                            {
                                ListItem item = new ListItem(reader["id"].ToString()
                                    + "-"
                                    + reader["nombre"].ToString()
                                    + " "
                                    + reader["apellido"].ToString()
                                    + ". "
                                    + reader["creacion"].ToString()
                                    , reader["id"].ToString());
                                item.Selected = true;
                                DAmdocsCase.Items.Add(item);
                                PAmdocs.Visible = true;
                                ViewState["amdocsID"] = reader["id"].ToString();
                            }
                            DWT.AddTime();

                            query = new Query("partes");

                            query += "csintoma";
                            query += "creparacion";
                            query += "cfalla";

                            reader= conector.Query(query.GetSelect("ods={0} ORDER BY id LIMIT 1", null, Query.GetValor(TODS.Text)));
                            if (reader != null && reader.Read()) {

                                string defaultValue = null;
                                if (reader["csintoma"] != DBNull.Value)
                                {
                                    Shared info = Shared.Get(reader["csintoma"].ToString());
                                    defaultValue = info.Nombre + " - " + info.Descripcion;
                                }
                                Utilidades.SelectInDropDown(DS, reader["csintoma"], defaultValue);

                                if (reader["creparacion"] != DBNull.Value)
                                {
                                    Shared info = Shared.Get(reader["creparacion"].ToString());
                                    defaultValue = info.Nombre + " - " + info.Descripcion;
                                }
                                Utilidades.SelectInDropDown(DR, reader["creparacion"], defaultValue);

                                if (reader["cfalla"] != DBNull.Value)
                                {
                                    Shared info = Shared.Get(reader["cfalla"].ToString());
                                    defaultValue = info.Nombre + " - " + info.Descripcion;
                                }
                                Utilidades.SelectInDropDown(DF, reader["cfalla"], defaultValue);
                            }


                            // actualizamos el caso de amdocs
                            query = new Query("consultor");

                            query += "id";
                            query["nombre"] = "CONCAT('[', RIGHT(id, 2), '] - ', documento,' - ',IFNULL(nombres,''),' ',IFNULL(apellidos,''),'. (',creacion, ')')";
                            query += "prestamo";

                            PCasoClaro.Visible = false;
                            reader = conector.Query(query.GetSelect("ods={0}", null, Query.GetValor(TODS.Text)));
                            if (reader != null && reader.Read())
                            {
                                PCasoClaro.Visible = true;
                                ListItem item = new ListItem(reader["nombre"].ToString(), reader["id"].ToString());
                                item.Selected = true;
                                DCasoClaro.Items.Add(item);
                                HCasoClaro.Visible = usuario.GetPermisosRaiz("~/sit/consultor.aspx") > 0;
                                HCasoClaro.NavigateUrl += "/" + reader["id"].ToString();
                                LPrestamo.Text = Shared.Get(reader["prestamo"].ToString()).Nombre;

                                if (S3Bucket.GetMetaData(S3Bucket.CarpetaCasosClaro + "/" + DCasoClaro.SelectedValue + ".jpg") != null)
                                {
                                    HArchivo.NavigateUrl = "~/Imagen/Casos/" + DCasoClaro.SelectedValue + ".jpg";
                                    HArchivo.Visible = true;
                                }
                                ViewState["casoClaro"] = reader["id"].ToString();
                            }
                            DWT.AddTime();

                            if (!usuario.CanUpdate())
                            {
                                Shared.DisableAllControls(Page.Master.FindControl("c").Controls, TODS, UCNuevaCorreccion, RFotos);
                                TODS.ReadOnly = false;
                                TODS.CssClass = TODS.CssClass.Replace(" dis", "");
                                if (cac.parametro1 != null) { // es una reparacion express
                                    if (TEntrega.Text.Length == 0)
                                    {
                                        TEntrega.ReadOnly = false;
                                        TEntrega.CssClass = TEntrega.CssClass.Replace(" dis", "");
                                        if (DEstado.SelectedValue == "")
                                        {
                                            DEstado.Enabled = true;
                                            if (DS.SelectedValue == "")
                                            {
                                                DR.Enabled =
                                                DF.Enabled =
                                                DS.Enabled = true;
                                            }
                                            TPEF.ReadOnly=
                                            TCU.ReadOnly =
                                            TCentro.ReadOnly =
                                            TUsuario.ReadOnly = false;
                                            TCentro.Enabled =
                                            TUsuario.Enabled = true;
                                            TPEF.CssClass = TPEF.CssClass.Replace(" dis", "");
                                            TUsuario.CssClass= TUsuario.CssClass.Replace(" dis", "");
                                            TCentro.CssClass = TCentro.CssClass.Replace(" dis", "");
                                        }
                                        BAceptar.Enabled = usuario.CanInsert();
                                    }
                                }
                            }

                            if (usuario.CanInsert() && !usuario.CanUpdate() && DMotivo.SelectedValue != "")
                            {
                                DMotivo.Enabled = true;
                                TIMEIP.ReadOnly = false;
                                BAceptar.Enabled = true;
                                UCModeloP.ReadOnly = false;
                                UCModeloP.CssClass = UCModeloP.CssClass.Replace(" dis", "");
                                TIMEIP.CssClass = TIMEIP.CssClass.Replace(" dis", "");
                            }

                            try
                            {
                                if (usuario["archivo"] == "1")
                                {
                                    query = new Query("digitalizacion");

                                    query["archivo"] = "GROUP_CONCAT(archivo)";

                                    string archivos= conector.QueryString(query.GetSelect("ods="+ Query.GetValor(TODS.Text)));
                                    if (!string.IsNullOrEmpty(archivos)) {
                                        string[] files = archivos.Split(',');

                                        if (files.Length == 1)
                                        {
                                            MenuItem item = new MenuItem(files[0]);
                                            item.NavigateUrl = "~/ODS/Archivo/" + HttpUtility.UrlEncode(files[0]);
                                            MArchivos.Items.Add(item);
                                        }
                                        else {
                                            MenuItem padre = new MenuItem(files.Length + " Archivos");
                                            padre.NavigateUrl = "javascript:void(0);";
                                            MArchivos.Items.Add(padre);

                                            foreach (string file in files)
                                            {
                                                MenuItem item = new MenuItem(file);
                                                item.NavigateUrl = "~/ODS/Archivo/" + HttpUtility.UrlEncode(file);
                                                padre.ChildItems.Add(item);
                                            }
                                        }
                                        MArchivos.Visible = true;
                                    }

                                    /*ObjectsResource.ListRequest list = new ObjectsResource.ListRequest(GoogleBucket.storageService, GoogleBucket.BucketName);
                                    list.Prefix = GoogleBucket.PrefixDigitalizacion + TODS.Text;

                                    Objects files = list.Execute();
                                    if (files.Items != null && files.Items.Count > 0)
                                    {
                                        if (files.Items.Count == 1)
                                        {
                                            MenuItem item = new MenuItem(files.Items[0].Name.Replace(GoogleBucket.PrefixDigitalizacion, ""));
                                            item.NavigateUrl = "~/ODS/Archivo/" + HttpUtility.UrlEncode(files.Items[0].Name.Replace(GoogleBucket.PrefixDigitalizacion,""));
                                            MArchivos.Items.Add(item);
                                        } else {
                                            MenuItem padre = new MenuItem(files.Items.Count + " Archivos");
                                            padre.NavigateUrl = "javascript:void();";
                                            MArchivos.Items.Add(padre);

                                            foreach (Google.Apis.Storage.v1.Data.Object obj in files.Items)
                                            {
                                                MenuItem item = new MenuItem(obj.Name.Replace(GoogleBucket.PrefixDigitalizacion, ""));
                                                item.NavigateUrl = "~/ODS/Archivo/" + HttpUtility.UrlEncode(obj.Name.Replace(GoogleBucket.PrefixDigitalizacion, ""));
                                                padre.ChildItems.Add(item);
                                            }
                                        }
                                        MArchivos.Visible = true;
                                    }*/
                                }
                            }
                            catch { }

                            ((ing)Master).SetODS(TODS.Text, PReparacion.Visible);
                            DWT.AddTime();
                            RepairPhoto.ReloadIngressPhotos(TODS.Text, RFotos, PP, LF);
                            ScriptManager.RegisterClientScriptBlock(URF, URF.GetType(), "rFotos", "rFotos=" + RFotos.Items.Count + ";", true);
                            DWT.AddTime();
                            ViewState["original"] = Serializar.Compress(UTF8Encoding.UTF8.GetBytes(PageState.SaveState(Controls, "")));
                        }
                    }
                }
                if (TODS.Text.Length == 0)
                {
                    TODS.Text = conector.QueryString("SELECT MAX(numero)+1 FROM ods");
                    DCAC_SelectedIndexChanged(sender, e);
                    OnModelo_TextChanged(sender, e);

                    // verificamos que no tenga una impresion pendiente
                    if (!string.IsNullOrEmpty(Request.QueryString["odsp"]))
                    {
                        string cacprint = "";
                        if (Request.QueryString["cac"]=="1")
                            cacprint = "var cacprint=true;";
                        if (Request.QueryString["m"] == "1" && !string.IsNullOrEmpty(MotorolaUtil.MotorolaCreateURL))
                            cacprint += string.Format("var motorolaURL='{0}'", ResolveClientUrl(HMotorola.NavigateUrl + "?ods=" + Request.QueryString["odsp"]));
                        string urlprint = ResolveClientUrl("~/ODS/Imprimir/" + Request.QueryString["odsp"]);
                        if (Request.QueryString["e"] == "1")
                            urlprint += "?e=1";
                        ClientScript.RegisterStartupScript(typeof(string), "urlprint", "var urlprint='" + urlprint + "';" + cacprint, true);
                    }
                }
            }
        }
        JavaScriptUtil.RegisterStartUpBlock(this);

        DWT.Stop();
    }

    protected void DCAC_SelectedIndexChanged(object sender, EventArgs e)
    {
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        Shared cac = Shared.Get(DCAC.SelectedValue);

        LCiudad.Text = cac.Descripcion;
        bool regional = string.IsNullOrEmpty(cac.szReservado) || cac.szReservado.ToLower().StartsWith("r");
        bool barra = cac.parametro1 != null;
        POIngreso.Visible= 
        POReparacion.Visible = barra;
        PInconsistencias.Visible = regional && !barra;
        PDomicilio.Visible =
        PPrestamo.Visible = !regional && !barra;

        PIF.Visible =
        DI.Visible = !barra;
        // PRegistroFotografico.Visible = 
        // PSubirImagenes.Visible = (string.IsNullOrEmpty((string)ViewState["ods"]) || usuario.CanUpdate()) && !barra;

        PRB.Visible= 
        PReparacion.Visible = barra;
        LIF.Text = barra ? "Reparación" : "Inspección física";

        SServicio.SelectParameters["barra"].DefaultValue = barra ? "1" : "0";
        DServicio.Items.Clear();
        Shared.FillDropDown(DServicio, Shared.Tipos.TipoServicio, barra ? "1" : "0");
    }

    protected void DMotivo_SelectedIndexChanged(object sender, EventArgs e) {
        PPrestamoM.Visible = DMotivo.SelectedValue == "";
        OnModeloP_TextChanged(sender, e);
    }

    protected void OnModeloP_TextChanged(object sender, EventArgs e)
    {
        if (UCModeloP.IdModelo == "")
        {
            TIMEIP.Text = "";
            LMarcaP.Text = "";
            return;
        }

        Shared modelo = Shared.Get(UCModeloP.IdModelo);
        Shared marca = Shared.Get(modelo.parametro1.ToString());

        LMarcaP.Text = "- " + marca.Nombre + " (" + modelo.Descripcion + ")";

        string[] parametros = marca.Descripcion.Split('?');

        RIMEIP.ValidationExpression = "^" + parametros[0] + "$";

        // List<string> mascaras = new List<string>();
        // string imei = JavaScriptUtil.ReplaceMask(parametros[0], ref mascaras);

        JavaScriptUtil.RegisterScriptBlock(UP, "imeip", "$(function() { " + JavaScriptUtil.GetJavaScriptInputMask(TIMEIP, parametros[0], false) + " });");
    }

    protected void OnModelo_TextChanged(object sender, EventArgs e) {

        HMarca.Value = "";
        if (UCModelo.IdModelo == "")            
            return;

        Shared modelo = Shared.Get(UCModelo.IdModelo);
        Shared marca= Shared.Get(modelo.parametro1.ToString());
        HMarca.Value = marca.Id;
        RF.Visible=
        DF.Visible= Shared.Get(Shared.Tipos.CodigoFalla).Where(x => x.parametro1 == modelo.parametro1).ToList().Count > 0;

        PFactura.Visible = (marca.parametro1&1) == 1;
        if (!PFactura.Visible)
            TFactura.Text = TValor.Text = "";
        LMarca.Text = "Teléfono - " + marca.Nombre + " (" + modelo.Descripcion + ")";

        Shared.FillDropDown(DColor, Shared.Tipos.Colores, UCModelo.IdModelo);
        RColor.Enabled= DColor.Enabled = DColor.Items.Count > 1;
        
        string []parametros= marca.Descripcion.Split('?');

        RIMEI.ValidationExpression = "^" + parametros[0] + "$";
        RPropiedades.ValidationExpression = "^" + marca.szReservado + "$";
        RFacturaFormato.ValidationExpression = "^" + Shared.GetConfiguracion("formatofactura").szReservado + "$";

        List<string> mascaras = new List<string>();
        /*string imei = JavaScriptUtil.ReplaceMask(parametros[0], ref mascaras);
        string factura = JavaScriptUtil.ReplaceMask(Shared.GetConfiguracion("formatofactura").szReservado, ref mascaras);
        string propiedades = JavaScriptUtil.ReplaceMask(marca.szReservado, ref mascaras);

        string extension = "";
        for (int i = 0; i < mascaras.Count; i++)
        {
            if (extension.Length != 0)
                extension += ",";
            extension += "'" + Convert.ToChar(i + 97).ToString() + "': { validator: '" + mascaras[i] + "', cardinality: 1, casing: 'upper' } ";
        }

        if (extension.Length > 0)
            extension = "Inputmask.extendDefinitions({ " + extension + " });";*/

        // almacenamos la mascara temporalmente
        JavaScriptUtil.RegisterScriptBlock(UIMEI, "imei", "function maskIMEI() {" + JavaScriptUtil.GetJavaScriptInputMask(TImei, parametros[0], false) + "};");
        JavaScriptUtil.RegisterScriptBlock(PFactura, "factura", "function maskFactura() { " + JavaScriptUtil.GetJavaScriptInputMask(TFactura, Shared.GetConfiguracion("formatofactura").szReservado, true) + " };");
        
        CConfirmar.Visible=
        RConfirmar.Visible=
        RePropiedades.Enabled = TPropiedades.Enabled = !string.IsNullOrEmpty(marca.szReservado.Trim());
        if (TPropiedades.Enabled)
        {
            JavaScriptUtil.RegisterScriptBlock(UA, "prop", "function maskProp() { " + JavaScriptUtil.GetJavaScriptInputMask(TPropiedades, marca.szReservado, false) + JavaScriptUtil.GetJavaScriptInputMask(TConfirmar, marca.szReservado, false) + " };");
        } else {
            JavaScriptUtil.RegisterScriptBlock(UA, "prop", "function maskProp() {}");
            TPropiedades.Text = "";
        }
    }
    
    public void UpdateValidators()
    {
        // actualizamos el estado de la fecha de compra.
        DTVEntrega.MaximunValue =
        DTVCompra.MaximunValue = 
        DTVFecha.MaximunValue = DateTime.Now;

        RU.Enabled =
        CVU.Enabled=
        EU.Enabled = 
        RSintoma.Enabled = DEstado.SelectedValue != "";
        RR.Enabled =
        RF.Enabled = DS.SelectedValue != "";

        try { DTVEntrega.MinumunValue = Convert.ToDateTime(TFecha.Text); } catch { }

        RCompra.Enabled = false;
        RFactura.Enabled = false;
        for (int i = 0; i < CCI.Items.Count; i++)
        {
            if (CCI.Items[i].Selected)
            {
                if (CCI.Items[i].Text.ToLower().IndexOf("fuera") != -1) // buscamos los fuera de garantia.
                {
                    RFactura.Enabled = true;
                }
                string[] valor = CCI.Items[i].Value.Split('_');
                if ((Convert.ToInt32(valor[1]) & 2) == 2)
                {
                    RCompra.Enabled = true;
                }
            }
        }
        REG.Enabled = false;
        if (RCompra.Enabled) {
            try {
                DateTime compra= Convert.ToDateTime(TCompra.Text);
                REG.Enabled= DateTime.Now.AddYears(-1).Date > compra;
            } catch { }
        } else {
            TCompra.Text = "";
        }
        RValor.Enabled = TFactura.Text.Length > 0;
        if (!PFactura.Visible)
            TFactura.Text = TValor.Text= "";

        // bateria
        RBateria.Enabled = false;
        RMemoria.Enabled = false;
        for (int i = 0; i < DI.Items.Count; i++)
        {
            Label label = (Label)DI.Items[i].FindControl("LV");
            if (label.Text.ToLower() == "batería") {  // serial bateria
                DropDownList drop = (DropDownList)DI.Items[i].FindControl("DI");
                RBateria.Enabled= drop.SelectedItem.Text.ToLower() != "no";
            } else if (label.Text.ToLower() == "memory card") {  // memoria
                DropDownList drop = (DropDownList)DI.Items[i].FindControl("DI");
                RMemoria.Enabled = drop.SelectedItem.Text.ToLower() != "no";
            } 
        }
        if (!RBateria.Enabled)
            TSerialBateria.Text = "";
        if (!RMemoria.Enabled)
            DMemoria.SelectedValue = "";

        if (!PInconsistencias.Visible)
        {
            TInconsistencias.Text = 
                DIncosistencias.SelectedValue = "";
        }

        RE.Enabled = TEntrega.Text.Length>0;
        RSol.Enabled = RReingreso.SelectedValue == "1";
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        TUsuario.Text = TUsuario.Text.Trim();

        UpdateValidators();
        Validate("");

        if (!IsValid) 
            return;
        if (!UCCorreccion.IsValid()) {
            LMensaje.Text = "Por favor seleccione un tipo de correción.";
            return;
        }
#if DEBUG
        // return;
#endif

        // validamos primero el imei que se encuentre en la lista
        List<Shared> imeis = Shared.Get(Shared.Tipos.Imeis).Where(x => x.parametro1.ToString() == UCModelo.IdModelo).ToList();
        if(imeis.Count>0) {
            bool coincide = false;
            foreach (Shared imei in imeis)
            {
                Regex regex = new Regex("^IMEI:" + imei.Nombre.Replace("*", ".*") + "$", RegexOptions.IgnoreCase);
                if (regex.IsMatch(TImei.Text))
                {
                    coincide = true;
                    break;
                }
            }
            if (!coincide) {
                LMensaje.Text = "Por favor ingrese un IMEI para el modelo valido.";
                TImei.Focus();
                return;
            }
        }

        using (CConector conector = new CConector())
        {
            // verificamos que no se encuentre en servicio tecnico
            MySqlDataReader reader = conector.Query("(SELECT telefono.id,fechas.ingreso"
                                        // + ",IF((cac.szReservado IS NOT NULL AND fechas.salidafinal IS NULL) OR (cac.szReservado IS NULL AND movimiento.llegadaf IS NULL), NULL, 1) AS salida"
                                        + ",IF(fechas.salidafinal IS NOT NULL OR (cac.szReservado IS NULL AND movimiento.llegadaf IS NOT NULL), 1, NULL) AS salida"
                                        + " FROM telefono LEFT JOIN fechas ON (fechas.id=telefono.id)"
                                        + " LEFT JOIN empleados ON (empleados.id=fechas.id)"
                                        + " LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)"
                                        + " LEFT JOIN movimiento ON (movimiento.id=fechas.id)"
                                        + "  WHERE telefono.esn=" + Query.GetValor(TImei.Text) + ")");

            MenuItem padre = new MenuItem("", null, null, "javascript:void()");

            if (string.IsNullOrEmpty((string)ViewState["ods"]))
            {
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        MenuItem item = new MenuItem(reader["id"].ToString() + " " + Query.GetFromMySQLDate(reader["ingreso"]));
                        item.Target = "_blank";
                        item.NavigateUrl = Request.Url.AbsolutePath + "?ods=" + reader["id"].ToString();
                        padre.ChildItems.Add(item);
                        if (reader["salida"] == DBNull.Value)
                        { // no ha salido del laboratorio

                            ViewState["enlaboratorio"] = reader["id"].ToString();
                            ScriptManager.RegisterClientScriptBlock(UIMEI, typeof(string), "enlaboratorio", "alert('Este teléfono se encuentra actualmente en servicio técnico. ODS " + ViewState["enlaboratorio"].ToString() + "');", true);
                        }
                    }
                }
            }

            if (ViewState["enlaboratorio"] != null)
            {
                LMensaje.Text = "Este teléfono se encuentra actualmente en servicio técnico. ODS " + ViewState["enlaboratorio"].ToString();

                // llenamos los telefonos pendientes
                padre.Text = padre.ChildItems.Count + " Ingreso";
                if (padre.ChildItems.Count != 1)
                    padre.Text += "s";
                MReingresos.Visible = padre.ChildItems.Count > 0;
                if (padre.ChildItems.Count != 0)
                {
                    MReingresos.Items.Clear();
                    MReingresos.Items.Add(padre);
                }

                return;
            }

            Shared modelo = Shared.Get(UCModelo.IdModelo);

            if (ViewState["alcatelcaseimei"] != null) 
            {
                if(modelo.parametro1 != null && modelo.parametro1.ToString() != Alcatel.AlcatelUtils.AlcatelBrandId) {
                    LMensaje.Text = "Este tipo de casos solo pueden ser usados por la marca Alcatel";
                    return;
                }
#if DEBUG
#else
                /*if ((string)ViewState["alcatelcaseimei"] != Shared.ExtractIMEI(TImei.Text)) {
                    LMensaje.Text = string.Format("Este caso solo puede ser creado con el IMEI {0}", (string)ViewState["alcatelcaseimei"]);
                    return;
                }*/
#endif
            }

            conector.StartTransaction();

            string id= (string)ViewState["ods"];
            Query query = new Query("ods");
            CUsuario usuario= (CUsuario)CUsuario.GetInstance();
            bool imprimir = string.IsNullOrEmpty(id);

            if (usuario.CanInsert() && !usuario.CanUpdate() && !string.IsNullOrEmpty(id)) // solo modificamos el prestamo o la reparacion express
            {
                if (!PReparacion.Visible)
                {
                    string ods = (string)ViewState["ods"];
                    query = new Query("telefono");

                    query["prestamo_motivo"] = PPrestamo.Visible ? DMotivo.SelectedValue : "";
                    query["prestamo_imei"] = (PPrestamo.Visible && PPrestamoM.Visible) ? TIMEIP.Text : "";
                    query["prestamo_modelo"] = (PPrestamo.Visible && PPrestamoM.Visible) ? UCModeloP.IdModelo : "";
                    if (ViewState["motivo_prestamo"].ToString() != DMotivo.SelectedValue) // cambiamos la fecha prestamo
                        query["prestamo_fecha"] = (PPrestamo.Visible && PPrestamoM.Visible) ? "SYSDATE()" : "";

                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(ods))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }

                    query = new Query("fechas");

                    query["digitacion"] = "SYSDATE()";
                    query["lastAccess"] = "SYSDATE()";
                    if (DI.Enabled)
                    {
                        query["salidaFinal"] = "";
                        query["reparacion"] = "";
                    }

                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(ods))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }

                    query = new Query("empleados");

                    query["digitador"] = usuario.GetID();
                    if (DI.Enabled) {
                        query["sucursal"] = DCAC.SelectedValue;
                        query["entregadopor"] = "";
                    }

                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(ods))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }

                    if (DI.Enabled)
                    {
                        query = new Query("descripcion");
                        StringBuilder fisica = new StringBuilder("".PadLeft(DI.Items.Count, (char)0)); // una cadena vacia con todo
                        for (int i = 0; i < DI.Items.Count; i++)
                        {
                            DropDownList drop = (DropDownList)DI.Items[i].FindControl("DI");
                            try { fisica[Shared.GetInspeccionFisicaPos(DI.DataKeys[i])] = (char)Convert.ToInt32(drop.SelectedValue); }
                            catch { }
                        }
                        query["fisica"] = fisica.ToString();
                        query["serial"] = TSerialBateria.Text;
                        query["memoria"] = DMemoria.SelectedValue;

                        if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(ods))) == -1)
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }

                    if (!PageState.SaveODS(conector, ods, usuario.Id, PageState.TipoDigitacion.Ingreso, (byte[])ViewState["original"]))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
            } else {
                query["factura"] = TFactura.Text;
                query["valorf"] = TValor.Text.Replace("$", "").Replace(",", "");
                query["observaciones"] = TObservaciones.Text.ToUpper();
                query["usuario"] = TDocumento.Text;
                query["domicilio"] = DDomicilio.SelectedValue;
                query["ticketClaro"] = TTicketClaro.Text;

                if (POReparacion.Visible) {
                    query["observacionFinal"] = TCentro.Text.ToUpper().Trim();
                    query["observacionUsuario"] = TUsuario.Text.ToUpper().Trim();
                }

                int datos = 0;

                for (int i = 0; i < CCI.Items.Count; i++)
                {
                    if (CCI.Items[i].Selected)
                    {
                        datos += Convert.ToInt32(CCI.Items[i].Value.Split('_')[2]);
                    }
                }
                query["datos"] = datos.ToString();

                if (string.IsNullOrEmpty(id))
                {
                    int res = conector.QueryMod(query.GetInsert(), true);
                    if (res == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                    id = res.ToString();
                } else {
                    if (conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                query = new Query("fechas");

                query["ingreso"] = Query.GetMySQLDateFormat(TFecha.Text, true);
                query["digitacion"] = "SYSDATE()";
                query["lastAccess"] = "SYSDATE()";

                if (string.IsNullOrEmpty((string)ViewState["ods"]))
                {
                    query["id"] = id;
                    if (conector.QueryMod(query.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
                else
                {
                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor((string)ViewState["ods"]))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                Query tablausuario = new Query("usuario");
                query = new Query("clienteods");

                query["documento"] = TDocumento.Text;
                tablausuario["telefono"] = query["telefono"] = TTelefono.Text.ToUpper();
                tablausuario["direccion"] = query["direccion"] = TDireccion.Text.ToUpper();
                tablausuario["email"] = query["email"] = TEmail.Text.ToUpper();
                tablausuario["nombre"] = query["nombre"] = TNombre.Text.ToUpper();
                tablausuario["tipo"] = query["tipo"] = DTipo.SelectedValue;

                if (string.IsNullOrEmpty((string)ViewState["ods"]))
                {
                    query["ods"] = id;
                    if (conector.QueryMod(query.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                } else {
                    if (conector.QueryMod(query.GetUpdate("ods=" + Query.GetValor((string)ViewState["ods"]))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                // agregamos al usuario a la tabla temporal de usuarios. 
                if (conector.QueryString("SELECT 1 FROM usuario WHERE NoDocumento=" + Query.GetValor(TDocumento.Text)).Length == 0)
                {
                    tablausuario["NoDocumento"] = TDocumento.Text;
                    if (conector.QueryMod(tablausuario.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
                else
                {
                    if (conector.QueryMod(tablausuario.GetUpdate("NoDocumento=" + Query.GetValor(TDocumento.Text))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                query = new Query("empleados");

                query["sucursal"] = DCAC.SelectedValue;
                query["recibidopor"] = DRecibidoPor.SelectedValue;
                query["digitador"] = usuario.GetID();

                if (string.IsNullOrEmpty((string)ViewState["ods"]))
                {
                    query["id"] = id;
                    if (conector.QueryMod(query.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
                else
                {
                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor((string)ViewState["ods"]))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                query = new Query("telefono");
                query["modelo"] = UCModelo.IdModelo;
                query["esn"] = TImei.Text;
                query["propiedades"] = TPropiedades.Text;
                query["numero"] = TMin.Text;
                query["compra"] = Query.GetMySQLDateFormat(TCompra.Text);
                query["garantia_motivo"] = REG.Enabled ? DGarantia.SelectedValue : "";
                query["color"] = DColor.SelectedValue;
                query["prestamo_motivo"] = PPrestamo.Visible ? DMotivo.SelectedValue : "";
                query["prestamo_imei"] = (PPrestamo.Visible && PPrestamoM.Visible) ? TIMEIP.Text : "";
                query["prestamo_modelo"] = (PPrestamo.Visible && PPrestamoM.Visible) ? UCModeloP.IdModelo : "";
                query["servicio"] = DServicio.SelectedValue;
                query["patron"] = TPatron.Text;
                query["contrasena"] = TContrasena.Text;
                if(PTicketClaro.Visible)
                    query["solicitud"] = RReingreso.SelectedValue == "1" ? DSolicitud.SelectedValue : null;

                if (string.IsNullOrEmpty((string)ViewState["ods"]))
                {
                    query["id"] = id;
                    if (conector.QueryMod(query.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
                else
                {
                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor((string)ViewState["ods"]))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                query = new Query("descripcion");
                StringBuilder fisica = new StringBuilder("".PadLeft(DI.Items.Count, (char)0)); // una cadena vacia con todo
                for (int i = 0; i < DI.Items.Count; i++)
                {
                    DropDownList drop = (DropDownList)DI.Items[i].FindControl("DI");
                    try { fisica[Shared.GetInspeccionFisicaPos(DI.DataKeys[i])] = (char)Convert.ToInt32(drop.SelectedValue); }
                    catch { }
                }

                int problema = 0;
                for (int i = 0; i < CP.Items.Count; i++)
                {
                    if (CP.Items[i].Selected)
                        problema += Convert.ToInt32(CP.Items[i].Value);
                }

                query["fisica"] = fisica.ToString();
                query["serial"] = TSerialBateria.Text;
                query["problema"] = problema.ToString();
                query["memoria"] = DMemoria.SelectedValue;
                query["inconsistencia"] = DIncosistencias.SelectedValue;
                query["observaciones"] = TInconsistencias.Text.ToUpper();
                query["observacionesUsuario"] = TComentarios.Text.ToUpper();

                if (string.IsNullOrEmpty((string)ViewState["ods"]))
                {
                    query["id"] = id;
                    if (conector.QueryMod(query.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
                else
                {
                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor((string)ViewState["ods"]))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }
                if (TComentarios.Text.Length > 0 && TComentarios.Text.Length<255) {
                    query = new Query("observaciones");
                    query["observaciones"] = TComentarios.Text.Trim().ToUpper();
                    query["count"] = TComentarios.Text.Trim().ToUpper().Length;

                    if (conector.QueryMod(query.GetInsert(true)) == -1) {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                if (!PageState.SaveODS(conector, (string)ViewState["ods"], usuario.Id, PageState.TipoDigitacion.Ingreso, (byte[])ViewState["original"]))
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }

                // Guardamos la correccion
                if (!UCorreccionTop.UpdateCorreccion(conector)) {
                    LMensaje.Text = conector.LastError;
                    return;
                }

                if (DCasoClaro.SelectedValue != "") {

                    if (string.IsNullOrEmpty((string)ViewState["ods"])) {   // el caso en claro solo se actualiza cuando es un ingreso nuevo
                        
                        query = new Query("consultor");
                        query["ods"] = id;
                        if (conector.QueryMod(query.GetUpdate("id={0}", Query.GetValor(DCasoClaro.SelectedValue))) == -1)
                        {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                }

                if (DAmdocsCase.SelectedValue == "") { // buscamos el caso automaticamente para amdocs
                    string idAmdocs= AmdocsHelpers.GetCase(TImei.Text, TMin.Text);
                    Utilidades.SelectInDropDown(DAmdocsCase, idAmdocs, idAmdocs + "-" + TNombre.Text);
                }

                // Amdocs disabled
                if (DAmdocsCase.SelectedValue != "")
                {
                    query = new Query("amdocs_case");

                    query["ods"] = id;

                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(DAmdocsCase.SelectedValue))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }

                    if (!string.IsNullOrEmpty(Alcatel.AlcatelUtils.EndPoint) && modelo.parametro1 != null && modelo.parametro1.ToString() == Alcatel.AlcatelUtils.AlcatelBrandId /*&& ViewState["alcatelcaseimei"] !=null && ViewState["AlcatelCaseNumber"]==null*/)
                    {
                        string caseId= DAmdocsCase.SelectedValue;
                        if (caseId.StartsWith(AlcatelUtils.AdvanceExchangePrefix))
                        {
                            Query qods = new Query("ods");
                            qods["AlcatelCaseNumber"] = caseId;

                            if (conector.QueryMod(qods.GetUpdate("numero={0}", Query.GetValor(id))) == -1)
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        } else {
                            // verficamos que tenga el mismo min del caso de amdocs.
                            if (!ESB.InsertWebService(conector, id, DAmdocsCase.SelectedValue, ESB.NombreWebService.AlcatelConfirmation))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }
                    }

                    if (false)
                    {
                        if (string.IsNullOrEmpty((string)ViewState["amdocsID"]) || ViewState["amdocsID"].ToString() != DAmdocsCase.SelectedValue) // el caso en amdocs cuando no tenia el ID de amdocs
                        {
                            // verficamos que tenga el mismo min del caso de amdocs.
                            if (!ESB.UpdateCaseAmdocs(conector, DAmdocsCase.SelectedValue, id, AmdocsStatus.Estado.Analisis))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }
                    }
                }

                /*if (!string.IsNullOrEmpty(MotorolaUtil.MotorolaEndPointWS) && modelo.parametro1 != null && modelo.parametro1.ToString() == MotorolaUtil.IdMarcaMotorola) {

                    if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.MotorolaCreate))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }*/

                if (!string.IsNullOrEmpty(SonyUtils.EndPoint) && modelo.parametro1 != null && modelo.parametro1.ToString() == SonyUtils.SonyId && TCompra.Text.Length>0 && ViewState["sonyOrder"]==null)
                {
                    if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.SonyCreateInitial))
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                    ViewState["sonyOrder"] = "1"; // only for barra
                }

                /*if (!string.IsNullOrEmpty(HuaweiUtils.EndPoint)) {

                    if (modelo.parametro1 != null && modelo.parametro1.ToString() == HuaweiUtils.IdMarca) {

                        if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.HuaweiUpdate)) {
                            LMensaje.Text = conector.LastError;
                            return;
                        }
                    }
                }*/

                /*if (!string.IsNullOrEmpty(SamsungUtils.SamsungEndPoint))
                {    
                    if (modelo.parametro1 != null && modelo.parametro1.ToString() == SamsungUtils.IdMarcaSamsung && TCompra.Text.Length>0) // solo los que entran en garantia
                    {
                        if (string.IsNullOrEmpty((string)ViewState["samsungTicket"]))
                        {
                            if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.SamsungCreate))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                            if (!ESB.InsertWebService(conector, id, "ST025;HE005", ESB.NombreWebService.SamsungUpdate))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        } else {
                            if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.SamsungUpdate))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }
                    }
                }*/


                if (!string.IsNullOrEmpty((string)ViewState["digitador"]))
                {
                    LMensaje.Text = UCCorreccion.InsertCorrecciones(conector, id, ViewState["digitador"].ToString(), usuario.GetID(), "1");
                    if (LMensaje.Text.Length != 0) // salio un error en la inserccion
                        return;
                }
            }


            if (PReparacion.Visible) { // Esta visible la reparacion

                imprimir = TEntrega.Text.Length>0;
                query = new Query("empleados");

                query["tecnico"] = DRecibidoPor.SelectedValue;
                query["entregadopor"] = TEntrega.Text.Length > 0 ? DRecibidoPor.SelectedValue : "";

                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }

                if (POReparacion.Visible)
                {
                    query = new Query("ods");
                    query["observacionFinal"] = TCentro.Text.ToUpper().Trim();
                    query["observacionUsuario"] = TUsuario.Text.ToUpper().Trim();

                    if (conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                query = new Query("fechas");

                query["salidafinal"] = Query.GetMySQLDateFormat(TEntrega.Text, true);
                query["lastAccess"] = "SYSDATE()";
                if (DEstado.SelectedValue != (string)ViewState["estado"]) {
                    query["reparacionv"] = 
                    query["reparacion"] = DEstado.SelectedValue == "" ? "" : "SYSDATE()";
                }

                if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }

                if (DEstado.SelectedValue != (string)ViewState["estado"])
                {
                    query = new Query("descripcion");

                    query["PropiedadesEx"] = DEstado.SelectedValue=="" ? "" : (DEstado.SelectedValue + "?" + TPEF.Text);

                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                query = new Query("partes");

                if (conector.QueryMod(query.GetDelete("ods=" + Query.GetValor(id))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }

                if (DS.SelectedValue.Length > 0)
                {
                    query["autorizado"] = "2"; // el dos no se porque va?
                    query["csintoma"] = DS.SelectedValue;
                    query["creparacion"] = DR.SelectedValue;
                    query["cfalla"] = DF.SelectedValue;
                    query["ods"] = id;

                    if (conector.QueryMod(query.GetInsert()) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }


                if (TEntrega.Text.Length > 0)
                {
                    if (string.IsNullOrEmpty((string)ViewState["claim_status"]))
                    {
                        if (!string.IsNullOrEmpty(SonyUtils.EndPoint) && !string.IsNullOrEmpty((string)ViewState["sonyOrder"]))
                        {
                            if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.SonyUpdateEvent))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }

                        if (!string.IsNullOrEmpty(SonyUtils.EndPoint) && !string.IsNullOrEmpty((string)ViewState["sonyOrder"]))
                        {
                            if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.SonyRepair, true))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }

                            query = new Query("ods");
                            query["huawei_status"] = 0;
                            if (conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(id))) == -1)
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(HuaweiUtils.EndPoint))
                    {
                        if (modelo.parametro1 != null && modelo.parametro1.ToString() == HuaweiUtils.IdMarca)
                        {
                            if (!ESB.InsertWebService(conector, id, null, ESB.NombreWebService.HuaweiUpdate))
                            {
                                LMensaje.Text = conector.LastError;
                                return;
                            }
                        }
                    }
                }
            }

            // actualizamos las tablas de la ODS
            if (!ODS.Update(conector, id))
            {
                LMensaje.Text = conector.LastError;
                return;
            }

            conector.Commit();

            if (PSubirImagenes.Visible)
            {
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
                            BucketName = S3Bucket.BucketName + "/" + S3Bucket.CarpetaFotosIngreso,
                            Key = GetPhotoName(id, i + RFotos.Items.Count, Path.GetExtension(Request.Files[i].FileName))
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

            string url = Request.Url.AbsolutePath;
            
            if (imprimir)
            {
                url += "?odsp=" + id;
                Shared cac= Shared.Get(DCAC.SelectedValue);
                if (cac.szReservado.Length != 0 || PReparacion.Visible)
                    url += "&cac=1";

                /*Shared modelo= Shared.Get(UCModelo.IdModelo);
                if (modelo.parametro1 != null && modelo.parametro1.ToString() == MotorolaUtil.IdMarcaMotorola)
                    url += "&m=1";*/

                if (PReparacion.Visible)
                    url += "&e=1";
            }
            ((ing)Master).SetParametros("?ods=" + id);
            ((ing)Master).SetResultado("Orden de servicio " + id + " editada.", url);
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void TDocumento_TextChanged(object sender, EventArgs e)
    {
        DTipo.SelectedValue= TTelefono.Text = TDireccion.Text = TEmail.Text = TNombre.Text = "";

        TDireccion.ReadOnly =
            TEmail.ReadOnly =
            TNombre.ReadOnly =
            TTelefono.ReadOnly = false;
        DTipo.Enabled = true;

        // primero buscamos el cliente en Amdocs
        // Buscamos el cliente en Amdocs
        // Preprosesamos Amdocs
        string id= AmdocsHelpers.GetCase(TDocumento.Text);
        if (!string.IsNullOrEmpty(id)) {

            ScriptManager.RegisterClientScriptBlock(UT, typeof(string), "amdocsclient", "$('#" + DAmdocsCase.ClientID + "').val('" + id + "').change();", true);
            // DAmdocsCase.SelectedValue = id; // xx
            return;
        }

        Cliente info = Cliente.GetCliente(TDocumento.Text);
        if (info != null) {
            if (info.CAC != null)
            {
                if (DCAC.Enabled)
                {
                    if(DCAC.SelectedValue!=info.CAC.Value.ToString())
                        ScriptManager.RegisterClientScriptBlock(UT, typeof(string), "selectcac", "$(function() { $('#" + DCAC.ClientID + "').val(" + info.CAC.Value.ToString() +").change(); });", true);
                    /*DCAC.SelectedValue = info.CAC.Value.ToString();
                    DCAC_SelectedIndexChanged(sender, e);*/
                }  else if (DCAC.SelectedValue != info.CAC.ToString()) {
                    ScriptManager.RegisterClientScriptBlock(UT, typeof(string), "errorcac", "alert('Usuario " + info.Nombre + " no se encuentra habilitado para este CAC (" + Shared.Get(info.CAC.ToString()).Nombre + ").');", true);
                    TDocumento.Text = "";
                    TDocumento.Focus();
                    return;
                }
            }

            TNombre.Text = info.Nombre;
            TDireccion.Text = info.Direccion;
            TEmail.Text = info.Email;
            TTelefono.Text = info.Telefono;
            Utilidades.SelectInDropDown(DTipo, info.Tipo, Shared.Get(info.Tipo).Nombre);

            TDireccion.ReadOnly =
            TEmail.ReadOnly =
            TNombre.ReadOnly =
            TTelefono.ReadOnly = true;
            DTipo.Enabled = DTipo.SelectedValue!="";
            return;
        }

        using(CConector conector= new CConector()) {

            Query query= new Query("usuario");

            query+="telefono";
	        query+="direccion";
	        query+="email";
	        query+="nombre";

            MySqlDataReader reader = conector.Query(query.GetSelect("NoDocumento=" + Query.GetValor(TDocumento.Text)));

            if (reader.Read()) {

                TTelefono.Text= reader["telefono"].ToString();
                TDireccion.Text = reader["direccion"].ToString();
                TEmail.Text = reader["email"].ToString();
                TNombre.Text = reader["nombre"].ToString();
            }
        }
    }

    protected void BBuscar_Clicked(object sender, EventArgs e)
    {
        // buscamos la ods
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected void BEliminar_Click(object sender, EventArgs e)
    {
        using (CConector conector = new CConector()) {
            conector.StartTransaction();
            string id = ViewState["ods"].ToString();

            List<string> querys = new List<string>();

            querys.Add("DELETE FROM telefono WHERE id={0}");
            querys.Add("DELETE FROM empleados WHERE id={0}");
            querys.Add("DELETE FROM descripcion WHERE id={0}");
            querys.Add("DELETE FROM movimiento WHERE id={0}");
            querys.Add("DELETE FROM movimientos WHERE ods={0}");
            querys.Add("DELETE FROM fechas WHERE id={0}");
            querys.Add("DELETE FROM correccion WHERE ods={0}");
            querys.Add("DELETE FROM clienteods WHERE ods={0}");
            querys.Add("DELETE FROM partes WHERE ods={0}");
            querys.Add("DELETE FROM seguimiento_telefonico WHERE ods={0}");
            string claim= conector.QueryString("SELECT claim FROM ods WHERE numero={0}", id);
            if (!string.IsNullOrEmpty(claim))
            {
                string[] valores= claim.Split('?');
                if(valores.Length>1) 
                    querys.Add(string.Format("UPDATE claims SET cantidad=cantidad-1 WHERE marca={0} AND nombre={1}", Query.GetValor(valores[0]), Query.GetValor(valores[1])));
            }
            /*querys.Add("");
            querys.Add("");*/
            querys.Add("DELETE FROM ods WHERE numero={0}");

            foreach(string query in querys) {
                if (conector.QueryMod(string.Format(query, id)) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            // actualizamos las tablas de la ODS
            if (!ODS.Update(conector, id)) {
                LMensaje.Text = conector.LastError;
                return;
            }

            conector.Commit();
            ((ing)Master).SetResultado("Orden de servicio " + id + " eliminada.");
        }
    }

    protected void TImei_TextChanged(object sender, EventArgs e)
    {
        MReingresos.Items.Clear();
        HCambio.Visible = false;
        MenuItem padre = new MenuItem("", null, null, "javascript:void()");

        ViewState["enlaboratorio"] = null;

        // colocamos la mascara
        if (!JavaScriptUtil.RegisterScriptBlock(UIMEI, "imei"))
            return;

        if (sender == TImei)
        {
            string imei = Shared.ExtractIMEI(TImei.Text);
            Shared mensaje = Shared.Get(Shared.Tipos.IMEIMensaje).Find(x => x.Nombre == imei);
            if (mensaje != null)
            {
                ScriptManager.RegisterClientScriptBlock(UIMEI, typeof(string), "imeimessage", "addMessage('" + mensaje.Descripcion + "');", true);
            } else ScriptManager.RegisterClientScriptBlock(UIMEI, typeof(string), "imeimessage", "addMessage();", true);
        }

        if (TImei.Text.IndexOf("_")==-1) // esta completo no esta parcial.
        {
            using (CConector conector = new CConector())
            {
                MySqlDataReader reader = conector.Query("(SELECT telefono.id,fechas.ingreso"
                                        // + ",IF((cac.szReservado IS NOT NULL AND fechas.salidafinal IS NULL) OR (cac.szReservado IS NULL AND movimiento.llegadaf IS NULL), NULL, 1) AS salida"
                                        + ",IF(fechas.salidafinal IS NOT NULL OR (cac.szReservado IS NULL AND movimiento.llegadaf IS NOT NULL), 1, NULL) AS salida"
                                        + " FROM telefono LEFT JOIN fechas ON (fechas.id=telefono.id)"
                                        + " LEFT JOIN empleados ON (empleados.id=fechas.id)"
                                        + " LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)"
                                        + " LEFT JOIN movimiento ON (movimiento.id=fechas.id)"
                                        + "  WHERE telefono.esn=" + Query.GetValor(TImei.Text) + ")");
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        MenuItem item = new MenuItem(reader["id"].ToString() + " " + Query.GetFromMySQLDate(reader["ingreso"]));
                        item.Target = "_blank";
                        item.NavigateUrl = Request.Url.AbsolutePath + "?ods=" + reader["id"].ToString();
                        padre.ChildItems.Add(item);
                        if (reader["salida"] == DBNull.Value)
                        { // no ha salido del laboratorio
                            if (string.IsNullOrEmpty((string)ViewState["ods"]))
                            {
                                ViewState["enlaboratorio"] = reader["id"].ToString();
                                ScriptManager.RegisterClientScriptBlock(UIMEI, typeof(string), "enlaboratorio", "alert('Este teléfono se encuentra actualmente en servicio técnico. ODS " + ViewState["enlaboratorio"].ToString() + "');", true);
                            }
                        }
                    }
                }
                // buscamos los cambios de servicio
                reader = conector.Query("(SELECT descripcion.id,fechas.reparacion,IF(descripcion.PropiedadesEx LIKE '690\\?%%','1','0') AS tipo,telefono.compra FROM descripcion LEFT JOIN fechas ON (fechas.id=descripcion.id) LEFT JOIN telefono ON (telefono.id=descripcion.id) WHERE descripcion.PropiedadesEx LIKE '690\\?" + TImei.Text + "%%' OR descripcion.PropiedadesEx LIKE '4940\\?" + TImei.Text + "%%' ORDER BY fechas.ingreso DESC LIMIT 1)");
                if (reader != null && reader.Read())
                {
                    DateTime fechacambio = Convert.ToDateTime(reader["reparacion"]);
                    // DateTime compra = Convert.ToDateTime(reader["compra"]);
                    DateTime fechaley = new DateTime(2012, 12, 04);

                    HCambio.Visible = true;
                    HCambio.Text = string.Format("{0} en {1} ({2})", reader["tipo"].ToString() == "1" ? "Cambio" : "Facturado", reader["id"], Query.GetFromMySQLDate(fechacambio));
                    HCambio.NavigateUrl = Request.Url.AbsolutePath + "?ods=" + reader["id"].ToString();
                }
            }
        }

        padre.Text = padre.ChildItems.Count + " Ingreso";
        if (padre.ChildItems.Count != 1)
            padre.Text += "s";
        MReingresos.Visible = padre.ChildItems.Count > 0;
        if (padre.ChildItems.Count != 0)
        {
            MReingresos.Items.Clear();
            MReingresos.Items.Add(padre);
        }
    }

    public void OnValidate_CIngreso(object sender, ServerValidateEventArgs args)
    {
        args.IsValid = false;
        for (int i = 0; i < CCI.Items.Count; i++)
        {
            if (CCI.Items[i].Selected)
            {
                string[] valor = CCI.Items[i].Value.Split('_');
                if ((Convert.ToInt32(valor[1]) & 1) == 1)
                {
                    args.IsValid = true;
                    break;
                }
            }
        }
    }

    public void OnValidate_Problemas(object sender, ServerValidateEventArgs args)
    {
        args.IsValid = false;
        for (int i = 0; i < CP.Items.Count; i++)
        {
            if (CP.Items[i].Selected)
            {
                args.IsValid = true;
                break;
            }
        }
    }

    public void OnValidate_IMEI(object sender, ServerValidateEventArgs args)
    {
        string imei= Shared.ExtractIMEI(args.Value);
        args.IsValid = string.IsNullOrEmpty(imei) || Shared.LuhnChk(imei);
    }
    protected void DI_ItemCreated(object sender, DataListItemEventArgs e)
    {
        DropDownList drop = (DropDownList)e.Item.FindControl("DI");
        Shared.FillDropDown(drop, Shared.Tipos.EstadoInspeccionFisica);
    }

    protected void DCasoClaro_SelectedIndexChanged(object sender, EventArgs e)
    {
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();
        HArchivo.Visible = false;
        HCasoClaro.Visible = false;
        LPrestamo.Text = "";

        Query query = new Query("consultor");

        query += "id";
        query += "cav";
        query += "tipo";
        query += "documento";
        query += "nombres";
        query += "apellidos";
        query += "min";
        query += "direccion";
        query += "telefono";
        query += "movil";
        query += "email";
        query += "falla";
        query += "creacion";
        query += "usuario";
        query += "ods";
        query += "servicio";
        query += "contrasena";
        query += "patron";
        query += "prestamo";

        using (CConector conector = new CConector())
        {
            MySqlDataReader reader = conector.Query(query.GetSelect("id={0}", null, Query.GetValor(DCasoClaro.SelectedValue)));
            if (reader != null && reader.Read())
            {
                TDocumento.Text= reader["documento"].ToString();
                TNombre.Text= reader["nombres"].ToString() + " " + reader["apellidos"].ToString();
                TMin.Text= reader["min"].ToString();
                TDireccion.Text= reader["direccion"].ToString();
                TTelefono.Text = reader["telefono"].ToString();
                if (string.IsNullOrEmpty(TTelefono.Text))
                    TTelefono.Text= reader["telefono"].ToString();
                TEmail.Text= reader["email"].ToString();
                TComentarios.Text= reader["falla"].ToString();
                Utilidades.SelectInDropDown(DServicio, reader["servicio"]);
                Utilidades.SelectInDropDown(DTipo, reader["tipo"]);
                TContrasena.Text = reader["contrasena"].ToString();
                TPatron.Text = reader["patron"].ToString();
                LPrestamo.Text= Shared.Get(reader["prestamo"].ToString()).Nombre;

                if (S3Bucket.GetMetaData(S3Bucket.CarpetaCasosClaro + "/" + DCasoClaro.SelectedValue + ".jpg") != null)
                // if (File.Exists(Path.Combine(ConfigurationManager.AppSettings["Path:Fotos"], "casos", DCasoClaro.SelectedValue + ".jpg")))
                {
                    HArchivo.NavigateUrl = "~/Imagen/Casos/" + DCasoClaro.SelectedValue + ".jpg";
                    HArchivo.Visible = true;
                }

                HCasoClaro.Visible = usuario.GetPermisosRaiz("~/sit/consultor.aspx") > 0;
                HCasoClaro.NavigateUrl = "~/ODS/Consultor/" + reader["id"].ToString();
            }
        }
    }

    protected void DAmdocsCase_SelectedIndexChanged(object sender, EventArgs e) {

        Query query = new Query("amdocs_case");

        query += "id";
        query += "nombre";
        query += "apellido";
        query += "telefono";
        query += "notas";
        query += "flexible_attributes";
        query += "linea_producto";
#if DEBUG
        query += "additional_attributes";
#endif
        ViewState.Remove("alcatelcase");

        using (CConector conector = new CConector()) { 

            MySqlDataReader reader = conector.Query(query.GetSelect("id={0}", null, Query.GetValor(DAmdocsCase.SelectedValue)));
            if (reader != null && reader.Read()) {

                TNombre.Text = reader["nombre"].ToString() + " " + reader["apellido"].ToString();
                TTelefono.Text = reader["telefono"].ToString();
                TComentarios.Text = reader["notas"].ToString();

                switch (reader["linea_producto"].ToString()) {
                    case "ALCATEL":
                        Alcatel.Item item = JsonConvert.DeserializeObject<Alcatel.Item>(reader["flexible_attributes"].ToString());
                        List<Shared> modelos= Shared.Get(Shared.Tipos.Modelos).Where(x => x.parametro1 == Convert.ToInt32(Alcatel.AlcatelUtils.AlcatelBrandId)).ToList();
                        Shared modelo = modelos.Find(x => x.Nombre == item.device_model);
                        if (modelo != null) 
                            UCModelo.IdModelo = modelo.Id;
                        TEmail.Text = item.customer_email;
                        TDireccion.Text = string.Join(",", item.customer_address.street_lines);
                        TDocumento.Text = "44444444";
                        TCompra.Text = Query.GetFromMySQLDate(Query.GetFromMySQLDate(item.purchase_date));
                        ViewState["alcatelcaseimei"] = item.device_imei;
                        break;
                    default:
                        List<FlexibleAttributeVO> FlexibleAttributes = Serializar.DesSerializeXML<List<FlexibleAttributeVO>>(reader["flexible_attributes"].ToString(), true);
#if DEBUG
                List<AdditionalAttributeVO> AdditionalAttributes = Serializar.DesSerializeXML<List<AdditionalAttributeVO>>(reader["additional_attributes"].ToString(), true);
                LMensaje.Text = "<b>FlexibleAttributeVO</b>";
                foreach (FlexibleAttributeVO info in FlexibleAttributes)
                    LMensaje.Text += "<br/>" + info.FlexAttrName + ": " + info.FlexAttriValue;
                LMensaje.Text += "<br/><b>AdditionalAttributeVO</b>";
                foreach (AdditionalAttributeVO info in AdditionalAttributes)
                    LMensaje.Text += "<br/>" + info.AttrName + ": " + info.AttriValue;
#endif
                        FlexibleAttributeVO flexible = FlexibleAttributes.Find(x => x.FlexAttrName == "ServTec_MSISDN");
                        if (flexible != null)
                            TMin.Text = flexible.FlexAttriValue;
                        flexible = FlexibleAttributes.Find(x => x.FlexAttrName == "Repair_IdentifierNumber");
                        if (flexible != null)
                            TDocumento.Text = flexible.FlexAttriValue;
                        flexible = FlexibleAttributes.Find(x => x.FlexAttrName == "address");
                        if (flexible != null)
                            TDireccion.Text = flexible.FlexAttriValue;
                        flexible = FlexibleAttributes.Find(x => x.FlexAttrName == "Repair_EmailAddress" || x.FlexAttrName == "ServTec_Email");
                        if (flexible != null)
                            TEmail.Text = flexible.FlexAttriValue;
                        flexible = FlexibleAttributes.Find(x => x.FlexAttrName == "ServTec_TelContacto");
                        if (flexible != null)
                            TTelefono.Text = flexible.FlexAttriValue;
                        break;
                }
            }
        }
    }

    protected void CD_ServerValidate(object source, ServerValidateEventArgs args) {

        args.IsValid = false;
        string value = args.Value.ToLower().Trim();
        bool startswith = false;
        foreach (Shared info in Shared.Get(Shared.Tipos.PartesDireccion)) {
            string texto = info.Nombre.ToLower();
            if (value.StartsWith(texto + " "))
                startswith = true;
            value = value.Replace(texto + " ", "").Replace(" " + texto, "").Trim();
        }
        args.IsValid = startswith && value.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length>2;
    }

    protected void CVFoto_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = false;
        int totalPictures = 0;

        List<Shared> inspeccion= Shared.Get(Shared.Tipos.EstadoInspeccionFisica);

        for (int i = 0; i < DI.Items.Count; i++)
        {
            DropDownList drop = (DropDownList)DI.Items[i].FindControl("DI");
            try {
                Shared inspeccionfoto = inspeccion.Find(x => x.parametro1.ToString() == drop.SelectedValue);
                if (inspeccionfoto.parametro2.Value> totalPictures)
                    totalPictures= inspeccionfoto.parametro2.Value;
            } catch { }
        }
        totalPictures -= RFotos.Items.Count;
        if (totalPictures < 0)
            totalPictures = 0;
        CVFoto.ErrorMessage = string.Format("Por favor seleccione por lo menos {0} archivos.", totalPictures);

        if (Request.Files.Count >= totalPictures)
        {
            for (int i = 0; i < Request.Files.Count; i++)
            {
                if (Request.Files[i].ContentLength == 0)
                    continue;
                if (Request.Files[i].ContentLength > MaxFileSize)
                    return;
                /*if (!Request.Files[i].FileName.StartsWith(ViewState["ods"].ToString()))
                    return;*/
                if (!Request.Files[i].FileName.ToLower().EndsWith(".jpg")
                    && !Request.Files[i].FileName.ToLower().EndsWith(".jpeg")
                    && !Request.Files[i].FileName.ToLower().EndsWith(".pdf")
                    && !Request.Files[i].FileName.ToLower().EndsWith(".zip"))
                    return;
            }
            args.IsValid = true;
        }
    }
    
    string GetPhotoName(string ods, int numero, string extension)
    {
        if (numero == 0)
            return ods + extension;
        return ods + "-" + (numero + 1) + extension;
    }

    public int GetPosition(string archivo)
    {
        Regex regex = new Regex("\\d+-(\\d+)\\.(jpg|zip)", RegexOptions.IgnoreCase);
        Match match = regex.Match(archivo);
        int posicion = 0;
        if (match.Success)
        {
            posicion = Convert.ToInt32(match.Groups[1].Value) - 1;
        }
        return posicion;
    }

    protected void BIngresoST_Click(object sender, EventArgs e)
    {
        string servicio = DServicio.SelectedValue;
        Shared cac= Shared.Get(DCAC.SelectedValue);
        Utilidades.SelectInDropDown(DCAC, cac.parametro1.ToString(), Shared.Get(cac.parametro1.ToString()).Nombre);
        DCAC_SelectedIndexChanged(sender, e);

        /*DI.DataBind();
        DI.DataSource = Shared.Get(Shared.Tipos.InspeccionFisica).OrderBy(x => x.Descripcion);
        DI.DataBind();*/
        DI.Enabled = true;

        PSubirImagenes.Visible = !S3Bucket.DisableS3;

        for (int i = 0; i < DI.Items.Count; i++) {
            ((DropDownList)DI.Items[i].FindControl("DI")).Enabled=true;
        }

        Utilidades.SelectInDropDown(DServicio, servicio);

        TObservaciones.ReadOnly =
        TComentarios.ReadOnly =
        TSerialBateria.ReadOnly = false;
        TSerialBateria.CssClass = TSerialBateria.CssClass.Replace(" dis", "");
        TObservaciones.CssClass = TObservaciones.CssClass.Replace(" dis", "");
        TComentarios.CssClass = TComentarios.CssClass.Replace(" dis", "");
        DMemoria.Enabled = true;

        DMotivo.Enabled = true;
        TIMEIP.ReadOnly = false;
        BAceptar.Enabled = true;
        UCModeloP.ReadOnly = false;
        UCModeloP.CssClass = UCModeloP.CssClass.Replace(" dis", "");
        TIMEIP.CssClass = TIMEIP.CssClass.Replace(" dis", "");
    }

    protected void DEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        Shared estado = Shared.Get(DEstado.SelectedValue);

        string propiedades = estado.Descripcion;
        if (propiedades == null)
            propiedades = "";

        if (estado.Nombre!=null && estado.Nombre.ToLower() == "cambio de servicio")
        {
            Shared marca = Shared.Get(HMarca.Value);
            propiedades = marca.Descripcion.Replace("?", "");
        }

        // verificamos si la marca tiene parametros adiciones
        try
        {
            propiedades = Shared.Get(Shared.Tipos.ParametrosEstadoFinal).Where(x => x.szReservado == HMarca.Value && x.Nombre == estado.Id).First().Descripcion;
            // CheckFotoValidator();
        } catch { }

        RU.Enabled =
        CVU.Enabled=
        EU.Enabled = 
        RPEF.Enabled = DEstado.SelectedValue != "";

        RPEF.ErrorMessage = "Por favor ingrese una propiedad.";
        TPEF.ReadOnly = false;
        TPEF.CssClass = TPEF.CssClass.Replace(" hide", "");
        RPEF.Enabled = !string.IsNullOrEmpty(propiedades.Trim());

        RFormatoPropiedades.Enabled = !string.IsNullOrEmpty(propiedades);
        RFormatoPropiedades.ValidationExpression = "^" + propiedades + "$";
        TPEF.Text = "";

        /*List<string> mascaras = new List<string>();
        propiedades = JavaScriptUtil.ReplaceMask(propiedades, ref mascaras);

        string extension = "";
        for (int i = 0; i < mascaras.Count; i++)
        {
            if (extension.Length != 0)
                extension += ",";
            extension += "'" + Convert.ToChar(i + 97).ToString() + "': { validator: '" + mascaras[i] + "', cardinality: 1, casing: 'upper' } ";
        }

        if (extension.Length > 0)
            extension = "Inputmask.extendDefinitions({ " + extension + " });";*/
        JavaScriptUtil.RegisterScriptBlock(UVP, "propef", "$(function() { " 
            + JavaScriptUtil.GetJavaScriptInputMask(TPEF, propiedades, false)
            + " });");
    }

    protected void BF_Click(object sender, EventArgs e)
    {
        string archivo = ((LinkButton)sender).CommandArgument;
        int posicion = GetPosition(archivo);

        List<string> archivos = S3Bucket.ListFiles(S3Bucket.CarpetaFotosIngreso + "/" + TODS.Text).OrderBy(x => GetPosition(x)).ToList();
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
            } catch (Exception ex) {
                LMensaje.Text = "No se pudo eliminar el archivo: " + GetPhotoName(TODS.Text, i, Path.GetFileName(archivos[i]));
                return;
            }

            if (i == archivos.Count - 1)
                break;

            try {
                CopyObjectRequest copiar = new CopyObjectRequest()
                {
                    SourceBucket = S3Bucket.BucketName,
                    DestinationBucket = S3Bucket.BucketName,
                    SourceKey = archivos[i + 1],
                    DestinationKey = S3Bucket.CarpetaFotosIngreso + "/" + GetPhotoName(TODS.Text, i, Path.GetExtension(archivos[i + 1]))
                };
                CopyObjectResponse response = S3Bucket.amazonS3Client.CopyObject(copiar);
            } catch (Exception ex) {
                LMensaje.Text = "No se pudo renombrar el archivo: " + Path.GetFileName(archivos[i + 1]);
                return;
            }
        }

        RepairPhoto.ReloadIngressPhotos(TODS.Text, RFotos, PP, LF);
        ScriptManager.RegisterClientScriptBlock(URF, URF.GetType(), "rFotos", "rFotos=" + RFotos.Items.Count + ";", true);
        ScriptManager.RegisterClientScriptBlock(URF, URF.GetType(), "reloadphotos", "$('img.lazy').lazyload({event : 'loadphotos'}).trigger('loadphotos');", true);
    }

    public void OnValidate_Observaciones(object sender, ServerValidateEventArgs args)
    {
        args.IsValid = Shared.GetCountFromMD5(TCU.Text, (string)ViewState["___c"]) > 199;
    }
}
