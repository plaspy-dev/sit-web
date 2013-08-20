using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Conector de servicios entre AMDOCS y SIT
/// </summary>
[WebService(Namespace = "http://org-21.example.test/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]

// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
[System.Web.Script.Services.ScriptService]
public class amdocs : System.Web.Services.WebService {

    public class FlexibleAttributeVO {
        public string FlexAttrName { get; set; }
        public string FlexAttriValue { get; set; }
    }
    public class AdditionalAttributeVO
    {
        public string AttrName { get; set; }
        public string AttriValue { get; set; }
    }
    public class ResponseCreateCase {
        public string ExternalTicketId { get; set; }
        public string ExtenalTicketSystemName { get; set;}
    }
    public amdocs () {
        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod]
    public ResponseCreateCase CreateRepairCase(string CaseId, string Priority, string Status, string ProductLine, string ContactFirstName, string ContactLastName
        , string ContactPhoneNumber, List<string> CaseTypeLevels, string Notes, DateTime CreationDate, string AgentId, string Market
        , string AffiliateId, List<FlexibleAttributeVO> FlexibleAttributes, List<AdditionalAttributeVO> AdditionalAttributes)
    {
        return new ResponseCreateCase();
    }

    [WebMethod]
    public void UpdateTicket(string CaseId, string ExternalTicketId, string SystemName, string OldStatusDescription, string CaseStatus, string AgentId, DateTime UpdateDate
        , string Market, string AffiliateId, List<FlexibleAttributeVO> FlexibleAttribute)
    {
        return;
    }

    [WebMethod]
    public void AddNotesToTicket(string CaseId,string ExternalTicketId,string SystemName,string Notes,string AgentId,string Market,string AffiliateId)
    {
        return;
    }

    [WebMethod]
    public void CloseTicket(string CaseId,string ExternalTicketId,string SystemName,string OldStatus,string NewStatus,string Notes,string ResolutionCode1
        ,string ResolutionCode2,string AgentId,List<string> CaseTypeLevels,string Market,string AffiliateId,DateTime CloseDate)
    {
        return;
    }

    public class ResponseCheckResource {
        public DateTime? WarrantyExtensionDate { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int TotalRepairmentTime { get; set; }
    }
    [WebMethod]
    public ResponseCheckResource CheckResource(string TypeDevice, string Value)
    {
        ResponseCheckResource info= new ResponseCheckResource();
        info.WarrantyExtensionDate = null;
        return info;
    }
}

