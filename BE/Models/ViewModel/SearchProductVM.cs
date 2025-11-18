using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList.Mvc;

namespace BE.Models.ViewModel
{
        public class ProductSearchVM
        {
            public string SearchTerm { get; set; }
        public decimal? minPrice { get; set; }
        public decimal? maxPrice { get; set; }
        public string SortOrder { get; set; }
        public int PageNumber { get; set; } // Trang hiện tại
        public int PageSize { get; set; } = 10; // Số sản phẩm mỗi trang

        // Danh sách Sản phẩm đã phân trang
        public PagedList.IPagedList<Product> Products { get; set; }
        //public List<Product> Products { get; set; }
    }
    }