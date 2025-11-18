using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BE.Models.ViewModel
{
    public class ProfileInfoVM
    {

        [Display(Name = "Tên người dùng")]
        public string Username { get; set; }

        [Display(Name = "Họ và tên")]
        public string CustomerName { get; set; }

        [Display(Name = "Số điện thoại")]
        public string CustomerPhone { get; set; }

        [Display(Name = "Email")]
        public string CustomerEmail { get; set; }

        [Display(Name = "Địa chỉ")]
        public string CustomerAddress { get; set; }

        // Bạn có thể thêm các trường khác như CustomerID nếu cần cho việc chỉnh sửa
        public int CustomerID { get; set; }
    }
}