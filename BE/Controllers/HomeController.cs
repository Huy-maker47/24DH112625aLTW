using System;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BE.Models;
using BE.Models.ViewModel;
using PagedList;

namespace BE.Controllers
{
    public class HomeController : Controller
    {
            private MyStoreEntities1 db = new MyStoreEntities1();
            public ActionResult Index(string searchTerm, int? page)
            {
                var model = new HomeProductVM();
                var products = db.Product.AsQueryable();

                // Tìm kiếm sản phẩm dựa trên từ khóa
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    model.SearchTerm = searchTerm;
                    products = products.Where(p => p.ProductName.Contains(searchTerm) ||
                                                p.ProductDescription.Contains(searchTerm) ||
                                                p.Category.CategoryName.Contains(searchTerm));
                }

                // Đoạn code liên quan tới phân trang
                // Lấy số trang hiện tại (mặc định là trang 1 nếu không có giá trị)
                int pageNumber = (page ?? 1);
                // Số sản phẩm mỗi trang
                int pageSize = 6;

                // Lấy top 10 sản phẩm bán chạy nhất
                model.FeaturedProducts = products.OrderByDescending(p => p.OrderDetail.Count()).Take(10).ToList();

                // Lấy 20 sản phẩm bán chạy nhất và phân trang
                model.NewProducts = products.OrderBy(p => p.OrderDetail.Count()).Take(20).ToPagedList(pageNumber, pageSize);

                return View(model);
            }
        public ActionResult ProductDetail(int? id, int? quantity, int? page)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Product pro = db.Product.Find(id);
            if (pro == null)
            {
                return HttpNotFound();
            }

            // Lấy tất cả các sản phẩm cùng danh mục
            var products = db.Product.Where(p => p.CategoryID == pro.CategoryID && p.ProductID != pro.ProductID).AsQueryable();

            ProductDetailVM model = new ProductDetailVM();

            // Đoạn code liên quan tới phân trang
            // Lấy số trang hiện tại (mặc định là trang 1 nếu không có giá trị)
            int pageNumber = page ?? 1;
            int pageSize = model.PageSize; // Số sản phẩm mỗi trang
            model.product = pro;

            model.RelatedProducts = products.OrderBy(p => p.ProductID).Take(8).ToPagedList(pageNumber, pageSize);
            model.TopProducts = products.OrderByDescending(p => p.OrderDetail.Count()).Take(8).ToPagedList(pageNumber, pageSize);

            if (quantity.HasValue)
            {
                model.quantity = quantity.Value;
            }

            return View(model);
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}