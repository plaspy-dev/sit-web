using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Alcatel
{
    public class DeviceSendToCustomer : AlcatelBase
    {
        public string tracking_number { get; set; }
        public string send_device_date { get; set; }
        public DeviceSendToCustomer()
        {
        }
    }
}