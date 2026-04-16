using Authentication.Models;
using Authentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Authentication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ContactService _contactService;

        public HomeController(ILogger<HomeController> logger, ContactService contactService)
        {
            _logger = logger;
            _contactService = contactService;
        }

        [Route("")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("contacts")]
        [Authorize]
        public IActionResult Contacts()
        {
            Contact model = new Contact
            {
                Email = User.Identity.Name
            };

            return View(model);
        }

        [HttpPost]
        [Route("contacts")]
        [Authorize]
        public IActionResult Contacts(Contact model)
        {
            model.Email = User.Identity.Name;

            if (ModelState.IsValid)
            {
                _contactService.AddContact(model);

                TempData["Success"] = "Message sent successfully!";
                return RedirectToAction("Contacts");
            }

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
