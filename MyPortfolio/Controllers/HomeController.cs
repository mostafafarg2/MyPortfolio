using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models;
using System.Diagnostics;

namespace MyPortfolio.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var projects = new List<Project>
            {
                new Project
                {
                    Title = "Route Store",
                    Description = "A complete e-commerce web application built independently with ASP.NET Core MVC. Includes products, categories, brands, search, filtering, pagination, cart, checkout, wishlist, reviews, and role-based authentication.",
                    Technologies = new List<string> { "ASP.NET Core MVC", "EF Core", "SQL Server", "Identity", "Bootstrap" },
                    LiveUrl = null,
                    GitHubUrl = null
                },
                new Project
                {
                    Title = "Online Store",
                    Description = "University graduation project: an ASP.NET MVC admin portal plus a customer-facing Web API for an e-commerce platform, with a custom product design feature. Built in a team of 5.",
                    Technologies = new List<string> { "ASP.NET MVC", "Web API", "SQL Server", "Postman" },
                    LiveUrl = null,
                    GitHubUrl = null
                },
                new Project
                {
                    Title = "Quran Readers",
                    Description = "A multi-page front-end app for browsing Quran reciters and Surahs, with a custom audio player, favorites, and a Dark/Light mode toggle.",
                    Technologies = new List<string> { "HTML5", "CSS3", "JavaScript", "Bootstrap" },
                    LiveUrl = null,
                    GitHubUrl = null
                }
            };

            return View(projects);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
