using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jmcareadmin.Models.FAQ
{
    public class FAQRequest
    {
        public Boolean search_mode { get; set; }
        public String keyword { get; set; }
    }
}