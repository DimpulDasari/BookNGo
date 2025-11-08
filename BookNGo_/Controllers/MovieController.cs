using BookNGo_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BookNGo_.Controllers
{
    public class MovieController : Controller
    {
        private BookNGoContext db = new BookNGoContext();

        // GET: /Movie
        public ActionResult Index()
        {
            var movies = db.Movies.ToList();
            return View(movies);
        }

        // GET: /Movie/Details/5
        public ActionResult Details(int id)
        {
            var movie = db.Movies.Find(id);
            if (movie == null) return HttpNotFound();

            // fetch showtimes for that movie
            var showtimes = db.Showtimes.Where(s => s.MovieId == id).OrderBy(s => s.ShowDate).ThenBy(s => s.ShowTime).ToList();
            ViewBag.Showtimes = showtimes;
            return View(movie);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}