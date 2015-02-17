using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using SDG.Componentes;
using MySql.Data.MySqlClient;

/// <summary>
/// Conector de servicios entre AMDOCS y SIT
/// </summary>
[WebService(Namespace = "http://org-21.example.test/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
[System.Web.Script.Services.ScriptService]
public class amdocs : System.Web.Services.WebService {

    public amdocs () {
        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod]
    public ResponseCreateCase CreateRepairCase(string CaseId, string Priority, string Status, string ProductLine, string ContactFirstName, string ContactLastName
        , string ContactPhoneNumber, List<string> CaseTypeLevels, string Notes, DateTime CreationDate, string AgentId, string Market
        , string AffiliateId, List<FlexibleAttributeVO> FlexibleAttributes, List<AdditionalAttributeVO> AdditionalAttributes)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  CreateRepairCaseOld");

        return new amdocs2().CreateRepairCase(CaseId, Priority, Status, ProductLine, ContactFirstName, ContactLastName, ContactPhoneNumber, CaseTypeLevels
            , Notes, CreationDate, AgentId, Market, AffiliateId, FlexibleAttributes, AdditionalAttributes);
    }

    [WebMethod]
    public void UpdateTicket(string CaseId, string ExternalTicketId, string SystemName, string OldStatusDescription, string CaseStatus, string AgentId, DateTime UpdateDate
        , string Market, string AffiliateId, List<FlexibleAttributeVO> FlexibleAttribute)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  UpdateTicketOld");
        new amdocs2().UpdateTicket(CaseId, ExternalTicketId, SystemName, OldStatusDescription, CaseStatus, AgentId, UpdateDate, Market, AffiliateId, FlexibleAttribute);
    }

    [WebMethod]
    public void AddNotesToTicket(string CaseId,string ExternalTicketId,string SystemName,string Notes,string AgentId,string Market,string AffiliateId)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  AddNotesToTicketOld");
        // ExternalTicketId --> omitido es el mismo caseid
        // SystemName --> omitido es el nombre de SIT

        new amdocs2().AddNotesToTicket(CaseId, ExternalTicketId, SystemName, Notes, AgentId, Market, AffiliateId);
    }

    [WebMethod]
    public void CloseTicket(string CaseId,string ExternalTicketId,string SystemName,string OldStatus,string NewStatus,string Notes,string ResolutionCode1
        ,string ResolutionCode2,string AgentId,List<string> CaseTypeLevels,string Market,string AffiliateId,DateTime CloseDate)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  CloseTicketOld");
        new amdocs2().CloseTicket(CaseId, ExternalTicketId, SystemName, OldStatus, NewStatus, Notes, ResolutionCode1, ResolutionCode2, AgentId, CaseTypeLevels, Market, AffiliateId, CloseDate);
    }

    [WebMethod]
    public ResponseCheckResource CheckResource(string TypeDevice, string Value)
    {
        Logs.WriteLog(DateTime.Now.ToString() + ":  CheckResourceOld");
        return new amdocs2().CheckResource(TypeDevice, Value);
    }
}

