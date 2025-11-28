using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QLQuanCafe.Models
{
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int categoryId { get; set; }

        [Required, StringLength(150)]
        public string categoryName { get; set; }

        [Required, StringLength(1000)]
        public string categoryDescription { get; set; }

        public string categoryImage { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}