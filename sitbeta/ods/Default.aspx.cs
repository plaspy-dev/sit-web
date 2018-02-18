using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.Net;
using System.IO;
using System.Text;
using System.Configuration;
using Newtonsoft.Json;
using System.Globalization;
using SDG.EBUS.Samsung;

public partial class ods_Default : System.Web.UI.Page
{
    // Fuera de garantia, revision con costo
    public static List<string> EstadosFueraGarantia = new List<string>() { "686", "5924" };

    public class MiscelaneosEx : Miscelaneos {
        public int Orden { get; set; }
        public MiscelaneosEx(string id, string nombre, int orden) : base(id, nombre) {
            Orden = orden;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            string ods = TODS.Text = Utilidades.QueryString(this, "ods");
            if (!string.IsNullOrEmpty(ods)) {
                ods= ods.Trim();
                TODS.Text = ods;
#if DEBUG
                ShowODS();
#endif
            }
        }
        string captcha = Guid.NewGuid().ToString();
        ICaptcha.ImageUrl = "~/ODS/Captcha/" + captcha;
        ViewState["oldcaptcha"] = ViewState["captcha"];
        ViewState["captcha"] = captcha;
    }

    protected void ShowODS() {

        using (CConector conector = new CConector())
        {
            BDocumento.Visible = true;
            PValidate.Visible = true;
            PFotos.Visible = false;

            PValidate2.Visible = true;
            PFotos2.Visible = false;

            TDocumento.Text = "";

            PN.Visible = false;
            RDatos.DataBind();

            string ods = TODS.Text.Trim();

            List<MiscelaneosEx> datos = new List<MiscelaneosEx>();
            if (TODS.Text.Length == 15) // es un IMEI
                ods = conector.QueryString("SELECT telefono.id FROM telefono LEFT JOIN fechas ON (fechas.id=telefono.id) WHERE esn={0} AND fechas.salidafinal IS NULL ORDER BY fechas.ingreso DESC LIMIT 1", Query.GetValor("IMEI:" + ods));

            Query query = new Query("ods");
            query += "observacionUsuario";
            query["datos"] = "GetDatosIngreso(datos)";

            MySqlDataReader reader = conector.Query(query.GetSelect("numero=" + Query.GetValor(ods)));
            if (reader != null && reader.Read())
            {
                ViewState["ods"] = ods;
                datos.Add(new MiscelaneosEx("Orden de servicio", ods, 1));
                datos.Add(new MiscelaneosEx("Observaciones", reader["observacionUsuario"].ToString(), 13));
                datos.Add(new MiscelaneosEx("Condición de ingreso", reader["datos"].ToString(), 5));
                PN.Visible = true;

                string estado = "En revisión";
                string mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                string entrega = "", revision = "", salidaLaborario = "", envio = "", devolucion = "", llegada = "", guiad = "", recepcion = "";
                string entregadopor = "", estadointermedio = "", estadofinal = "";
                string pendientes = "";
                string precios = "";
                Shared cac = null;

                string marcaId = "";

                reader = conector.Query("SELECT modelo,esn FROM telefono WHERE id=" + Query.GetValor(ods));
                if (reader != null && reader.Read())
                {
                    Shared telefono = Shared.Get(reader["modelo"].ToString());
                    Shared marca = Shared.Get(telefono.parametro1.ToString());
                    marcaId = telefono.parametro1.ToString();

                    datos.Add(new MiscelaneosEx("Teléfono", marca.Nombre + " - " + telefono.Nombre, 2));
                    string imei = Shared.ExtractIMEI(reader["esn"].ToString());
                    ViewState["imei"] = imei;
                    imei= "********"+ imei.Substring(imei.Length-4,4);
                    datos.Add(new MiscelaneosEx("IMEI", imei, 3));
                    if (!string.IsNullOrEmpty(marca.Extra)) {
                        HPoliticas.NavigateUrl = "~/ODS/ArchivoAWS/Politicas/" + marca.Extra;
                        PPo.Visible = true;
                    } else {
                        HPoliticas.NavigateUrl = "";
                        PPo.Visible = false;
                    }
                }

                query = new Query("fechas");

                query += "salidafinal";
                query["reparacion"] = "reparacionv";
                query += "elaboracion";
                query += "ingreso";

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(ods)));
                if (reader != null && reader.Read())
                {
                    entrega = reader["salidafinal"].ToString();
                    salidaLaborario = reader["reparacion"].ToString();
                    revision = Query.GetFromMySQLDate(reader["elaboracion"]);

                    datos.Add(new MiscelaneosEx("Ingreso", reader["ingreso"].ToString(), 4));
                    if (!string.IsNullOrEmpty(revision))
                        datos.Add(new MiscelaneosEx("Revisión", revision, 6));
                    if (!string.IsNullOrEmpty(salidaLaborario))
                        datos.Add(new MiscelaneosEx("Reparación", salidaLaborario, 8));
                }

                reader = conector.Query("SELECT empleados.sucursal,empleados.entregadopor FROM empleados WHERE empleados.id=" + Query.GetValor(ods));
                if (reader != null && reader.Read())
                {
                    cac = Shared.Get(reader["sucursal"].ToString());
                    entregadopor = reader["entregadopor"].ToString();
                    datos.Add(new MiscelaneosEx("CAV", cac.Nombre, 1));
                }

                

                Query descripcion = new Query("descripcion");

                descripcion["estado"] = "descripcion.estado";
                descripcion["estadof"] = "SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)";
                descripcion += "doa";
                descripcion["pendiente"] = "descripcion.pendiente";
                descripcion += "precios";

                reader = conector.Query(descripcion.GetSelect("descripcion.id=" + Query.GetValor(ods)));
                if (reader != null && reader.Read())
                {
                    estadofinal = reader["estadof"].ToString();
                    estadointermedio = reader["estado"].ToString();
                    pendientes = reader["pendiente"].ToString();
                    precios = reader["precios"].ToString();

                    if (reader["doa"] != DBNull.Value)
                        datos.Add(new MiscelaneosEx("Aplica DOA", reader["doa"].ToString() == "1" ? "Si" : "No", 10));
                    if (!string.IsNullOrEmpty(estadointermedio) || !string.IsNullOrEmpty(estadofinal))
                    {
                        Shared estadoTelefono = Shared.Get(string.IsNullOrEmpty(estadofinal) ? estadointermedio : estadofinal);
                        datos.Add(new MiscelaneosEx(string.Format("Estado {0}", string.IsNullOrEmpty(estadofinal) ? "Intermedio" : "Final"), estadoTelefono.Nombre, 11));
                    }
                }

                reader = conector.Query("SELECT envio,llegada,enviof,guiaf,llegadaf,ciudad AS destino,ciudadf AS retorno FROM movimiento WHERE movimiento.id=" + Query.GetValor(ods));
                if (reader != null && reader.Read())
                {
                    envio = Query.GetFromMySQLDate(reader["envio"]);
                    llegada = Query.GetFromMySQLDate(reader["enviof"]);

                    recepcion = Query.GetFromMySQLDate(reader["llegada"]);
                    devolucion = Query.GetFromMySQLDate(reader["llegadaf"]);
                    guiad = reader["guiaf"].ToString();

                    if (!string.IsNullOrEmpty(envio))
                    {
                        Shared destino = Shared.Get(reader["destino"].ToString());
                        datos.Add(new MiscelaneosEx("Envíado a " + destino.Nombre, envio, 7));
                    }
                    if (!string.IsNullOrEmpty(devolucion))
                    {
                        Shared retorno = Shared.Get(reader["retorno"].ToString());
                        datos.Add(new MiscelaneosEx("Regresado a " + retorno.Nombre, devolucion, 9));
                    }
                }


                if (entrega.Length != 0)
                { // este telefono ya fue entregado
                    PN.Visible = false;
                    if (entregadopor == CUsuario.UsuarioCaducado) // el telefono esta archivado
                    {
                        estado = "Archivado el " + entrega;
                        entrega = "";
                        mensajeayuda = "Equipo y/o accesorio verificado por servicio técnico, trasladado a bodega de custodia por vencimiento de tiempo, el usuario debe cancelar bodegaje.";
                    }
                    else
                    {
                        estado = "Teléfono entregado el " + entrega;
                        mensajeayuda = "Equipo y/o accesorio verificado por servicio técnico, ya fue  entregado al usuario.";
                    }
                }
                else
                {
                    if (salidaLaborario == "")
                    {
                        estado = "En revisión";
                        mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                    }
                    else
                    {
                        estado = "Procesado, revisado el " + salidaLaborario;
                        mensajeayuda = "Equipo y/o accesorio verificado por servicio técnico, en espera para ser reclamado por el usuario.";
                        PN.Visible = false;
                    }

                    if (envio.Length > 0)
                    {
                        estado = "En revisión";
                        mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";

                        if (string.IsNullOrEmpty(cac.szReservado) || cac.Nombre.ToLower().StartsWith("cps"))
                        { // es una regional o CPS
                            if (devolucion.Length != 0)
                            {
                                PN.Visible = false;
                                estado = "Enviado el " + devolucion + " con guía No. " + guiad;
                                mensajeayuda = "Equipo y/o accesorio  verificado por servicio técnico, enviado al lugar de ingreso.\\nAplica solo para los equipos ingresados  por los distribuidores regionales.";
                                PN.Visible = false;
                            }
                            else if (llegada.Length != 0)
                            { // llego a interno
                                if (revision.Length != 0 && entrega.Length == 0)
                                {
                                    if (estadointermedio == Shared.EstadoIntermedioPrespuesto && string.IsNullOrEmpty(estadofinal))
                                    {
                                        try { datos.Add(SetPresupuesto(pendientes, precios, ref estado, ref mensajeayuda)); } catch { }
                                        PN.Visible = false;
                                    }
                                    else
                                    {
                                        estado = "En revisión";
                                        mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                                        PN.Visible = true;
                                    }
                                }
                                else
                                {
                                    estado = "En revisión";
                                    mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                                    PN.Visible = true;
                                }
                            }
                        }
                        else
                        { // es un CAC
                            if (recepcion.Length != 0)
                            {
                                estado = "Procesado, revisado el " + salidaLaborario;
                                mensajeayuda = "Equipo y/o accesorio verificado por servicio técnico, en espera para ser reclamado por el usuario.";
                            }
                            else if (devolucion.Length != 0)
                            { // se devolvio al CAC
                                estado = "En tránsito (Revisado)";
                                mensajeayuda = "Equipo y/o accesorio verificado por servicio técnico.\\n En centro logístico para retornar al lugar de ingreso.";
                                PN.Visible = true;
                            }
                            else if (llegada.Length != 0)
                            {
                                if (revision.Length != 0 && entrega.Length == 0)
                                {
                                    if (estadointermedio == Shared.EstadoIntermedioPrespuesto && string.IsNullOrEmpty(estadofinal))
                                    {
                                        try { datos.Add(SetPresupuesto(pendientes, precios, ref estado, ref mensajeayuda)); } catch { }
                                        PN.Visible = false;
                                    }
                                    else
                                    {
                                        estado = "En revisión";
                                        mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                                        PN.Visible = true;
                                    }
                                }
                                else
                                {
                                    estado = "En revisión";
                                    mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                                    PN.Visible = true;
                                }
                            }
                            else
                            { // enviado a
                                estado = "En transito (Revisión)";
                                mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico, enviado a un laboratorio de mayor nivel  para ser procesado.";
                                PN.Visible = true;
                            }
                        }
                    }
                    else
                    { //no ha sido movido
                        if (string.IsNullOrEmpty(cac.szReservado) || cac.Nombre.ToLower().StartsWith("cps"))
                        { // es una regional o CPS
                            estado = "En revisión";
                            mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                            if (devolucion.Length != 0)
                            {
                                PN.Visible = false;
                                estado = "Enviado el " + devolucion + " con guía No. " + guiad;
                                mensajeayuda = "Equipo y/o accesorio  verificado por servicio técnico, enviado al lugar de ingreso.\\nAplica solo para los equipos ingresados  por los distribuidores regionales.";
                            }
                            else if (llegada.Length != 0)
                            { // llego a interno
                                if (revision.Length != 0 && entrega.Length == 0)
                                {
                                    if (revision.Length != 0 && entrega.Length == 0)
                                    {
                                        if (estadointermedio == Shared.EstadoIntermedioPrespuesto && string.IsNullOrEmpty(estadofinal))
                                        {
                                            try { datos.Add(SetPresupuesto(pendientes, precios, ref estado, ref mensajeayuda)); } catch { }
                                            PN.Visible = false;
                                        }
                                        else
                                        {
                                            estado = "En revisión";
                                            mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                                            PN.Visible = true;
                                        }
                                    }
                                    else
                                    {
                                        estado = "En revisión";
                                        mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                                        PN.Visible = true;
                                    }
                                }
                                else
                                {
                                    estado = "En revisión";
                                    mensajeayuda = "Equipo y/o accesorio ingresado a servicio técnico.\\nSe encuentra en proceso de revisión.";
                                }
                            }
                        } else {
                            if (estadointermedio == Shared.EstadoIntermedioPrespuesto && string.IsNullOrEmpty(estadofinal))
                            {
                                try { datos.Add(SetPresupuesto(pendientes, precios, ref estado, ref mensajeayuda)); } catch { }
                                PN.Visible = false;
                            }
                        }
                    }
                }

                if ((estadointermedio == Shared.EstadoIntermedioPrespuesto && !string.IsNullOrEmpty(estadofinal))
                    || EstadosFueraGarantia.Contains(estadofinal))
                { // Ha pasado por presupuesto
                    try { datos.Add(GetFueraDeGarantia(conector, ods)); } catch { }
                }

                // No es un CAC verificamos el domicilio
                if (!string.IsNullOrEmpty(cac.szReservado) && !cac.Nombre.ToLower().StartsWith("cps"))
                {

                    // Tiene algun domicilio programado
                    if (conector.QueryString(@"SELECT 1 FROM seguimiento_telefonico 
                                            LEFT JOIN seguimiento_domicilio ON(seguimiento_domicilio.seguimiento = seguimiento_telefonico.id)
                                            WHERE seguimiento_telefonico.ods = {0}
                                            AND seguimiento_domicilio.seguimiento IS NOT NULL
                                            AND DATE(seguimiento_domicilio.fecha) = DATE(NOW())
                                            ;", Query.GetValor(ods)) == "1")
                    {
                        estado = "En proceso domicilio";
                        mensajeayuda = "Equipo y/o accesorio verificado por servicio técnico, se encuentra en proceso de logística para ser entregado a domicilio.";
                        PN.Visible = false;
                    }
                }

                datos.Add(new MiscelaneosEx("Estado actual ", estado, 12));
                ClientScript.RegisterClientScriptBlock(typeof(string), "ayuda", string.Format("var ayuda='{0}'", mensajeayuda), true);
                RDatos.DataSource = datos.OrderBy(x => x.Orden);
                RDatos.DataBind();
 
                // Cargamos las fotos
                List<Miscelaneos> fotos = new List<Miscelaneos>();
                List<string> archivos = S3Bucket.ListFiles(S3Bucket.CarpetaFotosIngreso + "/" + TODS.Text);
                foreach (string file in archivos)
                {
                    string szFile = Path.GetFileName(file);
                    fotos.Add(new Miscelaneos(szFile, ResolveClientUrl(string.Format("~/ODS/ArchivoAWS/Ingreso/{0}/{1}", Crypt.GetMD5(Crypt.EncriptarDES(szFile, S3Bucket.KeyPublicDES)), szFile))));
                }
                bool panelfotosvisible = false;
                RF.DataSource = fotos;
                RF.DataBind();
                PRFI.Visible = panelfotosvisible= fotos.Count > 0;

                fotos = new List<Miscelaneos>();
                archivos = S3Bucket.ListFiles(S3Bucket.CarpetaFotosReparacion + "/" + TODS.Text);
                foreach (string file in archivos)
                {
                    string szFile = Path.GetFileName(file);
                    fotos.Add(new Miscelaneos(szFile, ResolveClientUrl(string.Format("~/ODS/ArchivoAWS/Reparacion/{0}/{1}", Crypt.GetMD5(Crypt.EncriptarDES(szFile, S3Bucket.KeyPublicDES)), szFile))));
                }
                RF2.DataSource = fotos;
                RF2.DataBind();
                PRFR.Visible = fotos.Count > 0;
                panelfotosvisible = panelfotosvisible || fotos.Count > 0;
                PP.Visible = panelfotosvisible;

                return;
            }
            LMensaje.Text = "No se encontro ninguna ODS o IMEI con el numero " + Query.GetValor(ods);
        }
    }

    public MiscelaneosEx GetFueraDeGarantia(Conector conector, string ods) {

        string text = "";
        decimal total = 0;

        Query query = new Query("partes");

        query += "numeroparte";
        query += "precio";

        MySqlDataReader reader= conector.Query(query.GetSelect("ods={0} AND numeroparte IS NOT NULL", null, Query.GetValor(ods)));
        if (reader != null)
        {
            while (reader.Read())
            {
                Repuesto repuesto = Repuesto.Get(reader["numeroparte"].ToString());
                decimal valor = 0;
                try { valor = Convert.ToDecimal(reader["precio"]); } catch { }
                if (valor == 0)
                    valor = repuesto.Valor;
                if (valor == 0)
                    throw new Exception("Price not found");
                total += valor;
                text += string.Format("{0}<b class='pull-right'>{1:C0}</b><br/>", repuesto.Descripcion.Split(';')[0], valor);
            }
        }

        if (total == 0)
            throw new Exception("Price not found");
        text += string.Format("<hr style='margin: 1px'/><b>Total</b><b class='pull-right'>{0:C0}</b><br/>", total);

        return new MiscelaneosEx("Reparación", text, 11);
    }

    public MiscelaneosEx SetPresupuesto(string pendientes, string precios, ref string estado, ref string mensajeayuda) {

        estado = "Pendiente aprobación por el usuario.";
        mensajeayuda = "Equipo y/o accesorio diagnosticado como  presupuesto.\\nPendiente aprobación por parte del usuario para continuar con la reparación.\\nPor favor comunicarse al 000 0143";

        if (string.IsNullOrEmpty(pendientes)) 
            throw new Exception("La ODS no tiene repuestos pendientes");

        string[] repuestosPendientes = pendientes.Split(',');
        string[] preciorepuestos = precios.Split(',');

        string text = "";
        decimal total = 0;

        for (int i = 0; i < repuestosPendientes.Length; i++)
        {
            Repuesto repuesto = Repuesto.GetNombre(repuestosPendientes[i]);
            decimal valor = 0;
            try { valor = Convert.ToDecimal(preciorepuestos[i], CultureInfo.InvariantCulture); } catch { }
            if (valor == 0)
                valor = repuesto.Valor;
            if (valor == 0)
                throw new Exception("Price not found");
            total += valor;
            text += string.Format("{0}<b class='pull-right'>{1:C0}</b><br/>", repuesto.Descripcion.Split(';')[0], valor);
        }
        if(total==0)
            throw new Exception("Price not found");
        text += string.Format("<hr style='margin: 1px'/><b>Total</b><b class='pull-right'>{0:C0}</b><br/>", total);
        
        return new MiscelaneosEx("Repuestos", text, 11);
    }

    public bool ValidateRecapcha() {
        try
        {
            string recaptchareponse = Request.Form["g-recaptcha-response"];
            if (string.IsNullOrEmpty(recaptchareponse))
            {
                return false;
            }

            HttpWebRequest httpWebRequest = (HttpWebRequest)HttpWebRequest.Create("https://www.google.com/recaptcha/api/siteverify");

            httpWebRequest.ContentType = "application/x-www-form-urlencoded";
            httpWebRequest.Method = "POST";
            using (Stream requestStream = httpWebRequest.GetRequestStream())
            {
                byte[] paramBytes = Encoding.UTF8.GetBytes(string.Format("secret={0}&response={1}&remoteip={2}", ConfigurationManager.AppSettings["RecapchaSecretKey"], recaptchareponse, Request.UserHostAddress));
                requestStream.Write(paramBytes, 0, paramBytes.Length);
            }
            //get response 
            WebResponse webResponse = httpWebRequest.GetResponse();
            //get result and release source 
            using (StreamReader myStreamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
            {
                dynamic response= JsonConvert.DeserializeObject(myStreamReader.ReadToEnd());
                return response!=null && response.success==true;
            }
        } catch { }
        return false;
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;

#if DEBUG
        PC.Visible=false;
#endif

        if (PC.Visible)
        {
            string sessionid = (string)ViewState["oldcaptcha"];
            string captchavalue = (string)Session[sessionid];
            if (!string.IsNullOrEmpty(captchavalue))
                Session.Remove(captchavalue);
            if (string.IsNullOrEmpty(sessionid) || string.IsNullOrEmpty(captchavalue) || captchavalue.ToLower() != TCaptcha.Text.ToLower())
            {
                RDatos.DataSource = null;
                RDatos.DataBind();
                PN.Visible = false;
                TCaptcha.Text = "";
                TCaptcha.Focus();
                LMensaje.Text = "Por favor realice la validación del Captcha.";
                return;
            }

            TCaptcha.Text = "";
            PC.Visible = false;
            R5.Visible = false;
            Session["captchacount"] = 0;
        } else {
            int count = 0;
            if (Session["captchacount"] != null)
                count= (int)Session["captchacount"];
            count++;
            Session["captchacount"] = count;
            if (count > 5)
            {
                PC.Visible = true;
                R5.Visible = true;
            }
        }
        ShowODS();
        // Response.Redirect("~/ODS/" + TODS.Text + "?f=" + Request.QueryString["f"]);
    }

    protected void BNotificar_Click(object sender, EventArgs e)
    {
        if (!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            Query query = new Query("notificaciones");

            query["ods"] = TODS.Text;
            query["email"] = TEmail.Text;

            conector.QueryMod(query.GetInsert(true));
        }
        LMensaje.Text = "Dirección " + TEmail.Text + " Registrada correctamente";
    }

    protected void BL_Click(object sender, EventArgs e)
    {
        // System.Threading.Thread.Sleep(3000);
        LL.Visible = false;
        BL.Visible = false;
        RF.Visible = true;

        LL2.Visible = false;
        BL2.Visible = false;
        RF2.Visible = true;
    }

    protected void BDocumento_Click(object sender, EventArgs e)
    {
        using (CConector conector = new CConector())
        {
            Query query = new Query("clienteods");

            query += "documento";

            string documento= conector.QueryString(query.GetSelect("ods={0}", null, Query.GetValor(ViewState["ods"])));
            if (documento == TDocumento.Text) { // ok

                ScriptManager.RegisterClientScriptBlock(UVD, typeof(string), "ovf", "setIMEI(" + Query.GetValor(ViewState["imei"]) + ");", true);
                BDocumento.Visible = false;
                PValidate.Visible = false;
                PFotos.Visible = true;

                PValidate2.Visible = false;
                PFotos2.Visible = true;
                return;
            }
        }
        System.Threading.Thread.Sleep(3000);
        ScriptManager.RegisterClientScriptBlock(UVD, typeof(string), "ovf", "setIMEI();alert('El numero de documento " + TDocumento.Text + " no coincide con la ODS');", true);
        TDocumento.Text = "";
    }
}