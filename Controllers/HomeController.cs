using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLQuanCafe.Models;
namespace QLQuanCafe.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        [Route("Home")]
        public ActionResult Index()
        {
            return View();
        }
    }
}