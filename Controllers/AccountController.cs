using QLQuanCafe.Models;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLQuanCafe.Controllers
{
    public class AccountController : Controller
    {
        QLCafeDBContext db = new QLCafeDBContext();
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginViewModel userLogin)
        {
            if (!ModelState.IsValid)
            {
                return View(userLogin);

            }
            var user = db.Users.FirstOrDefault(u => u.Name == userLogin.Name && u.password == userLogin.password);
            if (user != null)
            {
                Session["UserName"] = user.Name;
                Session["Role"] = user.role;
                Session["UserId"] = user.Id;
                Session["CustomerId"] = user.customerId;
                if (user.role == "Admin")
                {
                    return RedirectToAction("Index", "Product", new { area = "Admin" });
                }
               
                return RedirectToAction("Index","Home");
            }
            else
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View(userLogin);
            }

        }

       
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var usertontai = db.Users.FirstOrDefault(u => u.Name == model.Name);
            if (usertontai != null)
            {
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại xin mời tạo tên khác");
                return View(model);

            }
            var newCustomer = new Customer
            {
                customerName = model.customerName,
                customerPhone = model.customerPhone,
                customerEmail = model.customerEmail,
                address = model.address,
            };
            db.Customers.Add(newCustomer);
            db.SaveChanges();

            var newUser = new User
            {
                Name = model.Name,
                password = model.Password,
                role = "User",
                customerId = newCustomer.customerId
            };

            db.Users.Add(newUser);
            db.SaveChanges();
            TempData["Thanhcong"] = "Đăng ký thành công.";
            return RedirectToAction("Login", "Account");

        }
    }
}