using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QLQuanCafe.Models
{
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int customerId { get; set; }
        [Required]
        public string customerName { get; set; }

        [StringLength(50)]
        public string customerPhone { get; set; }

        [StringLength(50)]

        public string customerEmail { get; set; }

        [StringLength(200)]

        public string address { get; set; }

        public virtual ICollection<Invoice> invoices { get; set; }
        public virtual ICollection<User> Users { get; set; }
    }
}