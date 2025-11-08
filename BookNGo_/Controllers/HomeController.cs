using BookNGo_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BookNGo_.Controllers
{
    public class HomeController : Controller
    {
        private BookNGoContext db = new BookNGoContext();

        // GET: /
        public ActionResult Index()
        {
            // Fetch 4 random movies each time the home page loads
            var movies = db.Movies
                           .OrderBy(m => Guid.NewGuid()) // randomize order
                           .Take(4)                      // take 4 movies
                           .ToList();

            return View(movies); // View expects IEnumerable<Movie>
        }

        public ActionResult FindUs()
        {
            return View(); // static view
        }

        [HttpGet]
        public ActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactUs model)
        {
            if (!ModelState.IsValid) return View(model);

            model.SentDate = DateTime.Now;
            db.ContactUs.Add(model);
            db.SaveChanges();

            ViewBag.Message = "Thank you — we received your message.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}