using System.Diagnostics;
using lab2_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab2_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var model = new AboutMeViewModel
            {
                FullName = "Ravi Patoliya",
                StudentNumber = "041103225",
                EmailMasked = "pato0031@****.ca",
                AboutParagraph = "My name is Ravi. I'm studying in algonquin college. Currently, i'm in level 6. I like playing cricket.",
                CourseExpectationsParagraph = "In this course, I expect to gain a strong understanding of C# programming and the ASP.NET Core MVC framework. I want to learn how to design well-structured web applications using the MVC pattern, work with controllers, views, and models effectively, and follow proper coding and software design practices. I also expect to improve my problem-solving skills, understand how modern web applications are built and deployed, and gain hands-on experience that will be useful for real-world software development projects."
            };

            model.QaList = new List<QaItem>
    {
        new QaItem { Number = 1, Question = "Is C# a strongly or loosely typed language? Why?", Answer = "C# is strongly typed because variables have specific types, and the compiler checks type correctness to prevent invalid operations unless you explicitly convert types." },

        new QaItem { Number = 2, Question = "Is C# declarative or imperative? Why?", Answer = "C# is mainly imperative because you write step-by-step instructions (statements) that change program state. It also supports some declarative styles (like LINQ), but the core is imperative." },

        new QaItem { Number = 3, Question = "Explain anonymous types in C#, why we use them, and give an example.", Answer = "Anonymous types are temporary object types created without a class definition, usually for quick grouping of values (often with LINQ). Example: var p = new { Name = \"Ravi\", Age = 19 };" },

        new QaItem { Number = 4, Question = "What is the difference between a Value Type and a Reference type?", Answer = "Value types store the actual data directly (usually on the stack) and are copied by value (e.g., int, bool, struct). Reference types store a reference to the data (on the heap) and copying copies the reference (e.g., class, string, arrays)." },

        new QaItem { Number = 5, Question = "What is a ‘Property’ in C# as it relates to classes and objects?", Answer = "A property is a member that provides controlled access to a field using get/set accessors. It looks like a field but works like methods for encapsulation." },

        new QaItem { Number = 6, Question = "Describe the MVC design pattern. Explain its components.", Answer = "MVC separates an app into Model (data + rules), View (UI), and Controller (handles requests, prepares data, chooses views). This separation makes code cleaner, easier to test, and easier to maintain." },

        new QaItem { Number = 7, Question = "Describe the purpose of the Program.cs class in this project.", Answer = "Program.cs is the entry point. It configures services (like MVC), middleware (routing, static files), and starts the web server so the app can handle HTTP requests." },

        new QaItem { Number = 8, Question = "MVC Core applications can ‘host’ themselves: true or false.", Answer = "True. ASP.NET Core apps are self-hosted (typically using Kestrel) and can also run behind IIS, Nginx, or other reverse proxies." },

        new QaItem { Number = 9, Question = "Explain what happens in memory when we make a value type nullable.", Answer = "A nullable value type (like int?) becomes a structure that stores the value plus a flag (HasValue). So it uses extra memory to track whether it contains a real value or null." },

        new QaItem { Number = 10, Question = "Explain implicit types and why we use them and give an example.", Answer = "Implicit typing uses var so the compiler infers the type from the assigned value. It improves readability when the type is obvious. Example: var count = 10; (count is int)." },

        new QaItem { Number = 11, Question = "Explain Git flow and why we use it.", Answer = "Git flow is a branching strategy (main, develop, feature, release, hotfix) used to organize teamwork, reduce conflicts, and keep stable code in main while work happens in separate branches." },

        new QaItem { Number = 12, Question = "Explain dependency injection and why we use it?", Answer = "Dependency injection provides required services/objects from a container instead of creating them directly. It improves modularity, testing (easy mocking), and maintainability." },
    };

            return View(model);//Data is passed from Controller to View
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
