using Microsoft.AspNetCore.Mvc;
using Project.Services;

namespace Project.Controllers
{
    public class AssistantController : Controller
    {
        private readonly PharmaAssistantService _assistant;
        public AssistantController(PharmaAssistantService assistant) => _assistant = assistant;

        public record AskRequest(string? Question);

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] AskRequest request)
        {
            var reply = await _assistant.AskAsync(request?.Question);
            return Json(new { answer = reply.Answer, products = reply.Products });
        }
    }
}
