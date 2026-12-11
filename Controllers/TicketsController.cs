 
using Microsoft.AspNetCore.Mvc;
using HelpDeskPro.Models;

namespace HelpDeskPro.Controllers
{
    public class TicketsController : Controller
    {
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Ticket ticket)
        {
            return RedirectToAction("Index", "Home");
        }
    }
}
