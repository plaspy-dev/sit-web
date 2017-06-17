using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SIT.EBUS.Sony
{
    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "urn:com:ebuilder:ubleb:common:cac")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cac", IsNullable = false)]
    public partial class Header
    {

        private string messageTypeCodeField;

        private string versionField;

        private string modeField;

        private string sourceIDField;

        private string recipientIDField;

        private string clientMessageIDField;

        private string routingIDField;

        private HeaderAuthentication authenticationField;

        private System.DateTime creationDateField;

        private string responseRequestCodeField;
        private string messageIDField;

        public Header() { }
        /* Table 1 - Message Type Codes
         *  ASACRERET	Create Return
            ASACRERETRES	Create Return Response
            ASAPRORET	Process Return
            ASAPRORETRES	Process Return Response
            ASAGETPREALT	Pre Alert Request
            ASAPREALT	Pre Alert Response
            EVENTMSG	Event Message
            EVENTMSGRES	Event Message Response
            STOCKSYNC	Stock Synchronization Message
            STOCKSYNCRES	Stock Synchronization Response
            PEXUPDATERES	Process Return External Update
         */
        public Header(string type) {
            MessageTypeCode = type;
            Version = "5.11";
            // Mode = "T"; // T= test, L= Live enviroment
            Mode = SonyUtils.Environment;
            /*
             * ID of the party who initiates the message.	This should be an site ID defined by eBuilder and will be provided in the integration rollout process.
            */
            SourceID = SonyUtils.UserName;
            RecipientID = "7381000070105"; // The ID of Sony server
            /*The Client Message ID should be a unique id / reference for the message. 
                This ID is mandatory and will act as the correlation id when using messages that has a response.*/
            ClientMessageID = "2139"; // Should be set to a unique id / reference for the trading partner. Used to identify the particular message request sent by the trading partner.
            RoutingID = "SOMC";
            Authentication = new HeaderAuthentication();
            Authentication.UserID = SonyUtils.UserName;
            Authentication.AccessKey = SonyUtils.Password;
            CreationDate = DateTime.Now;
            /*
             * ALL = A response will be created for all requests, both for successful ones and for errorneous ones.
             * ERROR = Only responses for orders that failed will be sent back in the response message. 
             */
            ResponseRequestCode = "ALL";
        }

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
        public string Version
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
        public string RecipientID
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

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:com:ebuilder:ubleb:common:cbc")]
        public string MessageID
        {
            get
            {
                return this.messageIDField;
            }
            set
            {
                this.messageIDField = value;
            }
        }
    }

}