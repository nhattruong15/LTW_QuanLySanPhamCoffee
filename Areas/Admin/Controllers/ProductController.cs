using QLQuanCafe.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using QLQuanCafe.Filters;
namespace QLQuanCafe.Areas.Admin.Controllers
{
    public class ProductController : Controller
    {
        // GET: Admin/Product
        QLCafeDBContext db = new QLCafeDBContext();
        [AdminAuthorize]
        public ActionResult Index()
        {
            List<Product> pr = db.Products.Include(p => p.category).ToList();
            return View(pr);
        }
        public ActionResult Detail(int? id)
        {
            var product = db.Products.Where(p => p.productId == id).Include(p=>p.category).First();
            return View(product);
        }
        [AdminAuthorize]


        public ActionResult Create( )
        {
            ViewBag.SelectCategory = new SelectList(db.Categories, "categoryId", "categoryName");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product pr, HttpPostedFileBase imageFile)
        {
            if(ModelState.IsValid)
            {
                if(imageFile != null)
                {
                    var fileName = Path.GetFileName(imageFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/images/products"), fileName);
                    imageFile.SaveAs(path);
                    pr.image = "/images/products/" + fileName;
                }
                db.Products.Add(pr);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.SelectCategory = new SelectList(db.Categories, "categoryId", "categoryName", pr.categoryId);
            return View(pr);
        }
        [AdminAuthorize]


        public ActionResult Delete(int? id)
        {
            var product = db.Products.Find(id);
            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete2(int? id)
        {
            var product = db.Products.Find(id);
            db.Products.Remove(product);
            db.SaveChanges();
            TempData["XoaThanhCong"] = "Xóa sản phẩm thành công";
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int? id)
        {
            var pr = db.Products.Find(id);
            ViewBag.CategoryList = new SelectList(db.Categories, "categoryId", "categoryName", pr.categoryId);
            return View(pr);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product pr, HttpPostedFileBase imgFile)
        {
            if (ModelState.IsValid)
            {
                var layProduct = db.Products.Find(pr.productId);

                layProduct.productName = pr.productName;
                layProduct.productDescription = pr.productDescription;
                layProduct.price = pr.price;
                layProduct.quantity = pr.quantity;
                layProduct.status = pr.status;
                layProduct.categoryId = pr.categoryId;
                if (imgFile != null && imgFile.ContentLength > 0)
                {

                    var fileName = Path.GetFileName(imgFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/images/products"), fileName);
                    imgFile.SaveAs(path);
                    layProduct.image = "/images/products/" + fileName;
                }
                db.SaveChanges();
                return RedirectToAction("Index");

            }
            ViewBag.CategoryList = new SelectList(db.Categories, "categoryId", "categoryName", pr.categoryId);
            return View(pr);
        }
    }
}