using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de AmdocsHelpers
/// </summary>
/// 
public class AmdocsHelpers
{
	public AmdocsHelpers()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}
}

[Serializable]
public class FlexibleAttributeVO
{
    public string FlexAttrName { get; set; }
    public string FlexAttriValue { get; set; }
}
[Serializable]
public class AdditionalAttributeVO
{
    public string AttrName { get; set; }
    public string AttriValue { get; set; }
}
[Serializable]
public class ResponseCreateCase
{
    public string ExternalTicketId { get; set; }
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
public class ResponseCheckResource
{
    public DateTime? WarrantyExtensionDate { get; set; }
    public string Make { get; set; }
    public string Model { get; set; }
    public int TotalRepairmentTime { get; set; }
}