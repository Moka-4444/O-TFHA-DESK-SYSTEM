using OtfhaLoanSystem.Models;

namespace OtfhaLoanSystem.Stores
{
    public class UserStore
    {
        public User? CurrentUser { get; set; }
        public bool IsLoggedIn => CurrentUser != null;
    }
}
