using BE.Models;
using BE.Models.ViewModel;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace BE.Controllers
{
    public class AccountController : Controller
    {
        private MyStoreEntities1 db = new MyStoreEntities1();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                var user = db.User.SingleOrDefault(u => u.Username == model.Username
                                                      && u.Password == model.Password
                                                      && u.UserRole == "Customer");
                if (user != null)
                {
                    Session["Username"] = user.Username;
                    Session["UserRole"] = user.UserRole;
                    FormsAuthentication.SetAuthCookie(user.Username, false);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }       
            return View(model);
        }

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = db.User.SingleOrDefault(u => u.Username == model.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập này đã tồn tại!");
                    return View(model);
                }

                var user = new Models.User
                {
                    Username = model.Username,
                    Password = model.Password,
                    UserRole = "Customer"
                };
                db.User.Add(user);

                var customer = new Models.Customer
                {
                    CustomerName = model.CustomerName,
                    CustomerEmail = model.CustomerEmail,
                    CustomerPhone = model.CustomerPhone,
                    CustomerAddress = model.CustomerAddress,
                    Username = model.Username,
                };

                db.Customer.Add(customer);
                db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // GET: read-only profile
        [Authorize]
        public ActionResult ProfileInfo()
        {
            var user = db.User.SingleOrDefault(u => u.Username == User.Identity.Name);
            if (user == null) return RedirectToAction("Login", "Account");

            var customer = db.Customer.SingleOrDefault(c => c.Username == user.Username);
            if (customer == null) return RedirectToAction("Index", "Home");

            var model = new ProfileInfoVM
            {
                Username = user.Username,
                CustomerName = customer.CustomerName,
                CustomerPhone = customer.CustomerPhone,
                CustomerEmail = customer.CustomerEmail,
                CustomerAddress = customer.CustomerAddress,
                CustomerID = customer.CustomerID
            };

            return View(model);
        }

        // GET: edit page (Account/Index)
        [Authorize]
        public ActionResult Index()
        {
            var user = db.User.SingleOrDefault(u => u.Username == User.Identity.Name);
            if (user == null) return RedirectToAction("Login", "Account");

            var customer = db.Customer.SingleOrDefault(c => c.Username == user.Username);
            if (customer == null) return RedirectToAction("Index", "Home");

            var vm = new AccountIndexVM
            {
                Profile = new ProfileInfoVM
                {
                    Username = user.Username,
                    CustomerName = customer.CustomerName,
                    CustomerPhone = customer.CustomerPhone,
                    CustomerEmail = customer.CustomerEmail,
                    CustomerAddress = customer.CustomerAddress,
                    CustomerID = customer.CustomerID
                },
                ChangePassword = new ChangePasswordVM()
            };

            return View(vm);
        }

        // POST: save profile edits (from Account/Index -> Hoàn thành)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult UpdateProfile(ProfileInfoVM model)
        {
            if (!ModelState.IsValid)
            {
                var vm = new AccountIndexVM { Profile = model, ChangePassword = new ChangePasswordVM() };
                return View("Index", vm);
            }

            var user = db.User.SingleOrDefault(u => u.Username == User.Identity.Name);
            if (user == null) return RedirectToAction("Login", "Account");

            var customer = db.Customer.SingleOrDefault(c => c.Username == user.Username);
            if (customer == null) return RedirectToAction("Index", "Home");

            customer.CustomerPhone = model.CustomerPhone;
            customer.CustomerEmail = model.CustomerEmail;
            customer.CustomerAddress = model.CustomerAddress;

            db.SaveChanges();

            TempData["ProfileMessage"] = "Cập nhật thông tin thành công.";
            return RedirectToAction("ProfileInfo");
        }

        // POST: change password (from Index)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult ChangePassword(ChangePasswordVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ChangePwdMessage"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction("Index");
            }

            var user = db.User.SingleOrDefault(u => u.Username == User.Identity.Name);
            if (user == null)
            {
                TempData["ChangePwdMessage"] = "Người dùng không tồn tại.";
                return RedirectToAction("Index");
            }

            // If you store hashed passwords, change this logic accordingly.
            if (user.Password != model.CurrentPassword)
            {
                TempData["ChangePwdMessage"] = "Mật khẩu hiện tại không đúng.";
                return RedirectToAction("Index");
            }

            user.Password = model.NewPassword;
            db.SaveChanges();

            TempData["ChangePwdMessage"] = "Đổi mật khẩu thành công.";
            return RedirectToAction("Index");
        }
    }
}