using Microsoft.AspNetCore.Mvc;
using Flight.Models;

namespace Flight.Controllers
{
    public class FlightController : Controller
    {
        private FlightContext context;

        public FlightController(FlightContext ctx)
        {
            context = ctx;
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            return View("Edit", new FlightItem());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";
            var flight = context.Flights.Find(id);
            return View(flight);
        }

        [HttpPost]
        public IActionResult Edit(FlightItem flight)
        {
            if (ModelState.IsValid)
{
    if (flight.FlightItemId == 0)
        context.Flights.Add(flight);
    else
        context.Flights.Update(flight);

    context.SaveChanges();
    return RedirectToAction("Index", "Home");
}

    ViewBag.Action =
        (flight.FlightItemId == 0) ? "Add" : "Edit";

            return View(flight);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var flight = context.Flights.Find(id);
            return View(flight);
        }

        [HttpPost]
        public IActionResult Delete(FlightItem flight)
        {
            context.Flights.Remove(flight);
            context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
    }
}


