using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

// NOTA: si cambia aquí el nombre de interfaz "Iamdocs2", también debe actualizar la referencia a "Iamdocs2" en Web.config.
// [ServiceContract(Namespace="http://org-21.example.test")]
[ServiceContract]
public interface Iamdocs2
{
    [OperationContract]
    [FaultContract(typeof(BusinessExceptionFault))]
    ResponseCreateCase CreateRepairCase(string CaseId, string Priority, string Status, string ProductLine, string ContactFirstName, string ContactLastName
        , string ContactPhoneNumber, List<string> CaseTypeLevels, string Notes, DateTime CreationDate, string AgentId, string Market
        , string AffiliateId, List<FlexibleAttributeVO> FlexibleAttributes, List<AdditionalAttributeVO> AdditionalAttributes);

    [OperationContract]
    [FaultContract(typeof(BusinessExceptionFault))]
    void UpdateTicket(string CaseId, string ExternalTicketId, string SystemName, string OldStatusDescription, string CaseStatus, string AgentId, DateTime UpdateDate
        , string Market, string AffiliateId, List<FlexibleAttributeVO> FlexibleAttribute);

    [OperationContract]
    [FaultContract(typeof(BusinessExceptionFault))]
    void AddNotesToTicket(string CaseId, string ExternalTicketId, string SystemName, string Notes, string AgentId, string Market, string AffiliateId);

    [OperationContract]
    [FaultContract(typeof(BusinessExceptionFault))]
    void CloseTicket(string CaseId, string ExternalTicketId, string SystemName, string OldStatus, string NewStatus, string Notes, string ResolutionCode1
        , string ResolutionCode2, string AgentId, List<string> CaseTypeLevels, string Market, string AffiliateId, DateTime CloseDate);

    [OperationContract]
    [FaultContract(typeof(BusinessExceptionFault))]
    ResponseCheckResource CheckResource(string TypeDevice, string Value);
}
