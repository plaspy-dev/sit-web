using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.Serialization.Formatters.Soap;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using System.Text.RegularExpressions;
using SDG.Componentes;
using System.Configuration;
using System.Net;
using System.Net.Security;
using System.IO;
using System.Text;
using System.Security.Cryptography.X509Certificates;

public class HuaweiUtils
{
    public static string EndPoint = ConfigurationManager.AppSettings["Huawei:EndPoint"];
    public static string UserCode = ConfigurationManager.AppSettings["Huawei:UserCode"];
    public static string Password = ConfigurationManager.AppSettings["Huawei:Password"];
    public static string OverrideItemCode = ConfigurationManager.AppSettings["Huawei:OverrideItemCode"];
    public static string OverrideModel = ConfigurationManager.AppSettings["Huawei:OverrideModel"];
    public static string OverrideMainBoard = ConfigurationManager.AppSettings["Huawei:OverrideMainBoard"];
    public static string IdMarca = "4448";
    public static string CodigoReparacionTarjeta = "301";
    public const int RemarkMaxLen = 400;
    /*
        689	Solucionado en Garantia
        690	Cambio de Servicio
        4940	Facturado
        5422	No Reproduce Falla
        6884	Accesorio Facturado
     */
    public static List<string> EstadosFinalesGarantia = new List<string>() { "689", "690", "4940", "5422", "6884" };

    public static Regex cleanXML = new Regex("(<\\?xml.*?>| xmlns:xs.=\\\".+\\\")", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public static Regex cleanXMLReponse = new Regex("<SOAP-ENV:Body>(.*)<\\/SOAP-ENV:Body>", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.Singleline);

    public static string GetSOAPFormat(object value, string operationID) {    

        string xml = string.Format(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:par=""http://www.tibco.com/namespaces/bc/2002/04/partyinfo.xsd"" xmlns:sch=""http://www.tibco.com/schemas/eNate/Schema/Schema.xsd"" >
                <soapenv:Header><par:PartyInfo><from><name>TCS</name></from><to><name>Huawei</name></to><operationID>TCS/ReceiveMessage/{0}</operationID><operationType>syncRequestResponse</operationType><transactionID>{0}001</transactionID></par:PartyInfo>
                </soapenv:Header>
                <soapenv:Body>{1}</soapenv:Body></soapenv:Envelope>"
            , operationID, cleanXML.Replace(Serializar.SerializeXML(value, false, false), ""));

        return xml;
    }

    private static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
    {
        return true;
    }

    public static string MakeRequest(INPUTDATAINFOUPLOAD request)
    {
        return MakeRequest(GetSOAPFormat(request, "QueryData"));
    }

    public static string MakeRequest(INPUTDATAINFO request)
    {
        return MakeRequest(GetSOAPFormat(request, "RepairData"));
    }

    public static string MakeRequest(string request) {

        HttpWebRequest httpWebRequest = (HttpWebRequest)HttpWebRequest.Create(EndPoint);

        if (EndPoint.StartsWith("https", StringComparison.OrdinalIgnoreCase))
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);

        }
        httpWebRequest.ContentType = "text/xml; charset=utf-8";
        httpWebRequest.Method = "POST";
        using (Stream requestStream = httpWebRequest.GetRequestStream())
        {
            byte[] paramBytes = Encoding.UTF8.GetBytes(request);
            requestStream.Write(paramBytes, 0, paramBytes.Length);
        }
        //get response 
        WebResponse webResponse = httpWebRequest.GetResponse();
        //get result and release source 
        using (StreamReader myStreamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
        {
            return myStreamReader.ReadToEnd();
        }
    }
}

[Serializable]
public class OUTPUTDATA {

    public string UPLOADID { get; set; }
    public int RETURNCODE { get; set; }
    public string RETURNDESCRIPTION { get; set; }
}

[Serializable]
public class INPUTDATAINFO
{
    public INPUTDATAINFOUserInfo UserInfo { get; set; }
    public INPUTDATAINFOIMPORTINFO IMPORTINFO { get; set; }
    public INPUTDATAINFO() {
        UserInfo = new INPUTDATAINFOUserInfo("0");
        IMPORTINFO = new INPUTDATAINFOIMPORTINFO();
    }
}

[Serializable]
public class INPUTDATAINFOUserInfo
{
    public INPUTDATAINFOUserInfo() {
        UserCode = HuaweiUtils.UserCode;
        Password = HuaweiUtils.Password;
    }
    public INPUTDATAINFOUserInfo(string billType) : this() {
        BillType = billType;
    }
    public string UserCode { get; set; }
    public string Password { get; set; }
    public string BillType { get; set; }
}

[Serializable]
public class INPUTDATAINFOIMPORTINFO
{
    public string USERJOB { get; set; }
    public string PURCHASECUSTOMER { get; set; }
    public string BUYPHONEMOBILE { get; set; }
    public string BUYPHONETEL { get; set; }
    public string CUSTOMERTYPE { get; set; }
    public string CUSTOMERNAME { get; set; }
    public string CONTACTPHONEMOBILE { get; set; }
    public string CONTACTPHONETEL { get; set; }
    public string OPERATORNAME { get; set; }
    public string PURCHASEDATE { get; set; }
    public string ACCEPTDATE { get; set; }
    public string FINISHDATE { get; set; }
    public string TAKEDATE { get; set; }
    public string INVOICECODE { get; set; }
    public string PRODUCTMODEL { get; set; }
    public string ITEMCODE { get; set; }
    public string PSID { get; set; }
    public string SN { get; set; }
    public string WITHCHARGER { get; set; }
    public string WITHBATTERY { get; set; }
    public string ACCESSORIES { get; set; }
    public string CUSTOMERFAULTDESCRIPTION { get; set; }
    public string CUSTOMERFAULT { get; set; }
    public string FAULT1 { get; set; }
    public string FAULT2 { get; set; }
    public string FAULT3 { get; set; }
    public string FAULTOTHERS { get; set; }
    public string WARRANTYDETAIL { get; set; }
    public string DEALWAY { get; set; }
    public string REPAIRWAY { get; set; }
    public string SPARECODE1 { get; set; }
    public string SPARENUM1 { get; set; }
    public string SPARESN1 { get; set; }
    public string SPARENEWSN1 { get; set; }
    public string SPARECODE2 { get; set; }
    public string SPARENUM2 { get; set; }
    public string SPARESN2 { get; set; }
    public string SPARENEWSN2 { get; set; }
    public string SPARECODE3 { get; set; }
    public string SPARENUM3 { get; set; }
    public string SPARESN3 { get; set; }
    public string SPARENEWSN3 { get; set; }
    public string JOINTINGDEPICT { get; set; }
    public string NEWPSID { get; set; }
    public string NEWSN { get; set; }
    public string BOARDITEMCODE { get; set; }
    public string NEWITEMCODE { get; set; }
    public string REPAIRENGINEER { get; set; }
    public string REMARK { get; set; }
}

[Serializable]
public class OUTPUTDATAINFO
{
    public string IMPORTID { get; set; }
    public int RETURNCODE { get; set; }
    public string RETURNDESCRIPTION { get; set; }
    public string USERCODE { get; set; }
    public byte SUMNUM { get; set; }
    public byte FAILNUM { get; set; }
    public string IMPORTTDATE { get; set; }
    public DATAINFOJOBRESULT JOBRESULT { get; set; }
}

[Serializable]
public class DATAINFOJOBRESULT
{
    public uint USERJOB { get; set; }
    public ulong PSID { get; set; }
    public string ACCEPTDATE { get; set; }
    public string PRODUCTMODEL { get; set; }
    public byte RESULT { get; set; }
    public string CAUSATION { get; set; }
}


[Serializable]
[XmlRoot(ElementName = "INPUTDATAINFO")]
public class INPUTDATAINFOUPLOAD
{
    public INPUTDATAINFOUserInfo UserInfo { get; set; }
    public string UPLOADID { get; set; }
    public INPUTDATAINFOUPLOAD() {
        UserInfo = new INPUTDATAINFOUserInfo();
    }
}

[Serializable]
[XmlRoot(ElementName = "DATAINFO")]
public class OUTPUTDATAINFOUPLOAD: OUTPUTDATAINFO { }