using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace SDG.EBUS.Samsung
{
    [Serializable]
    public class rootdoc {

        public class RootTable {

            public class TableRow { 
                public string PartsSegNo {get;set;} // tiene que ser de 4 digitos, rellenados con 0
                public string PartsNo {get;set;}
                public string PartsQty {get;set;}
                public string SamsungOrderNo {get;set;}
                public string PartsStatus {get;set;}
                public string RepairLocation {get;set;}
                public string MaterialSerial {get;set;}
                public string DeleteFlag { get; set; }
                public TableRow()
                {
                    PartsQty = "1";
                }
            }
            
            public string Name {get; set;}
            [XmlElement("")]
            public List<TableRow> Row { get; set; }

            public RootTable() {
                Name = "PartTB";
                Row = new List<TableRow>();
            }
        }

        public string WSUserID { get; set; }
        public string WSPassword { get; set; }
        public string Company { get; set; }
        public string ASCNo { get; set; }
        public string ASCTicketNo { get; set; }
        public string ModelCode { get; set; }
        public string Serial { get; set; }
        public string IMEI { get; set; }
        public string PurchaseDate { get; set; }
        public string CarrierCode { get; set; }
        public string DealerCode { get; set; }
        public string DefectDesc { get; set; }
        public string Remark { get; set; }
        public string WtyExceptionCode { get; set; }
        public string ServiceType { get; set; }
        public string ReceiveDate { get; set; }
        public string ReceiveTime { get; set; }
        public string UnitReceivedDate { get; set; }
        public string UnitReceivedTime { get; set; }
        public string ShipInNo { get; set; }
        public string CustDate { get; set; }
        public string CustTime { get; set; }
        public string AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string Gender { get; set; }
        public string Title { get; set; }
        public string CustFName { get; set; }
        public string CustLName { get; set; }
        public string HomePhone { get; set; }
        public string UniqueID { get; set; }
        public string OfficePhone { get; set; }
        public string OfficePhoneExt { get; set; }
        public string CellPhone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zipcode { get; set; }
        public string Country { get; set; }

        // estos campos son los de la actualizacion
        public RootTable Table { get; set; }
        public string TicketNo { get; set; }
        public string Status { get; set; } // tabla 9
        public string DelayReason { get; set; } // tabla 10
        public string NewModelCode { get; set; }
        public string NewImei { get; set; }
        public string EngineerCode { get; set; }
        public string EngineerName { get; set; }
        public string FirstVisitDate { get; set; } // creo que esto no lo usamos
        public string FirstVisitTime { get; set; } // creo que esto no lo usamos
        public string LastVisitDate { get; set; }
        public string LastVisitTime { get; set; }
        public string EngineerAssignDate { get; set; }
        public string EngineerAssignTime { get; set; }
        public string RepairCompleteDate { get; set; }
        public string RepairCompleteTime { get; set; }
        public string DeliveryDate { get; set; }
        public string DeliveryTime { get; set; }
        public string WTYLaborType { get; set; }
        public string WTYServiceType { get; set; }
        public string WTYConditionCode { get; set; }
        public string WTYSymptomCode { get; set; }
        public string WTYRepairCode { get; set; }
        public string DefectBlockCode { get; set; }
        public string RepairDesc { get; set; }
        public string WTYDefectCode { get; set; }


        public rootdoc()
        {
        }

        public rootdoc(bool actualizacion=false) {

            WSUserID = SamsungUtils.UserSamsung;
            WSPassword = SamsungUtils.PasswordSamsung;
            Company = SamsungUtils.CompanySamsung;
            Country = "CO";
            ASCNo = "1768759";
            CarrierCode = "C813";
            DealerCode = "102";
            ServiceType = "PS";

            if (actualizacion)
            {
                // siempre es pickup service
                WTYLaborType = "PS";
                WTYConditionCode = "1"; // siempre es 1
                Table = new RootTable();
            }
        }
    }

    public class SamsungUtils
    {
        public const string IdMarcaSamsung="706";
        public static readonly string SamsungEndPoint = ConfigurationManager.AppSettings["Samsung:EndPoint"];

        public static readonly string UserSamsung = ConfigurationManager.AppSettings["Samsung:User"];
        public static readonly string PasswordSamsung = ConfigurationManager.AppSettings["Samsung:Password"];
        public static readonly string CompanySamsung = ConfigurationManager.AppSettings["Samsung:Company"];
        public static readonly string OverrideModel = ConfigurationManager.AppSettings["Samsung:OverrideModel"];
        public const int RepairHoursDelay = 3;
    }
}