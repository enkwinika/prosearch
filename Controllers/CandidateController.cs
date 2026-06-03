using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using CareerHub.Data;
using CareerHub.Models;
using CareerHub.Services;

namespace CareerHub.Controllers
{
    public class CandidateController : Controller
    {
        private readonly CareerHubDbContext _context = new CareerHubDbContext();

        // GET: Candidate/Invitations
        public ActionResult Invitations()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Candidate")
            {
                return RedirectToAction("Login", "Auth");
            }

        int userId = (int)Session["UserId"];
        var candidate = _context.Candidates.FirstOrDefault(c => c.UserId == userId);
        
        if (candidate == null) return HttpNotFound();

        var invitations = _context.Invitations
            .Where(i => i.CandidateId == candidate.Id)
            .OrderByDescending(i => i.CreatedAt)
            .ToList();

        // Populate counts for menu badges
        ViewBag.InvitationCount = invitations.Count;
        ViewBag.DocumentCount = _context.CandidateDocuments.Count(d => d.CandidateId == candidate.Id);
        
        // Load company names manually since we don't have Lazy Loading enabled ideally
        ViewBag.Companies = _context.Companies.ToDictionary(c => c.Id, c => c.Name);

        return View(invitations);
    }

        // POST: Candidate/RespondToInvitation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RespondToInvitation(int invitationId, InvitationStatus status)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Candidate")
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var invitation = _context.Invitations.Find(invitationId);
            if (invitation == null) return Json(new { success = false, message = "Invitation not found" });

            // Ensure the invitation belongs to the current candidate
            int userId = (int)Session["UserId"];
            var candidate = _context.Candidates.FirstOrDefault(c => c.UserId == userId);
            if (candidate == null || invitation.CandidateId != candidate.Id)
            {
                return Json(new { success = false, message = "Unauthorized access to invitation" });
            }

            invitation.Status = status;
            invitation.RespondedAt = DateTime.UtcNow;
            _context.SaveChanges();

            string statusText = status == InvitationStatus.Accepted ? "Accepted" : "Declined";
            return Json(new { success = true, message = $"Invitation {statusText} successfully!" });
        }

        // GET: Candidate/Dashboard
        public ActionResult Dashboard()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Candidate")
            {
                return RedirectToAction("Login", "Auth");
            }

        int userId = (int)Session["UserId"];
        var candidate = _context.Candidates.FirstOrDefault(c => c.UserId == userId);
        if (candidate == null) return HttpNotFound();

        ViewBag.InvitationCount = _context.Invitations.Count(i => i.CandidateId == candidate.Id);
        ViewBag.DocumentCount = _context.CandidateDocuments.Count(d => d.CandidateId == candidate.Id);

        // Profile Completion Calculation
        var incompleteItems = new System.Collections.Generic.List<string>();
        int points = 0;
        int total = 9;
        
        if (!string.IsNullOrEmpty(candidate.FirstName)) points++; else incompleteItems.Add("Set your First Name");
        if (!string.IsNullOrEmpty(candidate.LastName)) points++; else incompleteItems.Add("Set your Last Name");
        if (!string.IsNullOrEmpty(candidate.Location)) points++; else incompleteItems.Add("Add your Location");
        if (!string.IsNullOrEmpty(candidate.ContactNumber)) points++; else incompleteItems.Add("Add your Contact Number");
        if (!string.IsNullOrEmpty(candidate.Industry)) points++; else incompleteItems.Add("Specify your Industry");
        if (candidate.ExperienceYears > 0) points++; else incompleteItems.Add("Add Experience Years");
        if (!string.IsNullOrEmpty(candidate.Education)) points++; else incompleteItems.Add("Add Education & Qualifications");
        if (!string.IsNullOrEmpty(candidate.Skills)) points++; else incompleteItems.Add("Add Professional Skills");
        if (ViewBag.DocumentCount > 0) points++; else incompleteItems.Add("Upload a Document (CV/Portfolio)");

        ViewBag.ProfileCompletion = (int)((points / (double)total) * 100);
        ViewBag.IncompleteItems = incompleteItems;

        return View(candidate);
    }

        // GET: Candidate/Documents
        public ActionResult Documents()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Candidate")
            {
                return RedirectToAction("Login", "Auth");
            }

        int userId = (int)Session["UserId"];
        var candidate = _context.Candidates.FirstOrDefault(c => c.UserId == userId);
        if (candidate == null) return HttpNotFound();

        var docs = _context.CandidateDocuments.Where(d => d.CandidateId == candidate.Id).ToList();
        
        // Populate counts for menu badges
        ViewBag.DocumentCount = docs.Count;
        ViewBag.InvitationCount = _context.Invitations.Count(i => i.CandidateId == candidate.Id);

        return View(docs);
    }

        // GET: Candidate/MyProfile
        public ActionResult MyProfile()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Candidate")
            {
                return RedirectToAction("Login", "Auth");
            }

        int userId = (int)Session["UserId"];
        var candidate = _context.Candidates.FirstOrDefault(c => c.UserId == userId);

        if (candidate == null)
        {
            return HttpNotFound();
        }

        // Populate counts for menu badges
        ViewBag.InvitationCount = _context.Invitations.Count(i => i.CandidateId == candidate.Id);
        ViewBag.DocumentCount = _context.CandidateDocuments.Count(d => d.CandidateId == candidate.Id);

        return View(candidate);
    }

        // POST: Candidate/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(Candidate model)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Candidate")
            {
                return RedirectToAction("Login", "Auth");
            }

            // Remove CVPath from validation as it's handled separately
            ModelState.Remove("CVPath");

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Validation failed: " + errors;
                return View("MyProfile", model);
            }

            var dbCandidate = _context.Candidates.Find(model.Id);
            if (dbCandidate == null || dbCandidate.UserId != (int)Session["UserId"])
            {
                return HttpNotFound();
            }

            // Update fields
            dbCandidate.FirstName = model.FirstName;
            dbCandidate.LastName = model.LastName;
            dbCandidate.Email = model.Email;
            dbCandidate.Location = model.Location;
            dbCandidate.ContactNumber = model.ContactNumber;
            dbCandidate.Industry = model.Industry;
            dbCandidate.ExperienceYears = model.ExperienceYears;
            dbCandidate.Education = model.Education;
            dbCandidate.SalaryExpectationMin = model.SalaryExpectationMin;
            dbCandidate.SalaryExpectationMax = model.SalaryExpectationMax;
            dbCandidate.Availability = model.Availability;
            dbCandidate.Skills = model.Skills ?? "";
            dbCandidate.Education = model.Education ?? "";
            dbCandidate.WorkExperience = model.WorkExperience ?? "";
            dbCandidate.NoticePeriod = model.NoticePeriod ?? "";
            dbCandidate.WillingToRelocate = model.WillingToRelocate ?? "";
            dbCandidate.PreferredWorkType = model.PreferredWorkType ?? "";
            dbCandidate.References = model.References ?? "";
            dbCandidate.IsVisible = model.IsVisible;
            dbCandidate.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();

            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction("MyProfile");
        }

        // POST: Candidate/UploadDocument
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadDocument(string documentName, string documentType, System.Web.HttpPostedFileBase DocFile)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Candidate")
            {
                return RedirectToAction("Login", "Auth");
            }

            if (DocFile == null || DocFile.ContentLength == 0 || string.IsNullOrEmpty(documentName))
            {
                TempData["Error"] = "Please select a file and provide a name.";
                return RedirectToAction("Documents");
            }

            int userId = (int)Session["UserId"];
            var candidate = _context.Candidates.FirstOrDefault(c => c.UserId == userId);
            if (candidate == null) return HttpNotFound();

            string fileName = Guid.NewGuid().ToString() + "_" + System.IO.Path.GetFileName(DocFile.FileName);
            string dir = Server.MapPath("~/Uploads/Documents");
            if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
            
            string path = System.IO.Path.Combine(dir, fileName);
            DocFile.SaveAs(path);

            var doc = new CandidateDocument
            {
                CandidateId = candidate.Id,
                DocumentName = documentName,
                DocumentType = documentType,
                FilePath = "/Uploads/Documents/" + fileName
            };

            _context.CandidateDocuments.Add(doc);
            _context.SaveChanges();

            TempData["Success"] = "Document uploaded successfully!";
            return RedirectToAction("Documents");
        }

        // POST: Candidate/DeleteDocument
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteDocument(int id)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Candidate")
            {
                return Json(new { success = false });
            }

            var doc = _context.CandidateDocuments.Find(id);
            if (doc != null)
            {
                int userId = (int)Session["UserId"];
                var candidate = _context.Candidates.FirstOrDefault(c => c.UserId == userId);
                if (candidate != null && doc.CandidateId == candidate.Id)
                {
                    // Optionally delete physical file
                    _context.CandidateDocuments.Remove(doc);
                    _context.SaveChanges();
                    return Json(new { success = true });
                }
            }

            return Json(new { success = false });
        }

        // POST: Candidate/ShareProfileEmail
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ShareProfileEmail(string recipientEmail, string pdfBase64)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Candidate")
            {
                return Json(new { success = false, message = "Unauthorized access." });
            }

            if (string.IsNullOrWhiteSpace(recipientEmail) || string.IsNullOrWhiteSpace(pdfBase64))
            {
                return Json(new { success = false, message = "Recipient email and CV attachment are required." });
            }

            try
            {
                int userId = (int)Session["UserId"];
                var candidate = _context.Candidates.FirstOrDefault(c => c.UserId == userId);
                if (candidate == null)
                {
                    return Json(new { success = false, message = "Candidate profile not found." });
                }

                // Decode base64 PDF
                byte[] pdfBytes = Convert.FromBase64String(pdfBase64);
                string candidateName = $"{candidate.FirstName} {candidate.LastName}";
                string fileName = $"ProSearch_CV_{candidate.FirstName.Replace(" ", "_")}_{candidate.LastName.Replace(" ", "_")}.pdf";

                // Securely send email
                await EmailService.SendShareProfileEmailAsync(recipientEmail.Trim(), candidateName, pdfBytes, fileName);

                return Json(new { success = true, message = "CV successfully shared via email!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Failed to send email: {ex.Message}" });
            }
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
}
