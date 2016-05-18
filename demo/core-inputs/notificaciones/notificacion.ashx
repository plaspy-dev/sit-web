<%@ WebHandler Language="C#" Class="notificacion" %>

using System;
using System.Web;
using System.Text;
using System.IO;
using System.Configuration;
using System.Net.Mail;
using MySql.Data.MySqlClient;
using SDG.Componentes;

public class notificacion : IHttpHandler {

    protected StringBuilder PlantillaTemplate;
        
    public void ProcessRequest (HttpContext context) {
        context.Server.ScriptTimeout = Configuracion.CONSULTA_TIMEOUT * 4;
        context.Response.Buffer = false;
        context.Response.ContentType = "text/html";
        context.Response.Write("<html><body>");
        
        using (StreamReader readerIngreso = new StreamReader(context.Server.MapPath("~/notificaciones/plantillas/template.htm"), System.Text.ASCIIEncoding.UTF7))
        {
            PlantillaTemplate = new StringBuilder(readerIngreso.ReadToEnd());
            readerIngreso.Close();
        }

        /*SendMail(context, "3000000142", "operador@example.invalid", "contacto@example.invalid");
        return;*/
        
        using (CConector conector = new CConector())
        using (CConector conectorLectura = new CConector())
        {
            // verificamos los telefonos blackberry que estan listos
            Query queryBlackberry = new Query("notificacionesb");
            Query query = new Query("telefono");

            query["ods"] = "telefono.id";
            query += "clienteods.email";

            context.Response.Write(string.Format("<b>Verificando BlackBerry</b><br/>"));
            
            MySqlDataReader reader = conectorLectura.Query(query.GetSelect("modelo.parametro1=6057 AND telefono.notificacion IS NULL"
                , @"LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
LEFT JOIN clienteods ON (clienteods.ods=telefono.id)"));
            query.Clean();
            if (reader != null) {
                while (reader.Read()) {

                    string mail = reader["email"].ToString().Trim();
                    string ods = reader["ods"].ToString();

                    if (Notificaciones.IsValidEmail(mail))
                    {
                        if (Notificaciones.IsAvailable(conector, ods))
                        {
                            query["notificacion"] = "SYSDATE()";
                            conector.QueryMod(query.GetUpdate("id={0}", ods));
                            
                            queryBlackberry["ods"]=ods;
                            queryBlackberry["email"]=mail;
                            queryBlackberry["notificacion"]="SYSDATE()";
                            conector.QueryMod(queryBlackberry.GetInsert());
                        }
                    }
                    else
                    { // omitimos a los que tienen el correo mal escrito
                        query["notificacion"] = "0000-00-00 00:00:00";
                        conector.QueryMod(query.GetUpdate("id={0}", ods));
                    }
                }
            }


            context.Response.Write(string.Format("<b>Notificando página web</b><br/>"));
            
            query = new Query("notificaciones");

            query += "ods";
            query += "email";

            // notificaciones de la pagina web
            GenerarNotificaciones(context, conector,
                conectorLectura.Query(query.GetSelect("envio IS NULL")), query, "envio", ConfigurationManager.AppSettings["notificaciones.copiaNotificacion"], "ods");
            
            context.Response.Write(string.Format("<b>Notificando Samsung</b><br/>"));
            
            query = new Query("telefono");

            query["ods"]= "telefono.id";
            query += "clienteods.email";

            // samsung
            GenerarNotificaciones(context, conector
                , conectorLectura.Query(query.GetSelect("modelo.parametro1=706 AND telefono.notificacion IS NULL"
                , @"LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
LEFT JOIN clienteods ON (clienteods.ods=telefono.id)")), query, "notificacion", ConfigurationManager.AppSettings["notificaciones.copiaNotificacion"], "id");


            context.Response.Write(string.Format("<b>Notificando BlackBerry</b><br/>"));
            query = new Query("notificacionesb");

            query += "ods";
            query += "email";
            // blackberry
            GenerarNotificaciones(context, conector,
                conectorLectura.Query(query.GetSelect("notificacionreal IS NULL AND SYSDATE()>DATE_ADD(notificacion, INTERVAL 36 HOUR)"))
                , query, "notificacionreal", ConfigurationManager.AppSettings["notificaciones.copiaNotificacion"], "ods");


            context.Response.Write(string.Format("<b>Revisando correcciones</b><br/>"));

            query = new Query("telefono");

            query["ods"] = "telefono.id";
            query += "clienteods.email";

            // correcciones de las ODS
            using (StreamReader readerIngreso = new StreamReader(context.Server.MapPath("~/notificaciones/plantillas/reversar.htm"), System.Text.ASCIIEncoding.UTF7))
            {
                PlantillaTemplate = new StringBuilder(readerIngreso.ReadToEnd());
                readerIngreso.Close();
            }
            
            reader = conectorLectura.Query(query.GetSelect("telefono.notificacion IS NOT NULL AND telefono.notificacion>=DATE_ADD(SYSDATE(), INTERVAL -7 DAY)"
                , @"LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
LEFT JOIN clienteods ON (clienteods.ods=telefono.id)"));

            query.Clean();
            if (reader != null) {
                while (reader.Read()) {
                    
                    string mail = reader["email"].ToString().Trim();
                    string ods = reader["ods"].ToString();
                    if (!Notificaciones.IsAvailable(conector, ods)) {
                        query["notificacion"] = null;
                        conector.QueryMod(query.GetUpdate("id={0}", ods));
                        string notificacion= conector.QueryString("SELECT notificacionreal FROM notificacionesb WHERE ods={0} AND notificacionreal IS NOT NULL AND notificacionreal!='0000-00-00 00:00:00'", ods);
                        if (!string.IsNullOrEmpty(notificacion)) { 
                         
                            // notificamos a todos que hay un error en la notificaicon   
                            SendFixedMail(context, ods, mail);
                            SendFixedMail(context, ods, ConfigurationManager.AppSettings["notificaciones.reversar"], notificacion, mail);
                        }
                        conector.QueryMod("DELETE FROM notificacionesb WHERE ods={0}", false, ods);
                    }
                }
            }
        }
        context.Response.Write("</body></html>");
    }

    bool SendFixedMail(HttpContext context, string ods, string mail, string fechanotificacion="", string mailOriginal="")
    {
        StringBuilderEx plantilla = new StringBuilderEx(PlantillaTemplate.ToString());
        plantilla.Replace("%ods%", ods).Replace("%correo%", mailOriginal).Replace("%fecha%", fechanotificacion);

        try
        {
            // enviamos la alerta
            MailMessage msg = new MailMessage();
            msg.From = new MailAddress("no-responder@OrganizationExample21.com", "OrganizationExample21");
            foreach (string mailaddress in mail.Split(',', ';'))
                msg.To.Add(new MailAddress(mail));

            msg.Subject = "Cambio de estado ODS";
            msg.IsBodyHtml = true;

            msg.Body = plantilla.ToString();

            // build message contents 
            using (SmtpClient smtpclient = new SmtpClient())
            {
                smtpclient.EnableSsl = smtpclient.Port == 587 || smtpclient.Port == 465;
                smtpclient.Send(msg);
            }
            context.Response.Write(string.Format("Notificado: {0}, {1}.<br/>", ods, mail));
            return true;
        } catch (Exception ex) {
            string error = string.Format("Error enviando a {1} ({2}): {0}<br/>", ex.Message, ods, mail);
            context.Response.Write(error);
            Logs.Write(error);
            return false;
        }
    }
    
    bool GenerarNotificaciones(HttpContext context, CConector conector, MySqlDataReader reader, Query query, string nombreVariable, string copiaOculta, string idTabla) {

        query.Clean();
        
        if (reader != null)
        {
            while (reader.Read())
            {
                string mail = reader["email"].ToString().Trim();
                string ods = reader["ods"].ToString();

                if (Notificaciones.IsValidEmail(mail))
                {
                    if (Notificaciones.IsAvailable(conector, ods))
                    {
                        query[nombreVariable] = "SYSDATE()";
                        conector.QueryMod(query.GetUpdate("{1}={0}", ods, idTabla));
                        SendMail(context, ods, mail, copiaOculta);
                    }
                }
                else
                { // omitimos a los que tienen el correo mal escrito
                    query[nombreVariable] = "0000-00-00 00:00:00";
                    conector.QueryMod(query.GetUpdate("{1}={0}", ods, idTabla));
                }
            }
            return true;
        }
        return false;
    }
    
    bool SendMail(HttpContext context, string ods,string mail, string copiaOculta) {

        StringBuilderEx plantilla = new StringBuilderEx(PlantillaTemplate.ToString());
        plantilla.Replace("%ods%", ods);

        try
        {
            // enviamos la alerta
            MailMessage msg = new MailMessage();
            msg.From = new MailAddress("no-responder@OrganizationExample21.com", "OrganizationExample21");
            msg.To.Add(new MailAddress(mail));
            foreach (string mailaddress in copiaOculta.Split(',', ';'))
                msg.Bcc.Add(new MailAddress(mailaddress));

            msg.Subject = "Su teléfono esta listo";
            msg.IsBodyHtml = true;

            msg.Body = plantilla.ToString();

            // build message contents 
            using (SmtpClient smtpclient = new SmtpClient())
            {
                smtpclient.EnableSsl = smtpclient.Port == 587 || smtpclient.Port == 465;
                smtpclient.Send(msg);
            }
            context.Response.Write(string.Format("Notificado: {0}, {1}.<br/>", ods, mail));
            return true;
        }
        catch (Exception ex)
        {
            string error = string.Format("Error enviando a {1} ({2}): {0}<br/>", ex.Message, ods, mail);
            context.Response.Write(error);
            Logs.Write(error);
            return false;
        }
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}