using System.Configuration;
using CareerHub.Models;

namespace CareerHub.Services
{
    public interface IAuthService
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string storedPassword);
    }

    public class AuthService : IAuthService
    {
        public string HashPassword(string password)
        {
            // Plain text as requested
            return password;
        }

        public bool VerifyPassword(string password, string storedPassword)
        {
            // Plain text comparison
            return password == storedPassword;
        }
    }
}
