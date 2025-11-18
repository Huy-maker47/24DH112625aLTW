using BE.Models;
using System.Data.Entity;
using BE.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BE.Controllers
{
    public class OrderController : Controller
    {
        private MyStoreEntities1 db = new MyStoreEntities1();

        public ActionResult OrderSuccess(int id)
        {
            // Use the correct navigation property name and lambda Include
            var order = db.Order
                          .Include(o => o.OrderDetail)
                          .SingleOrDefault(o => o.OrderID == id);
            if (order == null)
            {
                return HttpNotFound();
            }

            // Explicitly render the existing view under Views/Paypal
            return View("~/Views/Paypal/OrderSuccess.cshtml", order);
        }

        // GET: Order
        public ActionResult Index()
        {
            return View();
        }

        // Kiểm tra giỏ hàng trong session
        // nếu giỏ hàng rỗng hoặc không có sản phẩm thì chuyển hướng về trang chủ
        [Authorize]
        public ActionResult Checkout()
        {
            // Session["Cart"] holds a Cart object (not List<CartItem>)
            var cartObj = Session["Cart"] as Cart;
            if (cartObj == null || !cartObj.Items.Any())
            {
                return RedirectToAction("Index", "Home");
            }

            // Xác thực người dùng đã đăng nhập chưa, nếu chưa thì chuyển hướng tới trang Đăng nhập
            var user = db.User.SingleOrDefault(u => u.Username == User.Identity.Name);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông tin khách hàng từ CSDL
            var customer = db.Customer.SingleOrDefault(c => c.Username == user.Username);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Tạo dữ liệu hiển thị cho CheckoutVM
            var model = new CheckoutVM
            {
                CartItems = cartObj.Items.ToList(), // <-- use items from Cart
                TotalAmount = cartObj.TotalValue(), // use Cart helper
                OrderDate = DateTime.Now,
                ShippingAddress = customer.CustomerAddress,
                CustomerID = customer.CustomerID,
                Username = customer.Username
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Checkout(CheckoutVM model)
        {
            if (ModelState.IsValid)
            {
                // 1. Tái xác thực giỏ hàng
                var cartObj = Session["Cart"] as Cart;
                var cartItems = cartObj?.Items.ToList();
                if (cartItems == null || !cartItems.Any())
                {
                    return RedirectToAction("Index", "Home");
                }

                // 2. Tái xác thực User
                var user = db.User.SingleOrDefault(u => u.Username == User.Identity.Name);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // 3. Tái xác thực Customer
                var customer = db.Customer.SingleOrDefault(c => c.Username == user.Username);
                if (customer == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // 4. Xử lý PayPal (nếu chọn)
                if (model.PaymentMethod == "Paypal")
                {
                    return RedirectToAction("PaymentWithPaypal", "Paypal", model);
                }

                // 5. Thiết lập trạng thái thanh toán
                string paymentStatus = "Chưa thanh toán";
                switch (model.PaymentMethod)
                {
                    case "Tien mat": paymentStatus = "Thanh toán tiền mặt"; break;
                    case "Paypal": paymentStatus = "Thanh toán paypal"; break;
                    case "Mua trước trả sau": paymentStatus = "Trả góp"; break;
                    default: paymentStatus = "Chưa thanh toán"; break;
                }

                // 6. Tạo đơn hàng và chi tiết
                var order = new BE.Models.Order
                {
                    CustomerID = customer.CustomerID,
                    OrderDate = model.OrderDate,
                    TotalAmount = model.TotalAmount,
                    PaymentStatus = paymentStatus,
                    PaymentMethod = model.PaymentMethod,
                    ShippingMethod = model.ShippingMethod,
                    ShippingAddress = model.ShippingAddress,
                    OrderDetail = cartItems.Select(item => new BE.Models.OrderDetail
                    {
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice
                    }).ToList()
                };

                // 7. Lưu vào CSDL và kết thúc
                db.Order.Add(order);
                db.SaveChanges();

                Session["Cart"] = null; // Xóa giỏ hàng
                return RedirectToAction("OrderSuccess", new { id = order.OrderID });
            }

            return View(model);
        }
    }
}