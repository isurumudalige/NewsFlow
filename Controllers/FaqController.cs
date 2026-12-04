using Microsoft.AspNetCore.Mvc;
using NewsFlow.Models;

namespace NewsFlow.Controllers
{
    public class FaqController : Controller
    {
        public IActionResult Index()
        {
            var items = new List<FaqItem>
        {
               new() { Question = "How do I subscribe?",
                Answer = "Go to the Subscribe page, enter your email address and complete the payment." },
                new() { Question = "I did not get the confirmation email. What should I do?",
                Answer = "Check your spam folder first. The email should arrive within one minute. If it is not there, subscribe again with the same address and we will send a new link." },
               new() { Question = "My confirmation link says it has expired.",
                Answer = "Confirmation links are valid for 24 hours. Subscribe again and you will get a new link." },
                new() { Question = "Why do I need to confirm my email?",
               Answer = "Confirming shows that the address is really yours, so nobody can sign you up by mistake." },
                new() { Question = "When does my subscription expire?",
               Answer = "We send you a reminder email 3 days before your subscription ends." },
                new() { Question = "How do I renew my subscription?",
               Answer = "Use the Subscribe page again and complete the payment. Your new period starts after you pay." },
                  new() { Question = "Is my payment safe?",
               Answer = "Payments are handled by our payment provider. Your card details are not stored on our website." },
                new() { Question = "How do I search for an article?",
               Answer = "Use the search box in the top menu. It searches both headlines and article text." },
                 new() { Question = "How do I find news in one topic?",
               Answer = "Use the category links on the front page, for example Sport or Economy, to see only those articles." },
                new() { Question = "What do the Like button and the view count mean?",
               Answer = "The Like button shows how many readers liked an article. The view count shows how many times it has been opened." },
                new() { Question = "Where does the weather and electricity price information come from?",
               Answer = "We collect it automatically from public data services and save it every hour, so you can also see how it changed over time." }
        };
            return View(items);
        }
    }
}
