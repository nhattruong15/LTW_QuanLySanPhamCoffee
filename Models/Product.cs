using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QLQuanCafe.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int productId { get; set; }

        [Required, StringLength(150)]
        public string productName { get; set; }

        [Required, StringLength(1000)]
        public string productDescription { get; set; }

        public decimal price { get; set; }

        public int quantity { get; set; }

        public string status { get; set; }

        public int inStock { get; set; } = 0;
        public string image { get; set; }
        [Required]
        public int categoryId { get; set; }

        [ForeignKey("categoryId")]

        public virtual Category category { get; set; }
        public virtual ICollection<InvoiceItem> invoiceItems { get; set; }
    }
}