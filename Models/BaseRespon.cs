using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jmcareadmin.Models
{
    public class BaseRespon<T>
    {
        public bool isSuccess { get; set; }
        public string message { get; set; }
        public List<string> information { get; set; }
        public T payload { get; set; }
    }
}