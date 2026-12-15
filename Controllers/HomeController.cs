using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Diagnostics;
using Project.Services;
using System.Threading.Tasks;

namespace Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly CandidateContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly EmailService _email;

        public HomeController(CandidateContext context, IWebHostEnvironment env, EmailService email)
        {
            _context = context;
            _env = env;
            _email = email;
        }

        public IActionResult Index() => View();

        public IActionResult About() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CandidateRegistration candidate)
        {
            if (!ModelState.IsValid)
            {
                return View("Login", candidate);
            }

            candidate.CreatedAt = DateTime.Now;
            _context.Candidates.Add(candidate);
            _context.SaveChanges();

            ViewBag.Message = "Account created successfully!";
            return RedirectToAction("Login");
        }


        public IActionResult Contact() => View();

        [HttpPost]
        public IActionResult Contactus(Contact Contacts)
        {
            if (!ModelState.IsValid)
            {
                return View("Contact", Contacts);
            }

            _context.Contacts.Add(Contacts);
            _context.SaveChanges();

            SendAcknowledgementEmail(Contacts.Email, Contacts.Name);
            SendAdminNotificationEmail(Contacts);

            TempData["Message"] = "Message sent successfully!";
            return RedirectToAction("Index");
        }


        public IActionResult Products()
        {
            var categories = _context.Categories.Include(c => c.Products).ToList();
            return View(categories);
        }

        public IActionResult Quote() => View();

[HttpPost]
public IActionResult Quoteus(Quote quotes)
{
    if (!ModelState.IsValid)
    {
        return View("Quote", quotes);
    }

    quotes.CreatedAt = DateTime.Now;
    _context.Quotes.Add(quotes);
    _context.SaveChanges();

    SendQuoteAcknowledgementEmail(quotes.Email, quotes.Full_Name);
    SendQuoteNotificationToAdmin(quotes);

    return RedirectToAction("Index");
}


        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Profile(string email, string password)
        {
            var candidate = _context.Candidates.FirstOrDefault(x => x.Email == email && x.Password == password);
            if (candidate == null)
            {
                ViewBag.Message = "Invalid Email or Password";
                return View("Login");
            }

            HttpContext.Session.SetInt32("CandidateId", candidate.Id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var id = HttpContext.Session.GetInt32("CandidateId");
            if (id == null) return RedirectToAction("Login");

            var candidate = _context.Candidates.FirstOrDefault(c => c.Id == id);
            if (candidate == null) return RedirectToAction("Login");

            return View(candidate);
        }

        [HttpPost]
        public IActionResult UpdateProfile(CandidateRegistration updatedCandidate)
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null) return RedirectToAction("Login");

            var candidate = _context.Candidates.FirstOrDefault(c => c.Id == candidateId);
            if (candidate == null) return RedirectToAction("Login");

            candidate.UpdatedAt = DateTime.Now;
            candidate.Name = updatedCandidate.Name;
            candidate.Phone = updatedCandidate.Phone;
            candidate.Password = updatedCandidate.Password;
            candidate.Address = updatedCandidate.Address;

            _context.SaveChanges();

            ViewBag.Message = "Profile updated successfully!";
            return View("Profile", candidate);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Careers()
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null)
                return RedirectToAction("Login");

            var latestCareer = _context.Careers
                .Where(c => c.CandidateId == candidateId)
                .OrderByDescending(c => c.SubmittedAt)
                .FirstOrDefault();

            ViewBag.LatestCareer = latestCareer;
            return View(); 
        }


        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Careers(CareerRequest request, IFormFile file)
{

    var candidateIdCheck = HttpContext.Session.GetInt32("CandidateId");
    if (candidateIdCheck == null) return RedirectToAction("Login");
    if (file == null || file.Length == 0)
    {
        TempData["Message"] = "Please attach your resume file.";
        return RedirectToAction("Careers");
    }
    string filestore = Path.Combine(_env.WebRootPath, "uploads");
    Directory.CreateDirectory(filestore);

    string filename = Path.GetFileName(file.FileName);
    string filepath = Path.Combine(filestore, filename);

    using (var stream = new FileStream(filepath, FileMode.Create))
    {
        await file.CopyToAsync(stream);
    }

    var candidateId = HttpContext.Session.GetInt32("CandidateId");
    if (candidateId == null)
        return RedirectToAction("Login");

    request.Resume = $"/uploads/{filename}";
    request.SubmittedAt = DateTime.Now;
    request.Status = "Pending";
    request.CandidateId = candidateId;

    _context.Careers.Add(request);
    await _context.SaveChangesAsync();

    TempData["Message"] = "Career request submitted successfully!";
    return RedirectToAction("Careers");
}


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private void SendAcknowledgementEmail(string toEmail, string userName) =>
            _email.TrySend(toEmail, "Thank you for contacting us",
                $"Dear {userName},\n\nThank you for contacting us.\nOur team will contact you soon.\n\nRegards,\nInnovaMedix Pharmora Team");

        private void SendAdminNotificationEmail(Contact contact) =>
            _email.TrySend(_email.AdminTo, $"New Contact Message from {contact.Name}",
                $"New contact form submission:\nName: {contact.Name}\nEmail: {contact.Email}\nSubject: {contact.Subject}\nMessage:\n{contact.Message}");

        private void SendQuoteAcknowledgementEmail(string toEmail, string userName) =>
            _email.TrySend(toEmail, "Thank you for your quote request",
                $"Dear {userName},\n\nThank you for submitting your quote request.\nOur team will contact you soon.\n\nRegards,\nInnovaMedix Pharmora Team");

        private void SendQuoteNotificationToAdmin(Quote quote) =>
            _email.TrySend(_email.AdminTo, $"New Quote Request from {quote.Full_Name}",
                $"New Quote Request:\nFull Name: {quote.Full_Name}\nCompany Name: {quote.Company_Name}\nCity: {quote.City}\nCountry: {quote.Country}\nEmail Address: {quote.Email}\nPhone: {quote.Phone}\nComments: {quote.Comments}");
    }
}
