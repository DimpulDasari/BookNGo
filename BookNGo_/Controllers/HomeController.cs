
using BookNGo_.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace BookNGo_.Controllers
{
    public class HomeController : Controller
    {
        private BookNGoContext db = new BookNGoContext();

        // GET: /
        public ActionResult Index()
        {
            // Fetch movies from database without tracking
            var allMovies = db.Movies
                              .AsNoTracking()
                              .ToList();

            // Select 4 random movies
            var movies = allMovies
                         .OrderBy(m => Guid.NewGuid())
                         .Take(4)
                         .ToList();

            return View(movies);
        }

        // Find Us page
        public ActionResult FindUs()
        {
            return View();
        }

        // GET: Contact
        [HttpGet]
        public ActionResult Contact()
        {
            return View();
        }

        // POST: Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactUs model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.SentDate = DateTime.Now;

            db.ContactUs.Add(model);
            db.SaveChanges();

            ViewBag.Message =
                "Thank you — we received your message.";

            return View();
        }

        // Dispose database connection
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
