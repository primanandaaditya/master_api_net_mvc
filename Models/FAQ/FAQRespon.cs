using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jmcareadmin.Models.FAQ
{
    public class FAQRespon
    {
        public int id { get; set; }
        public string pertanyaan { get; set; }
        public string jawaban { get; set; }
        public string active { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
    }
}