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
using System.Data.SqlClient;

public class HuaweiUtils
{
    public static string EndPoint = ConfigurationManager.AppSettings["Huawei:EndPoint"];
    public static string UserCode = ConfigurationManager.AppSettings["Huawei:UserCode"];
    public static string Password = ConfigurationManager.AppSettings["Huawei:Password"];
    public static string OverrideItemCode = ConfigurationManager.AppSettings["Huawei:OverrideItemCode"];
    public static string OverrideModel = ConfigurationManager.AppSettings["Huawei:OverrideModel"];
    public static string OverrideMainBoard = ConfigurationManager.AppSettings["Huawei:OverrideMainBoard"];
    public static List<string> ModelosAIW2= string.IsNullOrEmpty(ConfigurationManager.AppSettings["Huawei:ModelosAIW2"])
                                            ? new List<string>()
                                            : ConfigurationManager.AppSettings["Huawei:ModelosAIW2"].Split(',').ToList();
    public static string IdMarca = "4448";
    public static string CodigoReparacionTarjeta = "301";
    public static string CodigoCambioEquipo = "118A";
    public const int RemarkMaxLen = 400;
    public const string CodigoReparacionActualizacionSoftware = "105";
    /*
        689	Solucionado en Garantia
        690	Cambio de Servicio
        4940	Facturado
        5422	No Reproduce Falla
        6884	Accesorio Facturado
     */
    public static List<string> EstadosFinalesGarantia = new List<string>() { "689", "690", "4940", "5422", "6884" };
    public static List<string> EstadosFinalesFacturado = new List<string>() { "4940", "6884" };
    public static List<string> EstadosPendientes = new List<string>() { "17752", "23549" };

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

    public static string AddRepairWay(string repairway, string repair)
    {
        if (string.IsNullOrEmpty(repairway))
            return repair;
        if (repairway.Contains(repair))
            return repairway;
        return repairway + "&" + repair;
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
            httpWebRequest.ServerCertificateValidationCallback= new RemoteCertificateValidationCallback(CheckValidationResult);
            /*ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);*/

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

    public static bool GetItemCodeByIMEI(string imei, out string newitemcode, out string boarditemcode) {

        newitemcode = null;
        boarditemcode = null;

        if (string.IsNullOrEmpty(imei))
            return false;

        using (CConectorMS conector = new CConectorMS())
        {
            Query query = new Query("t479_cm_movto_seriales");

            // query += "f350_id_co";
            // query += "f350_id_tipo_docto";
            // query += "f350_consec_docto";
            // query += "f350_fecha";
            query += "TOP 1 f120_id";
            query += "f121_id_ext1_detalle";
            query += "f121_id_ext2_detalle";
            // query += "f120_descripcion";
            query += "f117_descripcion";
            query += "f119_descripcion";

            SqlDataReader reader = conector.Query(query.GetSelect("f417_id={0} ORDER BY f350_fecha", @"inner join dbo.t470_cm_movto_invent on f470_rowid = f479_rowid_movto_inv
inner join dbo.t350_co_docto_contable on f470_rowid_docto = f350_rowid
inner join t417_cm_seriales on f417_rowid = f479_rowid_serial
inner join [dbo].[t121_mc_items_extensiones] on [f121_rowid] = f417_rowid_item_ext
inner join [dbo].[t120_mc_items] on [f120_rowid] = [f121_rowid_item]
LEFT JOIN t117_mc_extensiones1_detalle AS ext1 
				ON [t121_mc_items_extensiones].f121_id_extension1 = ext1.f117_id_extension1 
				AND [t121_mc_items_extensiones].f121_id_ext1_detalle = ext1.f117_id 
LEFT JOIN t119_mc_extensiones2_detalle AS ext2 
	ON [t121_mc_items_extensiones].f121_id_ext2_detalle = ext2.f119_id 
	AND [t121_mc_items_extensiones].f121_id_extension2 = ext2.f119_id_extension2 
", Query.GetValor(imei)));
            if (reader != null && reader.Read())
            {
                Shared modelo = Shared.GetModeloUNOE(reader["f120_id"].ToString());
                string[] codigos = modelo.szParametro3.Split(';'); // Es un cambio de telefono y // DEVICE_CODE;BOARD_CODE;HOST_CODE

                if (!string.IsNullOrEmpty(modelo.Id))
                {
                    try {
                        // 001 Equipos
                        // 002 Transceiver
                        // 003 Board
                        string colorName = reader["f117_descripcion"].ToString().ToLower().Trim();
                        Shared color = Shared.GetColores(modelo.Id).Find(x => x.Descripcion.ToLower().Trim() == colorName);
                        string []colorCodes = null;
                        if (color != null)
                            colorCodes = color.szParametro1.Split(';');

                        switch (reader["f121_id_ext1_detalle"].ToString().Trim())
                        {
                            case "001": // Equipos
                                boarditemcode = null; // ???
                                newitemcode = codigos[2];
                                if (colorCodes != null && colorCodes.Length > 1 && !string.IsNullOrEmpty(colorCodes[1]))
                                    newitemcode = colorCodes[1];
                                break;
                            case "002": // Transceiver, es el equipo
                                newitemcode = codigos[0];
                                if (colorCodes != null && colorCodes.Length > 0 && !string.IsNullOrEmpty(colorCodes[0]))
                                    newitemcode = colorCodes[0];
                                break;
                            case "003": // Board
                                boarditemcode =
                                newitemcode = codigos[1];
                                return !string.IsNullOrEmpty(newitemcode);
                        }
                        return !string.IsNullOrEmpty(newitemcode);
                    } catch { }
                }
            }
        }
        return false;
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