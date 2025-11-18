using System;
using BE.Models.ViewModel;

namespace BE.Models.ViewModel
{
    public class AccountIndexVM
    {
        public ProfileInfoVM Profile { get; set; }
        public ChangePasswordVM ChangePassword { get; set; }
    }
}