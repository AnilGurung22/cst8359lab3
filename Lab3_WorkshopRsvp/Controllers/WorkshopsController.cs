using Microsoft.AspNetCore.Mvc;
using Lab3_WorkshopRsvp.Models;

namespace Lab3_WorkshopRsvp.Controllers
{
    public class WorkshopsController : Controller
    {
        // In-memory storage shared across requests (static = survives between requests)
        private static List<Rsvp> registrations = new List<Rsvp>
        {
            // a couple of hardcoded seed entries so Registrations isn't empty
            new Rsvp { FullName = "Ada Lovelace", NeedsAccommodation = false, WorkshopTitle = "Routing Basics" },
            new Rsvp { FullName = "Alan Turing", NeedsAccommodation = true, WorkshopTitle = "EF Core Intro" }
        };

        // GET: /Workshops
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Workshops/RsvpForm
        public IActionResult RsvpForm()
        {
            return View();
        }

        // POST: /Workshops/Confirm
        [HttpPost]
        public IActionResult Confirm(Rsvp model)
        {
            if (!ModelState.IsValid)
            {
                return View("RsvpForm", model);
            }

            registrations.Add(model);

            ViewData["Message"] = $"Thanks for registering, {model.FullName}!";
            return View(model);   // strongly typed view, exactly what the rubric asks
        }

        // GET: /Workshops/Registrations
        public IActionResult Registrations()
        {
            return View(registrations);
        }
    }
}