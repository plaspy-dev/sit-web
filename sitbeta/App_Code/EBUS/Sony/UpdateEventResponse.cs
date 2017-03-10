using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SIT.EBUS.Sony
{

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebevent:ubleb:updateevent:response")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ebevent:ubleb:updateevent:response", IsNullable = false)]
    public partial class UpdateEventResponse
    {

        private Header headerField;

        private TechnicalResponse technicalResponseField;

        private UpdateEventResponseEventResponseByPerformer eventResponseByPerformerField;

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

        /// <remarks/>
        public UpdateEventResponseEventResponseByPerformer EventResponseByPerformer
        {
            get
            {
                return this.eventResponseByPerformerField;
            }
            set
            {
                this.eventResponseByPerformerField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ebevent:ubleb:updateevent:response")]
    public partial class UpdateEventResponseEventResponseByPerformer
    {

        private EventPerformedBy eventPerformedByField;

        private EventResponse[] eventResponseField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        public EventPerformedBy EventPerformedBy
        {
            get
            {
                return this.eventPerformedByField;
            }
            set
            {
                this.eventPerformedByField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("EventResponse", Namespace = "urn:com:ebuilder:ubleb:common:cac")]
        public EventResponse[] EventResponse
        {
            get
            {
                return this.eventResponseField;
            }
            set
            {
                this.eventResponseField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac", IsNullable = false)]
    public partial class EventPerformedBy
    {

        private string idField;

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
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac", IsNullable = false)]
    public partial class EventResponse
    {

        private string orderReferenceField;

        private string eventCodeField;

        private string responseCodeField;

        private string responseDescriptionField;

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
        public string EventCode
        {
            get
            {
                return this.eventCodeField;
            }
            set
            {
                this.eventCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string ResponseCode
        {
            get
            {
                return this.responseCodeField;
            }
            set
            {
                this.responseCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string ResponseDescription
        {
            get
            {
                return this.responseDescriptionField;
            }
            set
            {
                this.responseDescriptionField = value;
            }
        }
    }


}