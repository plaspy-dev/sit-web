using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Alcatel
{
    public class Confirmations
    {
        public enum Origins {
            NEW_CASES,
            SHIPPING_LABELS,
            OOW_CASE
        }

        public string origin { get; set; }
        public List<Case_Numbers> case_numbers { get; set; }
        public Confirmations() {
            case_numbers = new List<Case_Numbers>();
        }
        public Confirmations(Origins _origin) : this(_origin.ToString())
        {
        }
        public Confirmations(Origins _origin, string caseNumber) : this(_origin.ToString())
        {
            case_numbers.Add(new Case_Numbers() { case_number= caseNumber });
        }
        public Confirmations(string _origin) : this() {
            origin = _origin;
        }
    }

    public class Case_Numbers
    {
        public string case_number { get; set; }
        public bool status { get; set; }
        public Case_Numbers() {
            status = true;
        }
    }

}