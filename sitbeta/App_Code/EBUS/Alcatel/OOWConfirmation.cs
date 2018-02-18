using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Alcatel
{
    public class OOWConfirmation
    {
        public class Item
        {
            public string case_number { get; set; }
            public string comment { get; set; }
            public string code { get; set; }
            public bool? customer_confirmed_repair { get; set; }
        }

        public int totalRecords { get; set; }
        public Item[] items { get; set; }

        public OOWConfirmation()
        {
            //
            // TODO: Add constructor logic here
            //
        }
    }
}