using Microsoft.AspNetCore.Mvc;
using Project.Services;
using Project.Data;
using Project.Models;
using System;
using System.Linq;

namespace Project.Controllers
{
    public class AdminController : Controller
    {
        private readonly CandidateContext _context;
        private readonly EmailService _email;

        public AdminController(CandidateContext context, EmailService email)
        {
            _context = context;
            _email = email;
        }

        private bool IsAdmin => HttpContext.Session.GetInt32("AdminId") != null;
        private IActionResult? RequireAdmin() => IsAdmin ? null : RedirectToAction("Login");

        [HttpGet]
        public IActionResult Index()
        {
            if (RequireAdmin() is { } r) return r;
            return View();
        }

        [HttpGet]
        public IActionResult Careers()
        {
            if (RequireAdmin() is { } r) return r;
            var careers = _context.Careers.ToList();
            return View(careers);
        }

        [HttpPost]
        public IActionResult ApproveCareer(int id)
        {
            if (RequireAdmin() is { } r) return r;
            var career = _context.Careers.Find(id);
            if (career != null)
            {
                career.Status = "Approved";
                _context.SaveChanges();
            
            }
            return RedirectToAction("Careers");
        }

        [HttpPost]
        public IActionResult RejectCareer(int id)
        {
            if (RequireAdmin() is { } r) return r;
            var career = _context.Careers.Find(id);
            if (career != null)
            {
                career.Status = "Reject";
                _context.SaveChanges();
            }

            return RedirectToAction("Careers");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendCareerEmail(int CareerId, string EmailTo, string EmailSubject, string EmailText)
        {
            if (RequireAdmin() is { } r) return r;
            try
            {
                var career = _context.Careers.Find(CareerId);
                if (career == null)
                {
                    TempData["Error"] = "Invalid request.";
                    return RedirectToAction("Careers");
                }

                if (!_email.TrySend(EmailTo, EmailSubject, EmailText, isHtml: true))
                {
                    TempData["Error"] = "Email is not configured on the server (set Email__Host / Email__From / Email__Username / Email__Password). The career record was not changed.";
                    return RedirectToAction("Careers");
                }

                TempData["Message"] = $"Email sent to {EmailTo} successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to send email: " + ex.Message;
            }

            return RedirectToAction("Careers");
        }
        [HttpPost]
        public IActionResult AdminRegister(AdminLogin Admin)
        {
            // New admin registrations stay "pending" until an existing admin approves them.
            Admin.Role = "pending";
            if (ModelState.IsValid)
            {
                Admin.CreatedAt = DateTime.Now;
                _context.AdminLogins.Add(Admin);
                _context.SaveChanges();
                ViewBag.Message = "Account created successfully!";
                return RedirectToAction("Login");
            }

            return View(Admin);
        }



        [HttpGet]
        public IActionResult Login()
        {
             return View();
        }

        [HttpPost]
        public IActionResult login(string email, string password)
        {
            var Admin = _context.AdminLogins.FirstOrDefault(x =>
                x.Email == email && x.Password == password 
                && (x.Role == "admin" || x.Role == "subadmin")
            );

            if (Admin == null)
            {
                ViewBag.Message = "Invalid Email or Password";
                return View("Login");
            }

            HttpContext.Session.SetInt32("AdminId", Admin.Id);
            HttpContext.Session.SetString("AdminRole", Admin.Role);
            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

       

        public IActionResult ProfileView()
        {
            var AdminId = HttpContext.Session.GetInt32("AdminId");
            if (AdminId == null)
            {
                return RedirectToAction("Login");
            }

            var admin = _context.AdminLogins.FirstOrDefault(a => a.Id == AdminId);
            if (admin == null)
            {
                return NotFound();
            }

            return View(admin);
        }

        public IActionResult ProfileUpdate(AdminLogin Admindata)
        {
            var AdminId = HttpContext.Session.GetInt32("AdminId");
            if (AdminId == null)
            {
                return RedirectToAction("Login");
            }

            var Admin = _context.AdminLogins.FirstOrDefault(a => a.Id == AdminId);
            if (Admin == null)
            {
                return RedirectToAction("Login");
            }

            Admin.Name = Admindata.Name;
            Admin.Email = Admindata.Email;
            Admin.Phone = Admindata.Phone;
            Admin.Password = Admindata.Password;
            Admin.Address = Admindata.Address;

            _context.SaveChanges();

            ViewBag.Message = "Profile updated successfully!";
            return View("ProfileView", Admin);
        }
        [HttpGet]
        public IActionResult ContactUs()
        {
            if (RequireAdmin() is { } r) return r;
            var Contact = _context.Contacts.ToList();
            return View("ContactUs", Contact);
        }

        [HttpGet]
        public IActionResult Products()
        {
            if (RequireAdmin() is { } r) return r;
            return View();
        }

        [HttpGet]
        public IActionResult Quotes()
        {
            if (RequireAdmin() is { } r) return r;
            var Quote = _context.Quotes.ToList();
            return View(Quote);
        }

        [HttpGet]
        public IActionResult CandidateView()
        {
            if (RequireAdmin() is { } r) return r;
            var candidates = _context.Candidates.ToList();
            return View(candidates);
        }

        [HttpPost]
        public IActionResult DeleteCandidate(int id)
        {
            if (RequireAdmin() is { } r) return r;
            var candidate = _context.Candidates.FirstOrDefault(c => c.Id == id);
            if (candidate != null)
            {
                _context.Candidates.Remove(candidate);
                _context.SaveChanges();
            }

            return RedirectToAction("CandidateView");
        }

        public IActionResult ManageAdmins()
        {
            if (RequireAdmin() is { } r) return r;
            var pending = _context.AdminLogins.Where(a => a.Role == "pending").ToList();
            var approved = _context.AdminLogins.Where(a => a.Role == "subadmin").ToList();

            ViewBag.Pending = pending;
            ViewBag.Approved = approved;

            return View();
        }

        [HttpPost]
        public IActionResult Approve(int id)
        {
            if (RequireAdmin() is { } r) return r;
            var admin = _context.AdminLogins.Find(id);
            if (admin != null)
            {
                admin.Role = "subadmin";
                _context.SaveChanges();
            }
            return RedirectToAction("ManageAdmins");
        }

        [HttpPost]
        public IActionResult Reject(int id)
        {
            if (RequireAdmin() is { } r) return r;
            var admin = _context.AdminLogins.Find(id);
            if (admin != null)
            {
                _context.AdminLogins.Remove(admin);
                _context.SaveChanges();
            }
            return RedirectToAction("ManageAdmins");
        }

        [HttpPost]
        public IActionResult DeleteApproved(int id)
        {
            if (RequireAdmin() is { } r) return r;
            var admin = _context.AdminLogins.Find(id);
            if (admin != null && admin.Role == "subadmin")
            {
                _context.AdminLogins.Remove(admin);
                _context.SaveChanges();
            }
            return RedirectToAction("ManageAdmins");
        }
    }
}
