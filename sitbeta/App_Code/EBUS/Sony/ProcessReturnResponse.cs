using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SIT.EBUS.Sony
{

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebaftersales:ubleb:processreturn:response")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ebaftersales:ubleb:processreturn:response", IsNullable = false)]
    public partial class ProcessReturnResponse
    {

        private Header headerField;

        private TechnicalResponse technicalResponseField;

        private ProcessReturnResponseOrderResponseBySite[] orderResponseBySiteField;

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
        public TechnicalResponse TechnicalResponse
        {
            get
            {
                return this.technicalResponseField;
            }
            set
            {
                this.technicalResponseField = value;
            }
        }

        [System.Xml.Serialization.XmlElementAttribute("OrderResponseBySite")]
        public ProcessReturnResponseOrderResponseBySite[] OrderResponseBySite
        {
            get
            {
                return this.orderResponseBySiteField;
            }
            set
            {
                this.orderResponseBySiteField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebaftersales:ubleb:processreturn:response")]
    public partial class ProcessReturnResponseOrderResponseBySite
    {

        private ProcessSite processSiteField;

        private OrderResponse[] orderResponseField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        public ProcessSite ProcessSite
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
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        public OrderResponse[] OrderResponse
        {
            get
            {
                return this.orderResponseField;
            }
            set
            {
                this.orderResponseField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac", IsNullable = false)]
    public partial class ProcessSite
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
}