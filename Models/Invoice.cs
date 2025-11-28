using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QLQuanCafe.Models
{
    public class Invoice
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int invoiceId { get; set; }

        [Required]

        public DateTime invoiceDate { get; set; }

        public decimal subtotal { get; set; }

        public decimal discount { get; set; }

        public decimal totalAmount { get; set; }

        public int customerId { get; set; }

        [ForeignKey("customerId")]
        public virtual Customer customer { get; set; }

        public virtual ICollection<InvoiceItem> InvoiceItems { get; set; }
    }
}