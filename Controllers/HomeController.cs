using Microsoft.AspNetCore.Mvc;

namespace SP2026_Assignment3_amcdavid.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Welcome to Movie & Actor Sentiment Explorer";
            ViewData["Intro"] = "Explore movies and actors, see Reddit reactions, and check sentiment analysis for each!";
            return View();
        }
    }
}