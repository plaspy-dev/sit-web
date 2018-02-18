using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Alcatel
{
    public class InRepairProcess : AlcatelBase
    {
        public List<string> diagnostic { get; set; }
        public List<string> proposal_solution { get; set; }

        public InRepairProcess() {
            diagnostic = new List<string>();
            proposal_solution = new List<string>();
        }
    }
}