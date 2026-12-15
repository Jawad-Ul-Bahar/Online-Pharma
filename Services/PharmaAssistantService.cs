using Microsoft.EntityFrameworkCore;
using Project.Data;

namespace Project.Services
{
    public record AssistantReply(string Answer, List<AssistantProduct> Products);
    public record AssistantProduct(int Id, string Name, string Category, string? Description, string Image);

    /// <summary>
    /// InnovaMedix Pharmora catalog assistant. It answers from the live product
    /// catalog in the database plus fixed site guidance (quote, contact,
    /// careers, account). It is a transparent rule/retrieval assistant: no paid
    /// AI API key is required and it never gives medical or dosage advice.
    /// </summary>
    public class PharmaAssistantService
    {
        private readonly CandidateContext _context;
        public PharmaAssistantService(CandidateContext context) => _context = context;

        public async Task<AssistantReply> AskAsync(string? question)
        {
            var q = (question ?? "").Trim().ToLowerInvariant();
            if (q.Length == 0)
                return new("Ask me about our product catalog, requesting a quote, careers, or your account.", new());

            if (Contains(q, "dose", "dosage", "how much should i take", "side effect", "diagnos", "prescri"))
                return new("I cannot give medical, dosage or prescription advice. Please consult a qualified healthcare professional. I can help you browse the InnovaMedix Pharmora catalog or request a business quote.", new());

            if (Contains(q, "quote", "price", "pricing", "bulk", "order"))
                return new("For pricing and bulk enquiries, open Quote-us in the menu and submit your company details. The team reviews every quote request in the admin panel and replies by email when SMTP is configured.", await SearchAsync(q));

            if (Contains(q, "career", "job", "apply", "vacanc", "resume", "cv"))
                return new("Open Career in the top bar. You need a registered account first (Login page), then you can submit your application with a resume upload and track its status.", new());

            if (Contains(q, "contact", "phone", "email", "address", "support"))
                return new("Use the Contact-us page to send a message. Submissions are saved and visible to the admin team under Messages.", new());

            if (Contains(q, "login", "register", "account", "sign up", "profile"))
                return new("Use Login in the menu to register or sign in. After signing in, Profile shows your details and Career lets you apply for roles.", new());

            if (Contains(q, "categor", "what do you sell", "catalog", "products", "list"))
            {
                var cats = await _context.Categories.Include(c => c.Products).OrderBy(c => c.Name).ToListAsync();
                if (cats.Count == 0)
                    return new("The catalog is empty right now. An admin can add categories and products from the admin panel.", new());
                var summary = string.Join("; ", cats.Select(c => $"{c.Name} ({c.Products.Count} product(s))"));
                var products = await SearchAsync(q);
                return new($"Our catalog currently has: {summary}. Open Products to browse everything, or ask me for a specific product name.", products);
            }

            var matches = await SearchAsync(q);
            if (matches.Count > 0)
            {
                var names = string.Join(", ", matches.Select(m => $"{m.Name} ({m.Category})"));
                return new($"I found these in the live catalog: {names}. Open Products for full details, or request a quote for business pricing.", matches);
            }

            return new("I could not find that in the catalog yet. Try a product or category name, ask what products we have, or use Contact-us / Quote-us and the team will help.", new());
        }

        private async Task<List<AssistantProduct>> SearchAsync(string q)
        {
            var stop = new HashSet<string> { "what", "which", "show", "find", "have", "you", "the", "for", "and", "products", "product", "quote", "price", "please", "tell", "about", "list", "catalog", "categories", "category" };
            var terms = q.Split(new[] { ' ', ',', '?', '.', '!' }, StringSplitOptions.RemoveEmptyEntries)
                         .Where(t => t.Length > 2 && !stop.Contains(t)).Distinct().ToList();
            var all = await _context.Products.Include(p => p.Categories).OrderBy(p => p.Name).ToListAsync();
            var scored = all.Select(p => new
            {
                Product = p,
                Score = terms.Count(t =>
                    p.Name.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    (p.Description ?? "").Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    p.Categories.Name.Contains(t, StringComparison.OrdinalIgnoreCase))
            }).Where(x => x.Score > 0).OrderByDescending(x => x.Score).Take(4).ToList();
            if (scored.Count == 0 && Contains(q, "products", "catalog", "list", "categor"))
                scored = all.Take(4).Select(p => new { Product = p, Score = 1 }).ToList();
            return scored.Select(x => new AssistantProduct(x.Product.Id, x.Product.Name,
                x.Product.Categories.Name, x.Product.Description, x.Product.Image)).ToList();
        }

        private static bool Contains(string q, params string[] needles) => needles.Any(q.Contains);
    }
}
