using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BE.Models.ViewModel
{
    public class Cart
    {
        private List<CartItem> items = new List<CartItem>();
        public List<IGrouping<string,CartItem>> GroupedItems => items.GroupBy(i => i.Category).ToList();
        public int PageNumber { get; set; } // Trang hiện tại
        public int PageSize { get; set; } = 6; // Số sản phẩm mỗi trang
        public IEnumerable<CartItem> Items => items;
        public PagedList.IPagedList<Product> SimilarProducts { get; set; }

        // Thêm sản phẩm vào giỏ
        public void AddItem(int productid, string productimage, string productName,
                            decimal unitPrice, int quantity, string category)
        {
            var existingItem = items.FirstOrDefault(i => i.ProductID == productid);
            if (existingItem == null)
            {
                items.Add(new CartItem
                {
                    ProductID = productid,
                    ProductImage = productimage,
                    ProductName = productName,
                    UnitPrice = unitPrice,
                    Quantity = quantity
                });
            }
            else
            {
                existingItem.Quantity += quantity;
            }
        }

        // Xóa sản phẩm khỏi giỏ
        public void RemoveItem(int productid)
        {
            items.RemoveAll(i => i.ProductID == productid);
        }

        // Tính tổng giá trị giỏ hàng
        public decimal TotalValue()
        {
            return items.Sum(i => i.TotalPrice);
        }

        // Làm trống giỏ hàng
        public void Clear()
        {
            items.Clear();
        }

        // Cập nhật số lượng của sản phẩm đã chọn
        public void UpdateQuantity(int productid, int quantity)
        {
            var item = items.FirstOrDefault(i => i.ProductID == productid);
            if (item == null)
            {
                // Xử lý lỗi hoặc không làm gì nếu sản phẩm không tồn tại
                return;
            }
            item.Quantity = quantity;
        }
    }
}