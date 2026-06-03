using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using CareerHub.Data;
using CareerHub.Models;
using CareerHub.Services;

namespace CareerHub.Controllers
{
    public class AuthController : Controller
    {
        private readonly CareerHubDbContext _context = new CareerHubDbContext();
        private readonly IAuthService _authService = new AuthService();

        // GET: Auth/RegisterCandidate
        public ActionResult RegisterCandidate()
        {
            return View();
        }

        // POST: Auth/RegisterCandidate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegisterCandidate(CandidateRegisterDto model)
        {
            if (!ModelState.IsValid) return View(model);

            if (_context.Users.Any(u => u.Username == model.Email))
            {
                ModelState.AddModelError("Email", "Email already registered.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Email,
                Password = "PENDING_CONFIRMATION", // No password yet
                Role = UserRole.Candidate,
                ContactNumber = model.ContactNumber,
                IsApproved = true, // Candidates approved by default
                IsEmailConfirmed = false,
                ActivationToken = Guid.NewGuid().ToString()
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            _context.Candidates.Add(new Candidate
            {
                UserId = user.Id,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Location = "Not Specified"
            });
            _context.SaveChanges();

            // Send activation email
            string activationLink = Url.Action("ConfirmAccount", "Auth", new { userId = user.Id, token = user.ActivationToken }, Request.Url.Scheme);
            System.Threading.Tasks.Task.Run(() => CareerHub.Services.EmailService.SendActivationEmailAsync(model.Email, activationLink));

            // Send registration alert to Admin
            string fullName = $"{model.FirstName} {model.LastName}";
            System.Threading.Tasks.Task.Run(() => CareerHub.Services.EmailService.SendRegistrationAlertEmailAsync(model.Email, "Candidate", fullName));

            TempData["Success"] = "Registration successful! We have sent a secure activation link to your email inbox.";
            
            return View("RegistrationSuccess");
        }

        // GET: Auth/RegisterCompany
        public ActionResult RegisterCompany()
        {
            return View();
        }

        // POST: Auth/RegisterCompany
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegisterCompany(CompanyRegisterDto model)
        {
            if (!ModelState.IsValid) return View(model);

            if (_context.Users.Any(u => u.Username == model.Email))
            {
                ModelState.AddModelError("Email", "Email already registered.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Email,
                Password = _authService.HashPassword(model.Password),
                Role = UserRole.Company,
                ContactNumber = model.ContactNumber,
                IsApproved = false, // Companies require admin approval
                IsEmailConfirmed = true // Assuming company emails verified by admin check
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            _context.Companies.Add(new Company
            {
                UserId = user.Id,
                Name = model.CompanyName,
                ContactPerson = model.ContactName,
                Location = "Not Specified",
                ContactEmail = model.Email
            });
            _context.SaveChanges();

            // Send registration alert to Admin
            System.Threading.Tasks.Task.Run(() => CareerHub.Services.EmailService.SendRegistrationAlertEmailAsync(model.Email, "Company", model.CompanyName));

            TempData["Success"] = "Business registration submitted! Your account is pending administrator approval.";
            return View("RegistrationSuccess");
        }

        // GET: Auth/ConfirmAccount
        public ActionResult ConfirmAccount(int userId, string token)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == userId && u.ActivationToken == token);
            if (user == null) return HttpNotFound("Invalid activation link.");

            return View(new SetPasswordViewModel { UserId = userId, Token = token });
        }

        // POST: Auth/SetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetPassword(SetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View("ConfirmAccount", model);

            var user = _context.Users.FirstOrDefault(u => u.Id == model.UserId && u.ActivationToken == model.Token);
            if (user == null) return HttpNotFound();

            user.Password = _authService.HashPassword(model.Password);
            user.IsEmailConfirmed = true;
            user.ActivationToken = null; // Clear token after use
            _context.SaveChanges();

            TempData["Success"] = "Account activated! You can now log in.";
            return RedirectToAction("Login");
        }

        // GET: Auth/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(UserLoginDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _context.Users.FirstOrDefault(u => u.Username == model.Username);

            if (user == null || !_authService.VerifyPassword(model.Password, user.Password))
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            if (!user.IsApproved)
            {
                ModelState.AddModelError("", "Your account is pending administrator approval.");
                return View(model);
            }

            if (user.IsBlocked)
            {
                ModelState.AddModelError("", "Your account has been blocked by an administrator.");
                return View(model);
            }

            if (!user.IsEmailConfirmed)
            {
                ModelState.AddModelError("", "Please confirm your email address before logging in.");
                return View(model);
            }

            Session["UserId"] = user.Id;
            Session["Username"] = user.Username;
            Session["Role"] = user.Role.ToString();

            return RedirectBasedOnRole(user);
        }

        private ActionResult RedirectBasedOnRole(User user)
        {
            if (user.Role == UserRole.Admin) return RedirectToAction("Dashboard", "Admin");
            if (user.Role == UserRole.Candidate) return RedirectToAction("MyProfile", "Candidate");
            if (user.Role == UserRole.Company) return RedirectToAction("Dashboard", "Company");
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }

    public class SetPasswordViewModel
    {
        public int UserId { get; set; }
        public string Token { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
