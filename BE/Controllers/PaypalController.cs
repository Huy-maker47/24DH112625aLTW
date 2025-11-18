using BE.Models;
using BE.Models.ViewModel;
using PayPal.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BE.Controllers
{
    public class PaypalController : Controller
    {
        // GET: PaypalCtroller
        public ActionResult Index()
        {
            return View();
        }
        // Đặt Action này sau Action Index
        public ActionResult Checkout()
        {
            // *** LƯU Ý QUAN TRỌNG:
            // Bạn phải thay thế phần này bằng logic thực tế của bạn để TẢI DỮ LIỆU giỏ hàng
            // từ Session, Cookie hoặc Database và gán vào một đối tượng CheckoutVM.
            // Ví dụ mẫu dưới đây chỉ mang tính minh họa:

            var model = new CheckoutVM
            {
                CartItems = new List<CartItem>
        {
            new CartItem { ProductID = 1, ProductName = "Áo Thun Mới", Quantity = 2, UnitPrice = 15.0m },
            new CartItem { ProductID = 3, ProductName = "Mũ Lưỡi Trai", Quantity = 1, UnitPrice = 8.5m }
        },
                TotalAmount = 38.5m // Tổng tiền: (2 * 15.0) + (1 * 8.5) = 38.5 USD
            };

            return View(model);
        }
        private MyStoreEntities1 db = new MyStoreEntities1();

        private Payment CreatePayment(APIContext apiContext, string redirectUrl, CheckoutVM model)
        {
            var itemList = new ItemList() { items = new List<Item>() };

            foreach (var item in model.CartItems)
            {
                itemList.items.Add(new Item()
                {
                    name = item.ProductName,
                    currency = "USD",
                    price = item.UnitPrice.ToString(),
                    quantity = item.Quantity.ToString(),
                    sku = item.ProductID.ToString()
                });
            }

            var payer = new Payer() { payment_method = "paypal" };

            var redirUrls = new RedirectUrls()
            {
                cancel_url = redirectUrl,
                return_url = redirectUrl
            };

            var details = new Details()
            {
                tax = "0",
                shipping = "0",
                subtotal = model.TotalAmount.ToString()
            };

            var amount = new Amount()
            {
                currency = "USD",
                total = model.TotalAmount.ToString(),
                details = details
            };

            var transactionList = new List<Transaction>();
            transactionList.Add(new Transaction()
            {
                description = "Transaction description",
                invoice_number = Convert.ToString(new Random().Next(100000)),
                amount = amount,
                item_list = itemList
            });

            var payment = new Payment()
            {
                intent = "sale",
                payer = payer,
                transactions = transactionList,
                redirect_urls = redirUrls
            };

            return payment.Create(apiContext);
        }
        private APIContext GetAPIContext()
        {
            var config = ConfigManager.Instance.GetProperties();
            var accessToken = new OAuthTokenCredential(config).GetAccessToken();
            return new APIContext(accessToken);
        }

        public ActionResult PaymentWithPayPal(CheckoutVM model)
        {
            APIContext apiContext = GetAPIContext();

            try
            {
                string payerId = Request.Params["PayerID"];

                if (string.IsNullOrEmpty(payerId))
                {
                    string baseURL = Request.Url.Scheme + "://" + Request.Url.Authority + "/PayPal/PaymentWithPayPal?";
                    var guid = Convert.ToString(new Random().Next(100000));
                    var createdPayment = CreatePayment(apiContext, baseURL + "guid=" + guid, model);

                    var links = createdPayment.links.GetEnumerator();

                    string paypalRedirectUrl = null;
                    while (links.MoveNext())
                    {
                        Links lnk = links.Current;
                        if (lnk.rel.ToLower().Trim().Equals("approval_url"))
                        {
                            paypalRedirectUrl = lnk.href;
                        }
                    }

                    Session.Add(guid, createdPayment.id);
                    return Redirect(paypalRedirectUrl);
                }
                else
                {
                    var guid = Request.Params["guid"];
                    var executedPayment = ExecutePayment(apiContext, payerId, Session[guid] as string);

                    if (executedPayment.state.ToLower() == "approved")
                    {
                        return View("FailureView"); // Lỗi tiềm tàng: Dòng này có vẻ nên là View("SuccessView")
                    }
                }
            }
            catch (Exception ex)
            {
                return View("FailureView");
            }

            return RedirectToAction("CreateOrder", "Order", model);
        }

        private Payment ExecutePayment(APIContext apiContext, string payerId, string paymentId)
        {
            var paymentExecution = new PaymentExecution() { payer_id = payerId };
            var payment = new Payment() { id = paymentId };
            return payment.Execute(apiContext, paymentExecution);
        }
    }
}