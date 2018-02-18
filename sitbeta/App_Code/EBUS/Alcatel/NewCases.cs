using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace Alcatel
{

    public class ErrorMessage
    {
        public class Messages
        {
            public Error[] error { get; set; }
        }

        public class Error
        {
            public int code { get; set; }
            public string message { get; set; }
        }
        public Messages messages { get; set; }
    }

    public class Item
    {
        public string case_number { get; set; }
        public string symptoms { get; set; }
        public string rc_claim { get; set; }
        public string languaje { get; set; }
        public string device_sales_reference { get; set; }
        public string device_brand { get; set; }
        public string device_model { get; set; }
        public string device_imei { get; set; }
        public string device_color { get; set; }
        public string carrier { get; set; }
        public string customer_comments { get; set; }
        public string customer_name { get; set; }
        public string[] customer_phone_numbers { get; set; }
        public string customer_email { get; set; }
        public string tracking_number { get; set; }
        public string arriving_date { get; set; }
        public string purchase_date { get; set; }
        public bool alcatel_protect { get; set; }
        public bool advanced_exchange { get; set; }
        public bool refurbish { get; set; }
        public Customer_Address customer_address { get; set; }
    }

    public class Customer_Address
    {
        public string[] street_lines { get; set; }
        public string city { get; set; }
        public string region { get; set; }
        public string postcode { get; set; }
        public string country_code { get; set; }
    }

    public class NewCases
    {
        public int totalRecords { get; set; }
        public Item[] items { get; set; }
    }
}