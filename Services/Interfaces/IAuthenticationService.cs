using System.Threading.Tasks;
using OtfhaLoanSystem.Models;

namespace OtfhaLoanSystem.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task<User?> Login(string email, string password);
        void Logout();
    }
}
