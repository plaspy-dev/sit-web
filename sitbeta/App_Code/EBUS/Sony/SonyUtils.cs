using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using System.Text.RegularExpressions;

public class SonyUtils
{
    public static string SonyId = "700";
    public static string EndPoint = ConfigurationManager.AppSettings["Sony:EndPoint"];
    public static string UserName= ConfigurationManager.AppSettings["Sony:UserCode"];
    public static string Password = ConfigurationManager.AppSettings["Sony:Password"];
    public static string CreateHttpUser = ConfigurationManager.AppSettings["Sony:CreateHttpUser"];
    public static string CreateHttpPassword = ConfigurationManager.AppSettings["Sony:CreateHttpPassword"];
    public static string UpdateHttpUser = ConfigurationManager.AppSettings["Sony:UpdateHttpUser"];
    public static string UpdateHttpPassword = ConfigurationManager.AppSettings["Sony:UpdateHttpPassword"];
    public static string ProcessHttpUser = ConfigurationManager.AppSettings["Sony:ProcessHttpUser"];
    public static string ProcessHttpPassword = ConfigurationManager.AppSettings["Sony:ProcessHttpPassword"];
    public static string SFTPServer = ConfigurationManager.AppSettings["Sony:SFTPServer"];
    public static string SFTPUser = ConfigurationManager.AppSettings["Sony:SFTPUser"];
    public static string SFTPPassword = ConfigurationManager.AppSettings["Sony:SFTPPassword"];
    public static string SFTPPath = ConfigurationManager.AppSettings["Sony:SFTPPath"];
    public static string Environment = ConfigurationManager.AppSettings["Sony:Environment"];
    public static Regex RegexFault = new Regex(@"([a-z]+)(\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
    {
        return true;
    }

    public static T DesSerializeXML<T>(string variable)
    {
        if (!string.IsNullOrEmpty(variable))
        {
            StringReader builder = new StringReader(variable);
            XmlSerializer s = new XmlSerializer(typeof(T));
            return (T)s.Deserialize(builder);
        }
        return default(T);
    }

    public class Utf8StringWriter : StringWriter
    {
        // Use UTF8 encoding but write no BOM to the wire
        public override Encoding Encoding
        {
            get { return new UTF8Encoding(false); } // in real code I'll cache this encoding.
        }
        public Utf8StringWriter() { }
        public Utf8StringWriter(StringBuilder sb) : base(sb) { }
    }

    public static string SerializeXML(object objeto) {

        XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
        ns.Add("cac", "urn:com:ebuilder:ubleb:common:cac");
        ns.Add("cbc", "urn:com:ebuilder:ubleb:common:cbc");

        StringBuilder builder = new StringBuilder();
        XmlSerializer s = new XmlSerializer(objeto.GetType());
        using (Utf8StringWriter writer = new Utf8StringWriter(builder))
        {
            s.Serialize(writer, objeto, ns);
        }
        string myXml = builder.ToString();
        // limipiamos las cadenas con xsi:nil que estan vacias
        Regex regex = new Regex(@"<[\w]+(\:\w+)? \w+:nil=""true"".*\/>", RegexOptions.Multiline);
        myXml = regex.Replace(myXml, "");
        regex = new Regex(@">\s*<");
        myXml = regex.Replace(myXml, "><");

        return myXml;
    }

    public enum Operations {
        createreturn,
        updateevent,
        processreturn
    }

    /*Table 4 – Claim types
    * WARRANTY	Used for warranty claims.
    NON-WARRANTY	Where the product was sold, also known as retailer, market unit.
    DOA	Dead On Arrival.
    ELF	Early Life Failure.
    INSURANCE	Used when the claim is used with an insurance. 
    WARRANTY-DOA	Warranty claim raised for a DOA.
    EXTENDEDWARRANTY	Used when the product has an extended warranty.
    */
    public static string GetClaimType(int condiciondeingreso, string ProcessOutcome) {

        if (ProcessOutcome == "GENERATE_QUOTE")
            return "NON-WARRANTY";
        if ((condiciondeingreso & 1) == 1)
        {
            return "NON-WARRANTY";
        }
        else if ((condiciondeingreso & 2) == 2)
        {
            return "WARRANTY";
        }
        else if ((condiciondeingreso & 8) == 8 || (condiciondeingreso & 16) == 16)
        {
            return "WARRANTY-DOA";
        }
        else if ((condiciondeingreso & 32) == 32)
        {
            return "INSURANCE";
        }
        return null;
    }
    public static string MakeRequest(string request, Operations operation)
    {
        string encoded = "";
        string url = EndPoint + operation.ToString();
        switch (operation) {
            case Operations.createreturn:
                encoded = Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(CreateHttpUser + ":" + CreateHttpPassword));
                break;
            case Operations.updateevent:
                encoded = Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(UpdateHttpUser + ":" + UpdateHttpPassword));
                break;
            case Operations.processreturn:
                encoded = Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(ProcessHttpUser + ":" + ProcessHttpPassword));
                url= url.Replace("/test/rest/", "/test/services/rest/");
                break;
        }

        HttpWebRequest httpWebRequest = (HttpWebRequest)HttpWebRequest.Create(url);

        if (EndPoint.StartsWith("https", StringComparison.OrdinalIgnoreCase))
        {
            httpWebRequest.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);
            /*ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);*/
        }
        httpWebRequest.ContentType = "application/xml";
        httpWebRequest.Method = "POST";

        httpWebRequest.Headers.Add("Authorization", "Basic " + encoded);

        using (Stream requestStream = httpWebRequest.GetRequestStream())
        {
            byte[] paramBytes = Encoding.UTF8.GetBytes(request);
            requestStream.Write(paramBytes, 0, paramBytes.Length);
        }
        //get response 
        HttpWebResponse response = null;
        try
        {
            response=(HttpWebResponse) httpWebRequest.GetResponse();
        } catch (WebException we) {
            response = (HttpWebResponse)we.Response;
            if (response.StatusCode != HttpStatusCode.BadRequest && response.StatusCode!=HttpStatusCode.Unauthorized)
                throw we;
        }
        //get result and release source 
        using (StreamReader myStreamReader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
        {
            return myStreamReader.ReadToEnd();
        }
    }
}