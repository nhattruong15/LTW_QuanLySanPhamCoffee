using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLQuanCafe.Models
{
    public class CustomerViewModel
    {
        public int customerId {  get; set; }
        public string customerName { get; set; }
        public string customerPhone { get; set; }
        public string customerEmail { get; set; }
        public string address { get; set; }
        public int? id { get; set; }
        public string name { get; set; }
        public string password  { get; set; }
        public string role { get; set; }
    }
}