using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


/*
/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebaftersales:ubleb:processreturn:request")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ebaftersales:ubleb:processreturn:request", IsNullable = false)]
public partial class ProcessReturn
{

    private Header headerField;

    private ProcessOrdersBySite processOrdersBySiteField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public Header Header
    {
        get
        {
            return this.headerField;
        }
        set
        {
            this.headerField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public ProcessOrdersBySite ProcessOrdersBySite
    {
        get
        {
            return this.processOrdersBySiteField;
        }
        set
        {
            this.processOrdersBySiteField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac", IsNullable = false)]
public partial class Header
{

    private string messageTypeCodeField;

    private decimal versionField;

    private string modeField;

    private string sourceIDField;

    private ulong recipientIDField;

    private string clientMessageIDField;

    private string routingIDField;

    private HeaderAuthentication authenticationField;

    private System.DateTime creationDateField;

    private string responseRequestCodeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string MessageTypeCode
    {
        get
        {
            return this.messageTypeCodeField;
        }
        set
        {
            this.messageTypeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public decimal Version
    {
        get
        {
            return this.versionField;
        }
        set
        {
            this.versionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Mode
    {
        get
        {
            return this.modeField;
        }
        set
        {
            this.modeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string SourceID
    {
        get
        {
            return this.sourceIDField;
        }
        set
        {
            this.sourceIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public ulong RecipientID
    {
        get
        {
            return this.recipientIDField;
        }
        set
        {
            this.recipientIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ClientMessageID
    {
        get
        {
            return this.clientMessageIDField;
        }
        set
        {
            this.clientMessageIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string RoutingID
    {
        get
        {
            return this.routingIDField;
        }
        set
        {
            this.routingIDField = value;
        }
    }

    /// <remarks/>
    public HeaderAuthentication Authentication
    {
        get
        {
            return this.authenticationField;
        }
        set
        {
            this.authenticationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public System.DateTime CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ResponseRequestCode
    {
        get
        {
            return this.responseRequestCodeField;
        }
        set
        {
            this.responseRequestCodeField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class HeaderAuthentication
{

    private string userIDField;

    private string accessKeyField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string UserID
    {
        get
        {
            return this.userIDField;
        }
        set
        {
            this.userIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string AccessKey
    {
        get
        {
            return this.accessKeyField;
        }
        set
        {
            this.accessKeyField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac", IsNullable = false)]
public partial class ProcessOrdersBySite
{

    private ProcessOrdersBySiteProcessSite processSiteField;

    private ProcessOrdersBySiteProcessOrders processOrdersField;

    /// <remarks/>
    public ProcessOrdersBySiteProcessSite ProcessSite
    {
        get
        {
            return this.processSiteField;
        }
        set
        {
            this.processSiteField = value;
        }
    }

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrders ProcessOrders
    {
        get
        {
            return this.processOrdersField;
        }
        set
        {
            this.processOrdersField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessSite
{

    private string partyClassField;

    private string idField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string PartyClass
    {
        get
        {
            return this.partyClassField;
        }
        set
        {
            this.partyClassField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrders
{

    private ProcessOrdersBySiteProcessOrdersProcessOrder processOrderField;

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrder ProcessOrder
    {
        get
        {
            return this.processOrderField;
        }
        set
        {
            this.processOrderField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrder
{

    private string clientOrderReferenceField;

    private System.DateTime processDateField;

    private string processStageField;

    private string processOutcomeField;

    private string remarksField;

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProduct processedProductField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ClientOrderReference
    {
        get
        {
            return this.clientOrderReferenceField;
        }
        set
        {
            this.clientOrderReferenceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public System.DateTime ProcessDate
    {
        get
        {
            return this.processDateField;
        }
        set
        {
            this.processDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ProcessStage
    {
        get
        {
            return this.processStageField;
        }
        set
        {
            this.processStageField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ProcessOutcome
    {
        get
        {
            return this.processOutcomeField;
        }
        set
        {
            this.processOutcomeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Remarks
    {
        get
        {
            return this.remarksField;
        }
        set
        {
            this.remarksField = value;
        }
    }

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProduct ProcessedProduct
    {
        get
        {
            return this.processedProductField;
        }
        set
        {
            this.processedProductField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProduct
{

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductProduct productField;

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProduct replacementProductField;

    private string swapReasonCodeField;

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaults faultsField;

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductProduct Product
    {
        get
        {
            return this.productField;
        }
        set
        {
            this.productField = value;
        }
    }

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProduct ReplacementProduct
    {
        get
        {
            return this.replacementProductField;
        }
        set
        {
            this.replacementProductField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string SwapReasonCode
    {
        get
        {
            return this.swapReasonCodeField;
        }
        set
        {
            this.swapReasonCodeField = value;
        }
    }

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaults Faults
    {
        get
        {
            return this.faultsField;
        }
        set
        {
            this.faultsField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductProduct
{

    private string categoryField;

    private string productClassField;

    private string manufacturerField;

    private string codeField;

    private string serializedField;

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductProductItem itemField;

    private string itemConditionField;

    private string ownershipCodeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Category
    {
        get
        {
            return this.categoryField;
        }
        set
        {
            this.categoryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ProductClass
    {
        get
        {
            return this.productClassField;
        }
        set
        {
            this.productClassField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Manufacturer
    {
        get
        {
            return this.manufacturerField;
        }
        set
        {
            this.manufacturerField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Code
    {
        get
        {
            return this.codeField;
        }
        set
        {
            this.codeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Serialized
    {
        get
        {
            return this.serializedField;
        }
        set
        {
            this.serializedField = value;
        }
    }

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductProductItem Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ItemCondition
    {
        get
        {
            return this.itemConditionField;
        }
        set
        {
            this.itemConditionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string OwnershipCode
    {
        get
        {
            return this.ownershipCodeField;
        }
        set
        {
            this.ownershipCodeField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductProductItem
{

    private string productIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ProductID
    {
        get
        {
            return this.productIDField;
        }
        set
        {
            this.productIDField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProduct
{

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProductProduct productField;

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProductProduct Product
    {
        get
        {
            return this.productField;
        }
        set
        {
            this.productField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProductProduct
{

    private string categoryField;

    private string productClassField;

    private string manufacturerField;

    private string codeField;

    private string serializedField;

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProductProductItem itemField;

    private string itemConditionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Category
    {
        get
        {
            return this.categoryField;
        }
        set
        {
            this.categoryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ProductClass
    {
        get
        {
            return this.productClassField;
        }
        set
        {
            this.productClassField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Manufacturer
    {
        get
        {
            return this.manufacturerField;
        }
        set
        {
            this.manufacturerField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Code
    {
        get
        {
            return this.codeField;
        }
        set
        {
            this.codeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Serialized
    {
        get
        {
            return this.serializedField;
        }
        set
        {
            this.serializedField = value;
        }
    }

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProductProductItem Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ItemCondition
    {
        get
        {
            return this.itemConditionField;
        }
        set
        {
            this.itemConditionField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProductProductItem
{

    private string productIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ProductID
    {
        get
        {
            return this.productIDField;
        }
        set
        {
            this.productIDField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaults
{

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFault faultField;

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFault Fault
    {
        get
        {
            return this.faultField;
        }
        set
        {
            this.faultField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFault
{

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultProductFault productFaultField;

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultServices servicesField;

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultProductFault ProductFault
    {
        get
        {
            return this.productFaultField;
        }
        set
        {
            this.productFaultField = value;
        }
    }

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultServices Services
    {
        get
        {
            return this.servicesField;
        }
        set
        {
            this.servicesField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultProductFault
{

    private string categoryField;

    private string codeField;

    private string descriptionField;

    private string claimTypeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Category
    {
        get
        {
            return this.categoryField;
        }
        set
        {
            this.categoryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Code
    {
        get
        {
            return this.codeField;
        }
        set
        {
            this.codeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string ClaimType
    {
        get
        {
            return this.claimTypeField;
        }
        set
        {
            this.claimTypeField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultServices
{

    private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultServicesService serviceField;

    /// <remarks/>
    public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultServicesService Service
    {
        get
        {
            return this.serviceField;
        }
        set
        {
            this.serviceField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultServicesService
{

    private string codeField;

    private string descriptionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Code
    {
        get
        {
            return this.codeField;
        }
        set
        {
            this.codeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }
}

*/