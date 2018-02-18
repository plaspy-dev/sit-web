using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Alcatel
{
    public class RepairComplete : AlcatelBase
    {
        public string solution { get; set; }
        public string date_send_shipping_label { get; set; }

        public RepairComplete()
        {
        }
    }
}