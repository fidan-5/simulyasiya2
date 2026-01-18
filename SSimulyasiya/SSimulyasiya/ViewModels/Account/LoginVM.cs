//namespace SSimulyasiya.ViewModels.Account
//{
//    public class LoginVM
//    {
//    }
//}

using System.ComponentModel.DataAnnotations;

namespace SSimulyasiya.ViewvModels.Account
{
    public class LoginVM
    {

        public string UserNameOrEmail { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}