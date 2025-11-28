using QLQuanCafe.Filters;
using QLQuanCafe.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using QLQuanCafe.Filters;

namespace QLQuanCafe.Areas.Admin.Controllers
{
    public class CategoryController : Controller
    {
        // GET: Admin/Category
        QLCafeDBContext db = new QLCafeDBContext();
        [AdminAuthorize]
        public ActionResult Index()
        {
            var cate = db.Categories.ToList();

            return View(cate);
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category cate, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    var fileName = Path.GetFileName(imageFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/images/categories"), fileName);
                    imageFile.SaveAs(path);
                    cate.categoryImage = "/images/categories/" + fileName;
                }
               
                db.Categories.Add(cate);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cate);

        }
        public ActionResult Delete(int? id)
        {
            var cate = db.Categories.Find(id);
            return View(cate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete2(int? id)
        {
            var cate = db.Categories.Find(id);
            db.Categories.Remove(cate);
            db.SaveChanges();
            TempData["XoaLoaiThanhCong"] = "Xóa loại sản phẩm thành công";

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id) {
            var cate = db.Categories.Find(id);
            return View(cate);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Category cate, HttpPostedFileBase imgFile)

        {
            if (ModelState.IsValid)
            {
                var laycategory = db.Categories.Find(cate.categoryId);
                laycategory.categoryName = cate.categoryName;
                laycategory.categoryDescription = cate.categoryDescription;
                if (imgFile != null && imgFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(imgFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/images/categories"), fileName);
                    imgFile.SaveAs(path);
                    laycategory.categoryImage = "/images/categories/" + fileName;
                }
                db.SaveChanges();
                return RedirectToAction("Index");
                
            }
            return View(cate);
        }

    }
}