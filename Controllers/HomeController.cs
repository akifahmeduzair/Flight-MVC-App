using Microsoft.AspNetCore.Mvc;
using Flight.Models;
using System.Linq;

namespace Flight.Controllers
{
    public class HomeController : Controller
    {
        private FlightContext context;

        public HomeController(FlightContext ctx)
        {
            context = ctx;
        }

        public IActionResult Index()
        {
            var flights = context.Flights
                .OrderBy(f => f.Date)
                .ToList();

            return View(flights);
        }
    }
}