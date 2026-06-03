using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CareerHub.Data;
using CareerHub.Models;
using CareerHub.Services;

namespace CareerHub.Controllers
{
    public class CompanyController : Controller
    {
        private readonly CareerHubDbContext _context = new CareerHubDbContext();
        private readonly IMatchingService _matchingService = new MatchingService();

        // GET: Company/Dashboard
        public ActionResult Dashboard()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Company")
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = (int)Session["UserId"];
            var company = _context.Companies.FirstOrDefault(c => c.UserId == userId);
            if (company == null) return HttpNotFound();

            var invitations = _context.Invitations.Where(i => i.CompanyId == company.Id).ToList();

            ViewBag.TotalSent = invitations.Count;
            ViewBag.Pending = invitations.Count(i => i.Status == InvitationStatus.Pending);
            ViewBag.Accepted = invitations.Count(i => i.Status == InvitationStatus.Accepted);

            // Get recent activity with candidate names
            var candidateIds = invitations.OrderByDescending(i => i.CreatedAt).Take(5).Select(i => i.CandidateId).ToList();
            ViewBag.RecentCandidates = _context.Candidates
                .Where(c => candidateIds.Contains(c.Id))
                .ToList()
                .ToDictionary(c => c.Id, c => c.FirstName + " " + c.LastName);

            return View(invitations.OrderByDescending(i => i.CreatedAt).Take(5).ToList());
        }

        // GET: Company/MyCompany
        public ActionResult MyCompany()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Company")
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = (int)Session["UserId"];
            var company = _context.Companies.FirstOrDefault(c => c.UserId == userId);
            if (company == null) return HttpNotFound();

            var user = _context.Users.Find(userId);
            ViewBag.ContactNumber = user?.ContactNumber ?? "N/A";
            
            return View(company);
        }

        // POST: Company/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProfile(Company model, string ContactNumber)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Company")
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = (int)Session["UserId"];
            if (!ModelState.IsValid)
            {
                var user = _context.Users.Find(userId);
                ViewBag.ContactNumber = user?.ContactNumber ?? "N/A";
                return View("MyCompany", model);
            }

            var dbCompany = _context.Companies.Find(model.Id);
            if (dbCompany == null || dbCompany.UserId != userId)
            {
                return HttpNotFound();
            }

            // Update Company Details
            dbCompany.Name = model.Name;
            dbCompany.Industry = model.Industry;
            dbCompany.Website = model.Website;
            dbCompany.Description = model.Description;
            dbCompany.Location = model.Location;
            dbCompany.ContactPerson = model.ContactPerson;
            dbCompany.ContactEmail = model.ContactEmail;

            // Update User Contact Number
            var dbUser = _context.Users.Find(userId);
            if (dbUser != null)
            {
                dbUser.ContactNumber = ContactNumber;
            }

            _context.SaveChanges();

            TempData["Success"] = "Company profile updated successfully!";
            return RedirectToAction("MyCompany");
        }

        // GET: Company/Discovery
        public ActionResult Discovery(SearchRequest request)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Company")
            {
                return RedirectToAction("Login", "Auth");
            }

            if (request == null) request = new SearchRequest();

            // Base query for visible candidates
            var candidates = _context.Candidates.Where(c => c.IsVisible).ToList();

            // Simple filtering logic (the matching engine handles the score)
            if (!string.IsNullOrEmpty(request.PreferredLocation))
            {
                candidates = candidates.Where(c => c.Location != null && 
                    c.Location.IndexOf(request.PreferredLocation, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            }

            if (request.RemoteOnly)
            {
                // In a real app, this would check a 'IsRemote' property
                // For now, we'll keep all as we don't have that field yet
            }

            var userIds = candidates.Select(c => c.UserId).ToList();
            var users = _context.Users.Where(u => userIds.Contains(u.Id)).ToDictionary(u => u.Id, u => u.ContactNumber);

            // Calculate match scores and sort
            var results = candidates.Select(c => new CandidateSearchResultViewModel
            {
                Candidate = c,
                ContactNumber = users.ContainsKey(c.UserId) ? users[c.UserId] : "N/A",
                MatchScore = _matchingService.CalculateMatchScore(c, request),
                Documents = _context.CandidateDocuments.Where(d => d.CandidateId == c.Id).ToList()
            })
            .OrderByDescending(r => r.MatchScore)
            .ToList();

            ViewBag.SearchRequest = request;
            return View(results);
        }

        // POST: Company/Invite
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Invite(int candidateId, string message)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Company")
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            int userId = (int)Session["UserId"];
            var company = _context.Companies.FirstOrDefault(co => co.UserId == userId);

            if (company == null) return HttpNotFound();

            var invitation = new Invitation
            {
                CompanyId = company.Id,
                CandidateId = candidateId,
                Message = message,
                Status = InvitationStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Invitations.Add(invitation);
            _context.SaveChanges();

            return Json(new { success = true, message = "Invitation sent successfully!" });
        }

        // GET: Company/Payments
        public ActionResult Payments()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Company")
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = (int)Session["UserId"];
            var company = _context.Companies.FirstOrDefault(c => c.UserId == userId);
            if (company == null) return HttpNotFound();

            var payments = _context.Payments
                .Where(p => p.CompanyId == company.Id)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            return View(payments);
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

    public class CandidateSearchResultViewModel
    {
        public Candidate Candidate { get; set; }
        public string ContactNumber { get; set; }
        public int MatchScore { get; set; }
        public List<CandidateDocument> Documents { get; set; } = new List<CandidateDocument>();
    }
}
