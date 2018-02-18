using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for NotifyToReceivedDeviceCustomer
/// </summary>
namespace Alcatel
{
    public class NotifyToReceivedDeviceCustomer
    {
        public string case_number { get; set; }
        public bool status { get; set; }
        public string failure_code { get; set; }
        public string oow_prof { get; set; }
        public string comment { get; set; }

        public NotifyToReceivedDeviceCustomer()
        {
        }
    }
}