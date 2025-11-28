using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLQuanCafe.Models;

namespace QLQuanCafe.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        QLCafeDBContext db = new QLCafeDBContext();
        //List sản phẩm
        [Route("Product")]
        public ActionResult Index(string search, decimal? min, decimal? max)
        {
            var product = db.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                product = product.Where(p=>p.productName.Contains(search));
            }
            if(min.HasValue)
            {
                product = product.Where(p=>p.price >= min.Value);
            }
            if (max.HasValue)
            {
                product = product.Where(p=>p.price <= max.Value);

            }
            return View(product.ToList());
        }
        //Show list sản phẩm theo category
        public ActionResult ByCategory(int? categoryID)
        {
            var cate = db.Categories.Find(categoryID);
            var product = db.Products.Where(x =>x.categoryId == categoryID).ToList();
            ViewBag.CategoryName = cate.categoryName;
            return View(product);
        }
        //CHI TIET SAN PHAM
        public ActionResult Detail(int? id)
        {
            var product = db.Products.Where(x => x.productId == id).First();
            var productcungloai = db.Products.Where(p => p.categoryId == product.categoryId).Take(4).ToList();
            ViewBag.productcungloai = productcungloai;
            return View(product);
        }
    }
}