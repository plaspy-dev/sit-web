using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel;
using System.Runtime.Serialization;
using SDG.Componentes;

public class AmdocsHelpers
{
	public AmdocsHelpers()
	{
	}
}

[Serializable]
[DataContract]
public class FlexibleAttributeVO
{
    [DataMember]
    public string FlexAttrName { get; set; }
    [DataMember]
    public string FlexAttriValue { get; set; }
}
[Serializable]
[DataContract]
public class AdditionalAttributeVO
{
    [DataMember]
    public string AttrName { get; set; }
    [DataMember]
    public string AttriValue { get; set; }
}
[Serializable]
[DataContract]
public class ResponseCreateCase
{
    [DataMember]
    public string ExternalTicketId { get; set; }
    [DataMember]
    public string ExternalTicketSystemName { get; set; }
    public ResponseCreateCase()
    {
    }
    public ResponseCreateCase(string id)
    {
        ExternalTicketId = id;
        ExternalTicketSystemName = "SIT";
    }
}
[Serializable]
[DataContract]
public class ResponseCheckResource
{
    [DataMember]
    public DateTime? WarrantyExtensionDate { get; set; }
    [DataMember]
    public string Make { get; set; }
    [DataMember]
    public string Model { get; set; }
    [DataMember]
    public int TotalRepairmentTime { get; set; }
}

[Serializable]
[DataContract]
public class BusinessExceptionFault
{
    [DataMember]
    public string errorCode { get; set;}
    [DataMember]
    public string errorMsg { get; set; }
    [DataMember]
    public string message { get; set; }
}