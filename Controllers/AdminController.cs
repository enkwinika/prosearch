using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CareerHub.Data;
using CareerHub.Models;

namespace CareerHub.Controllers
{
    public class AdminController : Controller
    {
        private readonly CareerHubDbContext _context = new CareerHubDbContext();

        // GET: Admin/Dashboard
        public ActionResult Dashboard()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.CandidateCount = _context.Candidates.Count();
            ViewBag.CompanyCount = _context.Companies.Count();
            ViewBag.PendingApprovals = _context.Users.Count(u => u.Role == UserRole.Company && !u.IsApproved);

            var recentUsers = _context.Users.OrderByDescending(u => u.CreatedAt).Take(5).ToList();
            return View(recentUsers);
        }

        // GET: Admin/Companies (Manage Company)
        public ActionResult Companies()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            var companies = _context.Companies.ToList();
            var payments = _context.Payments.ToList();
            
            var users = _context.Users.ToList();
            
            var model = companies.Select(c => new CompanyAdminViewModel
            {
                Company = c,
                User = users.FirstOrDefault(u => u.Id == c.UserId),
                Payments = payments.Where(p => p.CompanyId == c.Id).OrderByDescending(p => p.PaymentDate).ToList()
            }).ToList();

            return View(model);
        }
        
        // GET: Admin/Users (Manage Talent)
        public ActionResult Users()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            // Show only non-admin and non-company users (Candidates)
            var users = _context.Users.Where(u => u.Role == UserRole.Candidate).OrderByDescending(u => u.CreatedAt).ToList();
            return View(users);
        }

        // POST: Admin/ApproveCompany
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApproveCompany(int userId)
        {
            if (Session["UserId"] == null || !string.Equals(Session["Role"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Unauthorized - Role: " + (Session["Role"] ?? "None") });
            }

            var user = _context.Users.Find(userId);
            if (user != null && user.Role == UserRole.Company)
            {
                user.IsApproved = true;
                _context.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "User not found" });
        }

        // POST: Admin/BlockUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BlockUser(int userId, bool block)
        {
            if (Session["UserId"] == null || !string.Equals(Session["Role"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Unauthorized - Role: " + (Session["Role"] ?? "None") });
            }

            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.IsBlocked = block;
                _context.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "User not found" });
        }

        // GET: Admin/Setup
        public ActionResult Setup()
        {
            return View();
        }

        // POST: Admin/RunMigration
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RunMigration()
        {
            try
            {
                // Force Entity Framework to generate the base tables if they don't exist yet
                _context.Database.CreateIfNotExists();

                string sql = @"
-- Update Users Table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'IsApproved')
BEGIN
    ALTER TABLE [dbo].[Users] ADD [IsApproved] BIT NOT NULL DEFAULT 1;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'IsBlocked')
BEGIN
    ALTER TABLE [dbo].[Users] ADD [IsBlocked] BIT NOT NULL DEFAULT 0;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'ContactNumber')
BEGIN
    ALTER TABLE [dbo].[Users] ADD [ContactNumber] NVARCHAR(20) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'IsEmailConfirmed')
BEGIN
    ALTER TABLE [dbo].[Users] ADD [IsEmailConfirmed] BIT NOT NULL DEFAULT 0;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'ActivationToken')
BEGIN
    ALTER TABLE [dbo].[Users] ADD [ActivationToken] NVARCHAR(MAX) NULL;
END

-- Update Companies Table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Companies]') AND name = 'ContactEmail')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [ContactEmail] NVARCHAR(255) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Companies]') AND name = 'SubscriptionExpiry')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [SubscriptionExpiry] DATETIME NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Companies]') AND name = 'SubscriptionStatus')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [SubscriptionStatus] NVARCHAR(50) NULL DEFAULT 'Active';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Companies]') AND name = 'ContactPerson')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [ContactPerson] NVARCHAR(150) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Candidates]') AND name = 'WorkExperience')
BEGIN
    ALTER TABLE [dbo].[Candidates] ADD [WorkExperience] NVARCHAR(MAX) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Candidates]') AND name = 'NoticePeriod')
BEGIN
    ALTER TABLE [dbo].[Candidates] ADD [NoticePeriod] NVARCHAR(255) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Candidates]') AND name = 'WillingToRelocate')
BEGIN
    ALTER TABLE [dbo].[Candidates] ADD [WillingToRelocate] NVARCHAR(50) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Candidates]') AND name = 'PreferredWorkType')
BEGIN
    ALTER TABLE [dbo].[Candidates] ADD [PreferredWorkType] NVARCHAR(255) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Candidates]') AND name = 'References')
BEGIN
    ALTER TABLE [dbo].[Candidates] ADD [References] NVARCHAR(MAX) NULL;
END

-- Create Payments Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Payments]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Payments] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [CompanyId] INT NOT NULL,
        [InvoiceNumber] NVARCHAR(50) NOT NULL,
        [Amount] DECIMAL(18,2) NOT NULL,
        [PaymentDate] DATETIME NOT NULL,
        [Status] NVARCHAR(50) NOT NULL,
        [Description] NVARCHAR(MAX),
        [Reference] NVARCHAR(100),
        [CreatedAt] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Payments_Companies FOREIGN KEY (CompanyId) REFERENCES Companies(Id) ON DELETE CASCADE
    );
END

-- Seed Admin Users using dynamic SQL to avoid compile-time missing column errors
IF NOT EXISTS (SELECT * FROM [dbo].[Users] WHERE [Username] = 'admin@prosearch.co.za')
BEGIN
    EXEC sp_executesql N'INSERT INTO [dbo].[Users] ([Username], [Password], [Role], [IsApproved], [IsBlocked], [ContactNumber], [IsEmailConfirmed], [ActivationToken], [CreatedAt]) VALUES (''admin@prosearch.co.za'', ''AdminProSearch2026!'', 0, 1, 0, ''0123456789'', 1, NULL, GETUTCDATE())';
END

IF NOT EXISTS (SELECT * FROM [dbo].[Users] WHERE [Username] = 'enkwinika@gmail.com')
BEGIN
    EXEC sp_executesql N'INSERT INTO [dbo].[Users] ([Username], [Password], [Role], [IsApproved], [IsBlocked], [ContactNumber], [IsEmailConfirmed], [ActivationToken], [CreatedAt]) VALUES (''enkwinika@gmail.com'', ''AdminProSearch2026!'', 0, 1, 0, ''0821234567'', 1, NULL, GETUTCDATE())';
END
";
                _context.Database.ExecuteSqlCommand(sql);
                return Json(new { success = true, message = "Database migrated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // POST: Admin/ManageSubscription
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ManageSubscription(int companyId, int months)
        {
            if (Session["UserId"] == null || !string.Equals(Session["Role"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Unauthorized - Role: " + (Session["Role"] ?? "None") });
            }

            var company = _context.Companies.Find(companyId);
            if (company != null)
            {
                if (company.SubscriptionExpiry == null || company.SubscriptionExpiry < DateTime.Now)
                {
                    company.SubscriptionExpiry = DateTime.Now.AddMonths(months);
                }
                else
                {
                    company.SubscriptionExpiry = company.SubscriptionExpiry.Value.AddMonths(months);
                }
                _context.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Company not found" });
        }


        // POST: Admin/CreateInvoice
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateInvoice(int companyId, decimal amount, string reference, string description)
        {
            if (Session["UserId"] == null || !string.Equals(Session["Role"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Unauthorized - Role: " + (Session["Role"] ?? "None") });
            }

            var company = _context.Companies.Find(companyId);
            if (company == null) return Json(new { success = false, message = "Company not found" });

            var payment = new Payment
            {
                CompanyId = companyId,
                Amount = amount,
                Reference = reference,
                Description = description,
                PaymentDate = DateTime.Now,
                Status = "Pending",
                InvoiceNumber = "INV-" + DateTime.Now.Ticks.ToString().Substring(10)
            };

            _context.Payments.Add(payment);
            _context.SaveChanges();

            return Json(new { success = true, message = "Invoice created successfully." });
        }

        // POST: Admin/MarkAsPaid
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MarkAsPaid(int paymentId)
        {
            if (Session["UserId"] == null || !string.Equals(Session["Role"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Unauthorized - Role: " + (Session["Role"] ?? "None") });
            }

            var payment = _context.Payments.Include("Company").FirstOrDefault(p => p.Id == paymentId);
            if (payment == null) return Json(new { success = false, message = "Invoice not found" });

            payment.Status = "Paid";
            payment.PaymentDate = DateTime.Now;

            // Extend subscription
            var company = payment.Company;
            if (company.SubscriptionExpiry == null || company.SubscriptionExpiry < DateTime.Now)
            {
                company.SubscriptionExpiry = DateTime.Now.AddMonths(1);
            }
            else
            {
                company.SubscriptionExpiry = company.SubscriptionExpiry.Value.AddMonths(1);
            }

            _context.SaveChanges();

            return Json(new { success = true, message = "Payment confirmed and subscription extended." });
        }

        // POST: Admin/RecordPayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RecordPayment(int companyId, decimal amount, string reference, string description)
        {
            if (Session["UserId"] == null || !string.Equals(Session["Role"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Unauthorized - Role: " + (Session["Role"] ?? "None") });
            }

            var company = _context.Companies.Find(companyId);
            if (company == null) return Json(new { success = false, message = "Company not found" });

            var payment = new Payment
            {
                CompanyId = companyId,
                Amount = amount,
                Reference = reference,
                Description = description,
                PaymentDate = DateTime.Now,
                Status = "Paid",
                InvoiceNumber = "INV-" + DateTime.Now.Ticks.ToString().Substring(10)
            };

            _context.Payments.Add(payment);

            // Extend subscription
            if (company.SubscriptionExpiry == null || company.SubscriptionExpiry < DateTime.Now)
            {
                company.SubscriptionExpiry = DateTime.Now.AddMonths(1);
            }
            else
            {
                company.SubscriptionExpiry = company.SubscriptionExpiry.Value.AddMonths(1);
            }

            _context.SaveChanges();

            return Json(new { success = true, message = "Payment recorded and subscription extended." });
        }

        // GET: Admin/Invoice/{id}
        public ActionResult Invoice(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var payment = _context.Payments.Include("Company").FirstOrDefault(p => p.Id == id);
            
            // Security check: Only Admin or the Company itself can see the invoice
            if (Session["Role"]?.ToString() != "Admin" && (int)Session["UserId"] != payment?.Company?.UserId)
            {
                return HttpNotFound();
            }

            if (payment == null) return HttpNotFound();

            return View(payment);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    public class CompanyAdminViewModel
    {
        public Company Company { get; set; }
        public User User { get; set; }
        public List<Payment> Payments { get; set; }
    }
}
