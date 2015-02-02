<%@ WebHandler Language="C#" Class="motorola_ingreso" %>

using System;
using System.IO;
using System.Web;
using System.Net;
using System.Text;
using System.Configuration;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text.RegularExpressions;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using SDG.SIT;


public class motorola_ingreso : IHttpHandler {
    // servidor de pruebas
    public const string MotorolaURLParent = "http://mototest.servicecentral.com/servicemanagerrr/";
    public const string MotorolaURL = "http://mototest.servicecentral.com/servicemanagerrr/Handlers/MASCCreate.ashx";
    // servidor de produccion.
    // public const string MotorolaURLParent = "http://moto.servicecentral.com/servicemanagerrr/";
    // public const string MotorolaURL = "http://moto.servicecentral.com/servicemanagerrr/Handlers/MASCCreate.ashx";
    public const string IdMarcaMotorola = "703";
    public const string FechaMinima = "2014-01-01";
    public const int MaxODS = 5;
    public const string DefaultCAC = "199"; // CAC interno.

    public class Repair {

        public string UserName { get; set; }
        public string Password { get; set; }
        public string Language { get; set; }
        public string MASCCode { get; set; }
        public string Complaint { get; set; }
        public string NoteText { get; set; }
        public string AccountNumber { get; set; }
        public bool IsCompany { get; set; }
        public string EmailAddress { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string MobilePhone { get; set; }
        public string Phone { get; set; }
        public string PreferredLanguage { get; set; }
        public bool IDEN { get; set; }
        public string POPReceiptNumber { get; set; }
        public string PurchaseDate { get; set; }
        public string Serial { get; set; }
        public string External_WO_Number { get; set; }
        public bool MailIn { get; set; }
        public string Priority { get; set; }
        public string SpecialHandlingNotes { get; set; }
        public string SpecialHandling { get; set; }
        public string AirCarrier { get; set; }
        public string MSN { get; set; }
        public string Model { get; set; }
        public string RedirectURL { get; set; }

        public Repair() {

            IDEN = false;
            IsCompany = false;
            AirCarrier = "CLP";
            Priority = "Normal";
            SpecialHandling = "Normal";
            PreferredLanguage = "es-ES";
            Language = "EN-en";
            Country = "Colombia";

            Zip = "";
            SpecialHandlingNotes = "";
            RedirectURL = "";
            Address2 = "";
            Address3 = "";
            Address4 = "";
        }
    }
    
    public class CreateData {

        public Repair Repair = new Repair();
    }
    
    public void ProcessRequest (HttpContext context) {
        context.Response.Buffer = false;
        context.Response.ContentType = "text/html";
        context.Response.Write("<html><body>");

        using (CConector conectorlectura = new CConector())
        using (CConector conector = new CConector()) {

            Query query = new Query("fechas");

            query += "fechas.id";

            MySqlDataReader reader = conectorlectura.Query(query.GetSelect("fechas.ingreso>{0} AND fechas.motorolaUpdate IS NULL AND telefono.modelo={1} LIMIT {2}", "LEFT JOIN telefono ON (telefono.id=fechas.id)", Query.GetValor(FechaMinima), IdMarcaMotorola, MaxODS));
            if (reader != null) {
                while (reader.Read()) {

                    if (ActualizarODS(context, conector, reader["id"].ToString())) 
                        conector.QueryMod("UPDATE fechas SET motorola=SYSDATE() WHERE id={0}", reader["id"].ToString());
                    context.Response.Write("<br/>");
                }
            }
            
        }
        
        context.Response.Write("</body></html>");
    }

    public string GetDepartamento(Conector conector,string ciudad) {

        string departamento= (string)Cache.Get("nc_" + ciudad);
        if (departamento==null) {
            departamento = conector.QueryString("SELECT descripcion FROM shared WHERE nReservado=1 AND nombre={0};", Query.GetValor(ciudad));
            Cache.Set("nc_" + ciudad, departamento);
        }
        return departamento;
    }


    public bool ActualizarODS(HttpContext context, Conector conector, string ods)
    {

        // elinamos los archivos con excepciones que tengamos
        string file = Path.Combine(ConfigurationManager.AppSettings["Path:MotorolaLogs"], "Create", ods + ".txt");
        if (File.Exists(file))
            File.Delete(file);

        CreateData rep = new CreateData();
        Repair info = rep.Repair;
        
        info.External_WO_Number = ods;
        
        info.UserName = "";
        info.Password = "";
        info.MASCCode = "";

        Query query = new Query("telefono");

        query += "esn";
        query += "shared.nombre";
        query += "propiedades";
        query += "numero";
        query += "compra";
        
        MySqlDataReader reader = conector.Query(query.GetSelect("telefono.id=" + ods, "LEFT JOIN shared ON (shared.id=telefono.modelo)"));
        if (reader != null && reader.Read())
        {
            string nombre = reader["esn"].ToString();
            string propiedades = reader["propiedades"].ToString();
            
            info.Serial = nombre.Trim(). Substring(nombre.Length - 15, 15);
            info.Model = reader["nombre"].ToString(); // modelo
            info.MobilePhone = reader["numero"].ToString();
            info.PurchaseDate = Query.GetFromMySQLDate(reader["compra"]);
            
            Regex regexMSN = new Regex("msn:(\\w+)", RegexOptions.IgnoreCase);
            Match match = regexMSN.Match(propiedades);
            if (match.Success) 
                info.MSN = match.Groups[1].Value;
        }

        query = new Query("empleados");

        query += "sucursal";

        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            Shared sucursal = Shared.Get(reader["sucursal"].ToString());
            info.MailIn = false;
            info.City = sucursal.Descripcion;
            info.State = GetDepartamento(conector, sucursal.Descripcion); // sucursal.Descripcion;
            if (string.IsNullOrEmpty(sucursal.szParametro1)) { // utilizamos el CAC interno por defecto.
                sucursal = Shared.Get(DefaultCAC);
                info.MailIn = true;
            }
            info.MASCCode = sucursal.szParametro1;
        }

        query = new Query("clienteods");

        query += "documento";
        query += "nombre";
        query += "telefono";
        query += "direccion";
        query += "email";
        
        reader = conector.Query(query.GetSelect("ods=" + ods));
        if (reader != null && reader.Read()) {

            info.EmailAddress = reader["email"].ToString();
            info.Phone = reader["telefono"].ToString();
            info.Address1 = reader["direccion"].ToString();
            string nombre= reader["nombre"].ToString();
            int pos= nombre.IndexOf(" ");
            info.FirstName = nombre.Substring(0, pos);
            if(pos!=-1)
                info.LastName = nombre.Substring(pos+1);
        }
        
        query = new Query("descripcion");

        query += "observacionesUsuario";
        query += "problema";
        
        reader = conector.Query(query.GetSelect("id=" + ods));
        if (reader != null && reader.Read())
        {
            info.NoteText = reader["observacionesUsuario"].ToString();
            int problema= Convert.ToInt32(reader["problema"]);
            // aqui hay un error
            // son problemas como este mas o menos S0001 o S0003/1, es necesario mapearlo
            info.Complaint = problema.ToString();
        }
        
        // desconocidos
        info.POPReceiptNumber = "";
        info.AccountNumber = "";

        Regex regex = new Regex("(<\\?xml.*?>| xmlns:(xs.=\".*\"))");
        string mensaje = regex.Replace(Serializar.SerializeXML(rep, false, false), "");

        string formContent = "CreateData=" + HttpUtility.UrlEncode(HttpUtility.HtmlEncode(mensaje));

        SaveFileLog(ods + ".xml", mensaje);
        bool retorno = false;

        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(MotorolaURL);
            request.Method = "POST";

            byte[] byteArray = Encoding.UTF8.GetBytes(formContent);
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteArray.Length;
            Stream dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
            WebResponse response = request.GetResponse();

            dataStream = response.GetResponseStream();
            StreamReader sreader = new StreamReader(dataStream);
            string responseFromServer = HttpUtility.UrlDecode(sreader.ReadToEnd());

            retorno = responseFromServer.ToLower().Contains("work order update successful") || responseFromServer.ToLower().Contains("success:");

            SaveFileLog((retorno ? "" : "e") + ods + ".html", responseFromServer.Replace("App_Themes/", MotorolaURLParent + "App_Themes/"));

            // retornamos siempre falso para que no actualice la informacion
            retorno = false;

            // context.Response.Write(responseFromServer);

            reader.Close();
            dataStream.Close();
            response.Close();
        }
        catch (Exception ex)
        {
            context.Response.Write(ex.ToString());
            SaveFileLog(ods + ".txt", ex.ToString() + "\n\n" + ex.StackTrace);
            return false;
        }

        return retorno;
    }

    public bool SaveFileLog(string file, string contenido)
    {

        file = Path.Combine(ConfigurationManager.AppSettings["Path:MotorolaLogs"], "Create", file);
        if (File.Exists(file))
            File.Delete(file);
        File.WriteAllText(file, contenido);
        return true;
    }
    
    public bool IsReusable {
        get {
            return false;
        }
    }

}