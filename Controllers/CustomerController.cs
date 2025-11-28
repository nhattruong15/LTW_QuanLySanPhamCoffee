using QLQuanCafe.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using QLQuanCafe.Migrations;
namespace QLQuanCafe.Controllers
{
    public class CustomerController : Controller
    {
        // GET: Customer
        QLCafeDBContext db = new QLCafeDBContext();
        public ActionResult Profile()
        {
            if (Session["CustomerId"] == null)
            {
                return RedirectToAction("Login", "Account");

            }
            int customerId = (int)Session["CustomerId"];
            var customer = db.Customers.Include(u=>u.Users).FirstOrDefault(u=>u.customerId == customerId);
            var user = customer.Users.FirstOrDefault();
            ViewBag.user = user; 
            return View(customer);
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
                if (customer.id.HasValue)
                {                     
                    var user = db.Users.Find(customer.id.Value);
                    user.Name = customer.name;
                    user.password = customer.password;
                }

                db.SaveChanges();
                return RedirectToAction("Profile");
            }
            
            return View(customer);

        }
    }
}