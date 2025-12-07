using System.Threading.Tasks;
using OtfhaLoanSystem.Models;
using OtfhaLoanSystem.Services.Interfaces;

namespace OtfhaLoanSystem.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        public async Task<User?> Login(string email, string password)
        {
            // Mock Login for Phase 1
            await Task.Delay(500); // Simulate network delay

            if (email == "admin@demo.com" && password == "admin123")
            {
                return new User
                {
                    Id = "mock-admin-id",
                    Email = email,
                    Role = "Admin",
                    FullName = "Admin User",
                    BranchId = "Head-Office"
                };
            }

            return null;
        }

        public void Logout()
        {
            // Clear session logic here
        }
    }
}
