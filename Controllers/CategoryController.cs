using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLQuanCafe.Models;
namespace QLQuanCafe.Controllers
{
    public class CategoryController : Controller
    {
        QLCafeDBContext db = new QLCafeDBContext();
        // GET: Category
        
        public PartialViewResult CategoryList()
        {
            List<Category> cate = db.Categories.ToList();
            return PartialView("_CategoryList",cate);
        }
    }
}