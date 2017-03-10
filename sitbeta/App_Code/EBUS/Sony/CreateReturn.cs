using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SIT.EBUS.Sony
{
    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebaftersales:ubleb:createreturn:request")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ebaftersales:ubleb:createreturn:request", IsNullable = false)]
    public partial class CreateReturn
    {

        private Header headerField;

        private ReturnOrdersBySite[] returnOrdersBySiteField;

        public CreateReturn()
        {
            headerField = new Header("ASACRERET");
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        // [System.Xml.Serialization.XmlElement("cac:Header")]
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
        [System.Xml.Serialization.XmlElementAttribute("ReturnOrdersBySite", Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        public ReturnOrdersBySite[] ReturnOrdersBySite
        {
            get
            {
                return this.returnOrdersBySiteField;
            }
            set
            {
                this.returnOrdersBySiteField = value;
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
    public partial class ReturnOrdersBySite
    {

        private ReturnOrdersBySiteOrderCreationSite orderCreationSiteField;

        private ReturnOrdersBySiteReturnOrder[] returnOrdersField;

        private string customerIDField;

        /// <remarks/>
        public ReturnOrdersBySiteOrderCreationSite OrderCreationSite
        {
            get
            {
                return this.orderCreationSiteField;
            }
            set
            {
                this.orderCreationSiteField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("ReturnOrder", IsNullable = false)]
        public ReturnOrdersBySiteReturnOrder[] ReturnOrders
        {
            get
            {
                return this.returnOrdersField;
            }
            set
            {
                this.returnOrdersField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string CustomerID
        {
            get
            {
                return this.customerIDField;
            }
            set
            {
                this.customerIDField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class ReturnOrdersBySiteOrderCreationSite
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
    public partial class ReturnOrdersBySiteReturnOrder
    {

        private string clientOrderReferenceField;

        private string orderTypeField;

        private System.DateTime orderCreateDateField;

        private ReturnOrdersBySiteReturnOrderProcessSite processSiteField;

        private string processLevelField;

        private ReturnOrdersBySiteReturnOrderReturnedProduct returnedProductField;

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
        public string OrderType
        {
            get
            {
                return this.orderTypeField;
            }
            set
            {
                this.orderTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public System.DateTime OrderCreateDate
        {
            get
            {
                return this.orderCreateDateField;
            }
            set
            {
                this.orderCreateDateField = value;
            }
        }

        /// <remarks/>
        public ReturnOrdersBySiteReturnOrderProcessSite ProcessSite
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
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string ProcessLevel
        {
            get
            {
                return this.processLevelField;
            }
            set
            {
                this.processLevelField = value;
            }
        }

        /// <remarks/>
        public ReturnOrdersBySiteReturnOrderReturnedProduct ReturnedProduct
        {
            get
            {
                return this.returnedProductField;
            }
            set
            {
                this.returnedProductField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class ReturnOrdersBySiteReturnOrderProcessSite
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
    public partial class ReturnOrdersBySiteReturnOrderReturnedProduct
    {

        private ReturnOrdersBySiteReturnOrderReturnedProductProduct productField;

        private System.DateTime? popDateField;

        private string popAttachedField;

        private string popSupplierField;

        private ReturnOrdersBySiteReturnOrderReturnedProductSymptom[] symptomsField;

        /// <remarks/>
        public ReturnOrdersBySiteReturnOrderReturnedProductProduct Product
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
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public System.DateTime? PopDate
        {
            get
            {
                return this.popDateField;
            }
            set
            {
                this.popDateField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string PopAttached
        {
            get
            {
                return this.popAttachedField;
            }
            set
            {
                this.popAttachedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string PopSupplier
        {
            get
            {
                return this.popSupplierField;
            }
            set
            {
                this.popSupplierField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Symptom", IsNullable = false)]
        public ReturnOrdersBySiteReturnOrderReturnedProductSymptom[] Symptoms
        {
            get
            {
                return this.symptomsField;
            }
            set
            {
                this.symptomsField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class ReturnOrdersBySiteReturnOrderReturnedProductProduct
    {

        private string categoryField;

        private string productClassField;

        private string manufacturerField;

        private string codeField;

        private string serializedField;

        private ReturnOrdersBySiteReturnOrderReturnedProductProductItem itemField;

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
        public ReturnOrdersBySiteReturnOrderReturnedProductProductItem Item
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
    public partial class ReturnOrdersBySiteReturnOrderReturnedProductProductItem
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
    public partial class ReturnOrdersBySiteReturnOrderReturnedProductSymptom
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

    /*/// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class ReturnOrdersBySiteReturnOrderReturnedProductSymptoms
    {

        private ReturnOrdersBySiteReturnOrderReturnedProductSymptomsSymptom[] symptomField;

        /// <remarks/>
        public ReturnOrdersBySiteReturnOrderReturnedProductSymptomsSymptom[] Symptom
        {
            get
            {
                return this.symptomField;
            }
            set
            {
                this.symptomField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    public partial class ReturnOrdersBySiteReturnOrderReturnedProductSymptomsSymptom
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
    }*/
}