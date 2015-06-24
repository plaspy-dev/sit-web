<%@ WebHandler Language="C#" Class="regionales" %>

using System;
using System.Web;
using System.Text;
using System.IO;
using System.Configuration;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using System.Net.Mail;

public class regionales : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        
        context.Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT * 2000;
        context.Response.Buffer = false;
        context.Response.ContentType = "text/html";
        context.Response.Write("<html><body>");
        
        using (CConector conector = new CConector())
        using (CConector conector2 = new CConector())
        {
            ProceesRegionales(context, conector, conector2);
        }
        
        context.Response.Write("</body></html>");
    }

    public int ProcessIngresos(HttpContext context, CConector conector2, StringBuilder plantillaInicial, string sucursal, string nombre, string correos) {

        int total = 0;

        StringBuilder resultado = new StringBuilder();
        Query queryIngreso = new Query("fechas");

        queryIngreso["imei"] = "telefono.esn";
        queryIngreso["modelo"] = "modelo.nombre";
        queryIngreso["ods"] = "fechas.id";
        queryIngreso["guia"] = "movimiento.guia";
        queryIngreso["inconsistencia"] = "CONCAT(inconsistencia.nombre,': ',IFNULL(descripcion.observaciones,''))";
        
        MySqlDataReader reader2 = conector2.Query(
            queryIngreso.GetSelect("DATE(fechas.ingreso)=DATE(SYSDATE()) AND empleados.sucursal={0} AND TRIM(clienteods.email)={1}"
                                , @"LEFT JOIN empleados ON (empleados.id=fechas.id) 
                                                LEFT JOIN clienteods ON (clienteods.ods=fechas.id) 
                                                LEFT JOIN telefono ON (telefono.id=fechas.id) 
                                                LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo) 
                                                LEFT JOIN movimiento ON (movimiento.id=fechas.id) 
                                                LEFT JOIN descripcion ON (descripcion.id=fechas.id) 
                                                LEFT JOIN shared AS inconsistencia ON (inconsistencia.id=descripcion.inconsistencia)"
                                , Query.GetValor(sucursal), Query.GetValor(nombre)));
        if (reader2 != null)
        {
            while (reader2.Read())
            {
                total++;
                resultado.Append("<tr>");
                resultado.AppendFormat("<td>{0}</td>", reader2["imei"].ToString());
                resultado.AppendFormat("<td style='white-space: nowrap;'>{0}</td>", reader2["modelo"].ToString());
                resultado.AppendFormat("<td><a href='http://org-21.example.test/ods.php?ods={0}'>{0}</a></td>", reader2["ods"].ToString());
                resultado.AppendFormat("<td>{0}</td>", reader2["guia"].ToString());
                resultado.AppendFormat("<td>{0}</td>", reader2["inconsistencia"].ToString());
                resultado.Append("</tr>");
            }
        }
        if (total > 0)
        {
            StringBuilderEx plantilla = new StringBuilderEx(plantillaInicial.ToString());
            plantilla.Replace("$LRegional$", nombre)
                .Replace("$GIngreso$", resultado.ToString());
            try
            {
                // enviamos la alerta
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress("contacto.regionales@OrganizationExample21.com", "Contacto regionales");
                foreach (string mailaddress in correos.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)) // agregamos todas las cuentas de correo que tengan que ver con esta cuenta
                    msg.To.Add(new MailAddress(mailaddress));
                foreach (string mailaddress in ConfigurationManager.AppSettings["notificaciones.copiaIngresos"].Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    msg.Bcc.Add(new MailAddress(mailaddress));
                
                msg.Subject = "Notificación automática de recepción de equipos";
                msg.IsBodyHtml = true;

                msg.Body = plantilla.ToString();

                // build message contents 
                using (SmtpClient smtpclient = new SmtpClient())
                {
                    smtpclient.EnableSsl = smtpclient.Port == 587 || smtpclient.Port == 465;
                    smtpclient.Send(msg);
                }
                context.Response.Write(string.Format("Ingresados: {0}, {1}.<br/>", nombre, total));
            } catch (Exception ex) {
                string error = string.Format("Error enviando a {1} ({2}): {0}", ex.Message, nombre, correos);
                context.Response.Write(error);
                Logs.Write(error);
            }
            System.Threading.Thread.Sleep(1000); // esto es por el limite de correos que se pueden enviar por segundo
        }
        return total;
    }
    
    public int ProcessEnvios(HttpContext context, CConector conector2, StringBuilder plantillaInicial, string sucursal, string nombre, string correos) {

        int total = 0;

        StringBuilder resultado = new StringBuilder();
        Query queryIngreso = new Query("movimiento");

        queryIngreso["imei"] = "telefono.esn";
        queryIngreso["modelo"] = "modelo.nombre";
        queryIngreso["ods"] = "movimiento.id";
        queryIngreso["guia"] = "movimiento.guiaf";
        
        MySqlDataReader reader2 = conector2.Query(
            queryIngreso.GetSelect("DATE(movimiento.llegadaf)=DATE(SYSDATE()) AND empleados.sucursal={0} AND TRIM(clienteods.email)={1}"
                                , @"LEFT JOIN empleados ON (empleados.id=movimiento.id) 
                                    LEFT JOIN fechas ON (fechas.id=movimiento.id) 
                                    LEFT JOIN clienteods ON (clienteods.ods=movimiento.id) 
                                    LEFT JOIN telefono ON (telefono.id=movimiento.id) 
                                    LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)"
                                , Query.GetValor(sucursal), Query.GetValor(nombre)));
        if (reader2!=null)
        {
            while (reader2.Read())
            {
                total++;
                resultado.Append("<tr>");
                resultado.AppendFormat("<td>{0}</td>", reader2["imei"].ToString());
                resultado.AppendFormat("<td style='white-space: nowrap;'>{0}</td>", reader2["modelo"].ToString());
                resultado.AppendFormat("<td><a href='http://org-21.example.test/ods.php?ods={0}'>{0}</a></td>", reader2["ods"].ToString());
                resultado.AppendFormat("<td>{0}</td>", reader2["guia"].ToString());
                resultado.Append("</tr>");
            }
        }
        if (total > 0)
        {
            StringBuilderEx plantilla = new StringBuilderEx(plantillaInicial.ToString());
            plantilla.Replace("$LRegional$", nombre)
                .Replace("$GEnvio$", resultado.ToString());
            try
            {
                // enviamos la alerta
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress("contacto.regionales@OrganizationExample21.com", "Contacto regionales");
                foreach (string mailaddress in correos.Split(new char[] { ',', ';'}, StringSplitOptions.RemoveEmptyEntries)) // agregamos todas las cuentas de correo que tengan que ver con esta cuenta
                    msg.To.Add(new MailAddress(mailaddress));
                foreach (string mailaddress in ConfigurationManager.AppSettings["notificaciones.copiaEnvios"].Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    msg.Bcc.Add(new MailAddress(mailaddress));
                
                msg.Subject = "Prealerta de envio equipos";
                msg.IsBodyHtml = true;

                msg.Body = plantilla.ToString();

                // build message contents 
                using (SmtpClient smtpclient = new SmtpClient())
                {
                    smtpclient.EnableSsl = smtpclient.Port == 587 || smtpclient.Port == 465;
                    smtpclient.Send(msg);
                }
                context.Response.Write(string.Format("Enviados: {0}, {1}.<br/>", nombre, total));
            } catch (Exception ex) {
                string error = string.Format("Error enviando a {1} ({2}): {0}", ex.Message, nombre, correos);
                context.Response.Write(error);
                Logs.Write(error);
            }
            System.Threading.Thread.Sleep(1000); // esto es por el limite de correos que se pueden enviar por segundo
        }
        return total;
    }

    public void ProceesRegionales(HttpContext context, CConector conector, CConector conector2) {

        StringBuilder plantillaIngreso,plantillaEnvio;
        using (StreamReader readerIngreso = new StreamReader(context.Server.MapPath("~/notificaciones/plantillas/llegada.html"), System.Text.ASCIIEncoding.UTF7))
        {
            plantillaIngreso = new StringBuilder(readerIngreso.ReadToEnd());
            readerIngreso.Close();
        }
        using (StreamReader readerEnvio = new StreamReader(context.Server.MapPath("~/notificaciones/plantillas/envio.html"), System.Text.ASCIIEncoding.UTF7))
        {
            plantillaEnvio = new StringBuilder(readerEnvio.ReadToEnd());
            readerEnvio.Close();
        }

        Query query = new Query("shared");

        query += "nombre";
        query += "descripcion";
        query += "parametro1";
        
        MySqlDataReader reader = conector.Query(query.GetSelect("nReservado=27 AND (szReservado IS NULL OR szReservado!=-1)"));
        if (reader != null)
        {
            while (reader.Read())
            {
                ProcessIngresos(context, conector2, plantillaIngreso, reader["parametro1"].ToString(), reader["nombre"].ToString(), reader["descripcion"].ToString());
                ProcessEnvios(context, conector2, plantillaEnvio, reader["parametro1"].ToString(), reader["nombre"].ToString(), reader["descripcion"].ToString());
            }
        }
    }
        
    public bool IsReusable {
        get {
            return false;
        }
    }

}