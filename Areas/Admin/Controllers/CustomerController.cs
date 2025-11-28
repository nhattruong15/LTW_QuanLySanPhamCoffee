using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLQuanCafe.Models;
using System.Data.Entity;
namespace QLQuanCafe.Areas.Admin.Controllers
{
    public class CustomerController : Controller
    {
        // GET: Admin/Customer
        QLCafeDBContext db = new QLCafeDBContext();
        public ActionResult Index()
        {
            var customers = db.Customers.Include(c => c.Users).ToList();
           
            return View(customers);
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
            var usetontai = db.Users.FirstOrDefault(u=>u.Name == model.Name);
            if (usetontai != null)
            {
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại xin mời tạo tên khác");
                return View(model);
            }
            var customer = new Customer
            {
                customerName = model.customerName,
                customerPhone = model.customerPhone,
                customerEmail = model.customerEmail,
                address = model.address
            };
            db.Customers.Add(customer);
            db.SaveChanges();
            var user = new User
            {
                Name = model.Name,
                password = model.Password,
                role = model.role,
                customerId = customer.customerId,
                
            };
            db.Users.Add(user);
            db.SaveChanges(); 
            return RedirectToAction("Index","Customer");
        }
        public ActionResult Edit(int? id)
        {
            var cus = db.Customers
              .Include(c => c.Users)
              .FirstOrDefault(c => c.customerId == id);

            var user = cus.Users.FirstOrDefault();

            var vm = new CustomerViewModel
            {
                customerId = cus.customerId,
                customerName = cus.customerName,
                customerPhone = cus.customerPhone,
                customerEmail = cus.customerEmail,
                address = cus.address,

                id = user?.Id,
                name = user?.Name,
            };
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CustomerViewModel customer)
        {
            if (ModelState.IsValid)
            {
                var cus = db.Customers.Find(customer.customerId);
                cus.customerName = customer.customerName;
                cus.customerPhone = customer.customerPhone;
                cus.customerEmail = customer.customerEmail;
                cus.address = customer.address;
                var user = db.Users.FirstOrDefault(c => c.customerId == customer.customerId);
                if (user != null)
                {
                    user.Name = customer.name;
                    user.password = customer.password;
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(customer);

        }
        public ActionResult Delete(int? id)
        {
            var cus = db.Customers.Include("Users").FirstOrDefault(c =>c.customerId == id);
            return View(cus);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete2 (int? id)
        {
            if(id == null)
            {
                return HttpNotFound();
            }
            var cus= db.Customers.Find(id);

            if (cus != null)
            {
                var user = db.Users.Where(u =>u.customerId == cus.customerId).ToList();

                foreach (var u in user)
                {
                    db.Users.Remove(u);
                }
                db.Customers.Remove(cus);
                db.SaveChanges();
                TempData["XoaUser"] = "Xóa người dùng thành công";
            }
          
            return RedirectToAction("Index","Customer", new {area = "Admin"});
        }
    }
}