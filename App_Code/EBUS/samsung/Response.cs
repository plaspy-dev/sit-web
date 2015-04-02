using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SDG.EBUS.Samsung.Response
{
    public class rootdoc
    {
        public int RetCode { get; set; }
        public string ErrMsg { get; set; }
        public string TicketNo { get; set; }
    }
}