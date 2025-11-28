using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QLQuanCafe.Models
{
    public class InvoiceItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int invoiceItemId { get; set; }

        [Required]
        public int invoiceId { get; set; }

        [Required]
        public int productId { get; set; }

        public int quantity { get; set; }


        [Column(TypeName = "decimal")]  
        [Range(0, 999999999999.99)]
        public decimal price { get; set; }

        [NotMapped]
        public decimal total => quantity * price;

        [StringLength(500)]
        public string notes { get; set; }

        [ForeignKey("invoiceId")]
        public virtual Invoice Invoice { get; set; }

        [ForeignKey("productId")]
        public virtual Product Product { get; set; }
    }
}