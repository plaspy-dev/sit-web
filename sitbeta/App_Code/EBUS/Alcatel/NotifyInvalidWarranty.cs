using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Alcatel
{
    public class NotifyInvalidWarranty : AlcatelBase
    {
        public decimal oow_quote { get; set; }
        public string oow_prof { get; set; }
        public string failure_code { get; set; }

        public NotifyInvalidWarranty()
        {
            
        }
    }
}