using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SIT.EBUS.Sony
{

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebaftersales:ubleb:processreturn:request")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ebaftersales:ubleb:processreturn:request", IsNullable = false)]
    public partial class ProcessReturn
    {

        private Header headerField;

        private ProcessOrdersBySite processOrdersBySiteField;

        public ProcessReturn() {

            headerField = new Header("ASAPRORET");
            processOrdersBySiteField = new ProcessOrdersBySite();
        }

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
        private string orderReferenceField;
        private string processOutcomeReasonField;

        private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProduct processedProductField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string OrderReference
        {
            get
            {
                return this.orderReferenceField;
            }
            set
            {
                this.orderReferenceField = value;
            }
        }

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
        public string ProcessOutcomeReason
        {
            get
            {
                return this.processOutcomeReasonField;
            }
            set
            {
                this.processOutcomeReasonField = value;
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

        private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductConfirmedSymptom confirmedSymptomField;

        private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaults faultsField;

        private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductReplacementProduct replacementProductField;

        private string swapReasonCodeField;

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
        public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductConfirmedSymptom ConfirmedSymptom
        {
            get
            {
                return this.confirmedSymptomField;
            }
            set
            {
                this.confirmedSymptomField = value;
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
    public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductConfirmedSymptom
    {

        private string categoryField;

        private string codeField;

        private string descriptionField;

        private string existenceCodeField;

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
        public string ExistenceCode
        {
            get
            {
                return this.existenceCodeField;
            }
            set
            {
                this.existenceCodeField = value;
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

        private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart[] associatedPartsField;

        private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultService[] servicesField;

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
        [System.Xml.Serialization.XmlArrayItemAttribute("AssociatedPart", IsNullable = false)]
        public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart[] AssociatedParts
        {
            get
            {
                return this.associatedPartsField;
            }
            set
            {
                this.associatedPartsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Service", IsNullable = false)]
        public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultService[] Services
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
    public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultService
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
    public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPart
    {

        private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPart partField;

        private byte partQtyField;

        /// <remarks/>
        public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPart Part
        {
            get
            {
                return this.partField;
            }
            set
            {
                this.partField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public byte PartQty
        {
            get
            {
                return this.partQtyField;
            }
            set
            {
                this.partQtyField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPart
    {

        private string categoryField;

        private string productClassField;

        private string manufacturerField;

        private string codeField;

        private string serializedField;

        private ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPartItem itemField;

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
        public ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPartItem Item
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
    public partial class ProcessOrdersBySiteProcessOrdersProcessOrderProcessedProductFaultsFaultAssociatedPartPartItem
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
}