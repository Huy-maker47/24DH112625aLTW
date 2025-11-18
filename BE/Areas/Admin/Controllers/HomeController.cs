using BE.Models;
using BE.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;

namespace BE.Areas.Admin.Controllers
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
    }
    }//    {
//        // GET: Admin/Home
//        public ActionResult Index()
//        {
//            return View();
//        }
//    }
//}