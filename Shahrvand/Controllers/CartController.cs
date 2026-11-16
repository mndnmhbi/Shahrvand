using System;
using System.Linq;
using System.Web.Mvc;
using Shahrvand.Models;
using System.Data.Entity;
using Shahrvand.Models.ViewModels;

namespace Shahrvand.Controllers
{
    public class CartController : Controller
    {
        ShahrvandDBEntities db = new ShahrvandDBEntities();

        // نمایش سبد خرید
        public ActionResult CartIndex()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "User");

            var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);

            if (user == null)
                return RedirectToAction("Login", "User");

            var cart = db.Carts.FirstOrDefault(c => c.UserID == user.UserID);

            if (cart == null)
            {
                cart = new Cart();
                cart.UserID = user.UserID;

                db.Carts.Add(cart);
                db.SaveChanges();
            }

            var cartItems = db.CartItems.Where(c => c.CartID == cart.CartID).ToList();

            // محصولات پربازدید
            ViewBag.PopularProducts = db.Prodocts.OrderByDescending(p => p.Visitors).Take(8) .ToList();

            return View(cartItems);
        }

        [HttpGet]
        public ActionResult AddToCart(int id, int quantity = 1)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "User");

            // گرفتن یوزر
            var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);

            if (user == null)
                return RedirectToAction("Login", "User");

            // گرفتن محصول
            var product = db.Prodocts.Find(id);

            if (product == null)
                return HttpNotFound();

            // گرفتن سبد خرید کاربر
            var cart = db.Carts.FirstOrDefault(c => c.UserID == user.UserID);

            // اگر سبد نداشت بساز
            if (cart == null)
            {
                cart = new Cart();
                cart.UserID = user.UserID;

                db.Carts.Add(cart);
                db.SaveChanges();
            }

            // بررسی اینکه محصول قبلاً داخل سبد هست یا نه
            var cartItem = db.CartItems.FirstOrDefault(c => c.CartID == cart.CartID &&  c.ProductID == product.ID);

            if (cartItem != null)
            {
                // اگر بود تعداد زیاد شه
                cartItem.Quantity += quantity;
            }
            else
            {
                // اگر نبود اضافه شه
                Shahrvand.Models.CartItem newItem = new Shahrvand.Models.CartItem();

                newItem.CartID = cart.CartID;
                newItem.ProductID = product.ID;
                newItem.Quantity = quantity;

                db.CartItems.Add(newItem);
            }

            db.SaveChanges();

            return RedirectToAction("CartIndex");
        }
        public ActionResult IncreaseQuantity(int id)
        {
            var item = db.CartItems.Find(id);

            if (item == null)
                return HttpNotFound();

            item.Quantity += 1;

            db.SaveChanges();
            return RedirectToAction("CartIndex");
        }
        public ActionResult DecreaseQuantity(int id)
        {
            var item = db.CartItems.Find(id);

            if (item == null)
                return HttpNotFound();

            item.Quantity -= 1;

            if (item.Quantity <= 0)
            {
                db.CartItems.Remove(item);
            }

            db.SaveChanges();
            return RedirectToAction("CartIndex");
        }
        public ActionResult RemoveItem(int id)
        {
            var item = db.CartItems.Find(id);

            if (item == null)
                return HttpNotFound();

            db.CartItems.Remove(item);
            db.SaveChanges();
            return RedirectToAction("CartIndex");
        }

        [HttpGet]
        public ActionResult ClearCartConfirm()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "User");

            return View();
        }

        [HttpPost]
        public ActionResult ClearCartConfirm(string x)
        {
            var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);

            if (user == null)
                return RedirectToAction("Login", "User");

            var cart = db.Carts.FirstOrDefault(c => c.UserID == user.UserID);

            if (cart != null)
            {
                var items = db.CartItems.Where(c => c.CartID == cart.CartID);

                db.CartItems.RemoveRange(items);

                db.SaveChanges();
            }

            return RedirectToAction("CartIndex");
        }

        //quantity counter
        public int GetCartItemsCount()
        {
            if (!User.Identity.IsAuthenticated)
                return 0;

            var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);

            if (user == null)
                return 0;

            var cart = db.Carts.FirstOrDefault(c => c.UserID == user.UserID);

            if (cart == null)
                return 0;

            return db.CartItems.Where(c => c.CartID == cart.CartID).Sum(c => (int?)c.Quantity) ?? 0;
        }

        [ChildActionOnly]
        public ActionResult CartBadge()
        {
            int count = GetCartItemsCount();

            return PartialView("_CartBadge", count);
        }

        //checkout
        [HttpGet]
        public ActionResult Checkout()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "User");

            var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
            if (user == null)
                return RedirectToAction("Login", "User");
            var cart = db.Carts.FirstOrDefault(c => c.UserID == user.UserID);
            if (cart == null)
                return RedirectToAction("CartIndex");

            var cartItems = db.CartItems.Include(c => c.Prodoct) .Where(c => c.CartID == cart.CartID) .ToList();
            int totalPrice = 0;
            foreach (var item in cartItems)
            {
                int productPrice =item.Prodoct.DiscountPrice > 0 ? item.Prodoct.DiscountPrice : item.Prodoct.OrginalPrice;

                totalPrice += productPrice * item.Quantity.Value;
            }

            ViewBag.TotalPrice = totalPrice;
            return View(new CheckoutViewModel());
        }
        
        [HttpPost]
        public ActionResult Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TotalPrice = 0;
                var currentUser = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
                if (currentUser != null)
                {
                    var currentCart = db.Carts.FirstOrDefault(c => c.UserID == currentUser.UserID);

                    if (currentCart != null)
                    {
                        var currentItems = db.CartItems.Include(c => c.Prodoct).Where(c => c.CartID == currentCart.CartID).ToList();

                        int total = 0;

                        foreach (var item in currentItems)
                        {
                            int price =item.Prodoct.DiscountPrice > 0 ? item.Prodoct.DiscountPrice : item.Prodoct.OrginalPrice;

                            total += price * item.Quantity.Value;
                        }

                        ViewBag.TotalPrice = total;
                    }
                }

                return View(model);
            }
            var user = db.Users
                .FirstOrDefault(u => u.UserName == User.Identity.Name);

            if (user == null)
                return RedirectToAction("Login", "User");

            var cart = db.Carts.FirstOrDefault(c => c.UserID == user.UserID);

            if (cart == null)
                return RedirectToAction("CartIndex");

            var cartItems = db.CartItems.Where(c => c.CartID == cart.CartID).ToList();

            if (!cartItems.Any())
                return RedirectToAction("CartIndex");

            int totalPrice = 0;

            foreach (var item in cartItems)
            {
                int productPrice = item.Prodoct.DiscountPrice > 0 ? item.Prodoct.DiscountPrice: item.Prodoct.OrginalPrice;

                totalPrice += productPrice * item.Quantity.Value;
            }

            Orders order = new Orders();

            order.UserID = user.UserID;
            order.FullName = model.FullName;
            order.Phone = model.Phone;
            order.Address = model.Address;
            order.TotalPrice = totalPrice;
            order.OrderDate = DateTime.Now;
            order.Status = "در انتظار بررسی";
            order.PaymentMethod = model.PaymentMethod;
            order.BankName = model.BankName;
            order.Description = model.Description;

            db.Orders.Add(order);
            db.SaveChanges();

            foreach (var item in cartItems)
            {
                int productPrice =item.Prodoct.DiscountPrice > 0? item.Prodoct.DiscountPrice: item.Prodoct.OrginalPrice;

                OrderItem orderItem = new OrderItem();
                orderItem.OrderID =order.OrderID;
                orderItem.ProductID = item.ProductID;
                orderItem.Count =item.Quantity.Value;
                orderItem.Price = productPrice;
                db.OrderItems.Add(orderItem);
            }
            
            db.SaveChanges();
            db.CartItems.RemoveRange(cartItems);
            db.SaveChanges();

            TempData["OrderID"] = order.OrderID;
            TempData["TotalPrice"] = totalPrice;

            return RedirectToAction("Success");
        }

        public ActionResult Success()
        {
            ViewBag.OrderID = TempData["OrderID"];
            ViewBag.TotalPrice = TempData["TotalPrice"];

            return View();
        }
        public ActionResult MyOrders()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "User");

            var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);

            if (user == null)
                return RedirectToAction("Login", "User");

            var orders = db.Orders .Include(o => o.OrderItems.Select(i => i.Prodoct)) .Where(o => o.UserID == user.UserID)
                .OrderByDescending(o => o.OrderDate).ToList();

            return View(orders);
        }
        public ActionResult OrderManagment()
        {
            var orders = db.Orders.OrderByDescending(o => o.OrderDate).ToList();

            return View(orders);
        }

        public ActionResult OrderDetails(int id)
        {
            var order = db.Orders.Include(o => o.OrderItems.Select(i => i.Prodoct)).FirstOrDefault(o => o.OrderID == id);

            if (order == null)
                return HttpNotFound();

            return View(order);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult ChangeOrderStatus(int orderId,string status)
        {
            var order = db.Orders.FirstOrDefault(o => o.OrderID == orderId);

            if (order == null)
                return HttpNotFound();

            order.Status = status;

            db.SaveChanges();
            return RedirectToAction( "OrderDetails",new { id = orderId });
        }


    }
}