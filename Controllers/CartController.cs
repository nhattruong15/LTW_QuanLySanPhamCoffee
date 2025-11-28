using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLQuanCafe.Models;
namespace QLQuanCafe.Controllers
{
    public class CartController : Controller
    {
        QLCafeDBContext db = new QLCafeDBContext();
        // GET: Cart
        public ActionResult Index()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                ViewBag.Message = "Giỏ hàng của bạn đang trống.";
                return View(new List<CartItem>());
            }

            return View(cart);
        }
        public ActionResult AddToCart(int productId, int quantity = 1)
        {
            if (Session["UserName"] == null)
            {
               
                return RedirectToAction("Login", "Account");
            }

            var product = db.Products.FirstOrDefault(p => p.productId == productId);
            if (product == null)
            {
                return RedirectToAction("Index", "Product");
            }

            List<CartItem> cartItems = Session["Cart"] as List<CartItem>;
            if (cartItems == null)
            {
                cartItems = new List<CartItem>();
            }

            var existingItem = cartItems.FirstOrDefault(c => c.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cartItems.Add(new CartItem()
                {
                    ProductId = product.productId,
                    ProductName = product.productName,
                    Price = product.price,
                    Quantity = quantity
                });
            }

            Session["Cart"] = cartItems;
            TempData["ThanhCong"] = "Thêm sản phẩm vào giỏ hàng thành công!";

            return RedirectToAction("Index", "Cart");
        }
        [HttpPost]
        public ActionResult UpdateQuantityAjax(int productId, int quantity)
        {
            List<CartItem> cart = Session["Cart"] as List<CartItem>;

            if (cart != null)
            {
                var item = cart.FirstOrDefault(x => x.ProductId == productId);

                if (item != null)
                {
                    item.Quantity = quantity < 1 ? 1 : quantity;
                }

                Session["Cart"] = cart;

                return Json(new
                {
                    itemTotal = item.PriceTotal,
                    cartTotal = cart.Sum(x => x.Price * x.Quantity)
                });
            }

            return Json(null);
        }
        [HttpPost]
        public ActionResult DeleteItemAjax(int productId)
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
                return Json(new { success = false });

            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
                Session["Cart"] = cart;
            }

            return Json(new { success = true });
        }
        public ActionResult ThanhToan()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                TempData["Message"] = "Giỏ hàng trống, không thể thanh toán.";
                return RedirectToAction("Index");
            }

            return View(cart);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThanhToanConfirm()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
                return RedirectToAction("Index");

            int customerId = Convert.ToInt32(Session["CustomerId"]);

            Invoice invoice = new Invoice
            {
                invoiceDate = DateTime.Now,
                subtotal = cart.Sum(x => x.Price * x.Quantity),
                discount = 0,
                totalAmount = cart.Sum(x => x.Price * x.Quantity),
                customerId = customerId
            };

            db.Invoices.Add(invoice);
            db.SaveChanges();

            foreach (var item in cart)
            {
                db.InvoiceItems.Add(new InvoiceItem
                {
                    invoiceId = invoice.invoiceId,
                    productId = item.ProductId,
                    quantity = item.Quantity,
                    price = item.Price
                });
            }


            Session["Cart"] = null;
            TempData["ThanhCong"] = "Thanh toán thành công!";

            return RedirectToAction("Index", "Home");
        }


    }
}