
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;
using BookNGo_.Models;

namespace BookNGo_.Controllers
{
    public class AdminController : Controller
    {
        private BookNGoContext db = new BookNGoContext();

        // =====================================
        // ADMIN AUTHORIZATION
        // =====================================

        protected override void OnActionExecuting(
            ActionExecutingContext filterContext)
        {
            if (Session["UserId"] == null ||
                Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Admin")
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary
                    {
                        { "controller", "Account" },
                        { "action", "Login" }
                    });

                return;
            }

            base.OnActionExecuting(filterContext);
        }

        // =====================================
        // ADMIN DASHBOARD
        // =====================================

        public ActionResult Index()
        {
            ViewBag.TotalMovies = db.Movies.Count();
            ViewBag.TotalUsers = db.Users.Count(u => u.Role == "Customer");
            ViewBag.TotalBookings = db.Bookings.Count();
            ViewBag.TotalShowtimes = db.Showtimes.Count();

            return View();
        }

        // =====================================
        // MOVIE MANAGEMENT
        // =====================================

        public ActionResult Movies()
        {
            var movies = db.Movies
                           .AsNoTracking()
                           .ToList();

            return View(movies);
        }

        public ActionResult CreateMovie()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateMovie(Movie movie)
        {
            if (movie == null)
                return RedirectToAction("Movies");

            if (!ModelState.IsValid)
                return View(movie);

            db.Movies.Add(movie);
            db.SaveChanges();

            TempData["Message"] = "Movie added successfully!";

            return RedirectToAction("Movies");
        }

        public ActionResult EditMovie(int id)
        {
            var movie = db.Movies.Find(id);

            if (movie == null)
                return HttpNotFound();

            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditMovie(Movie movie)
        {
            if (movie == null)
                return RedirectToAction("Movies");

            if (!ModelState.IsValid)
                return View(movie);

            var existingMovie = db.Movies.Find(movie.MovieId);

            if (existingMovie == null)
                return HttpNotFound();

            existingMovie.Title = movie.Title;
            existingMovie.Description = movie.Description;
            existingMovie.Genre = movie.Genre;
            existingMovie.Language = movie.Language;
            existingMovie.PosterUrl = movie.PosterUrl;
            existingMovie.Price = movie.Price;

            db.SaveChanges();

            TempData["Message"] = "Movie updated successfully!";

            return RedirectToAction("Movies");
        }

        public ActionResult DeleteMovie(int id)
        {
            var movie = db.Movies.Find(id);

            if (movie == null)
                return HttpNotFound();

            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDeleteMovie(int id)
        {
            var movie = db.Movies.Find(id);

            if (movie == null)
                return HttpNotFound();

            bool hasShowtimes =
                db.Showtimes.Any(s => s.MovieId == id);

            if (hasShowtimes)
            {
                TempData["Message"] =
                    "Cannot delete this movie while showtimes exist. Remove its showtimes first.";

                return RedirectToAction("Movies");
            }

            db.Movies.Remove(movie);
            db.SaveChanges();

            TempData["Message"] = "Movie deleted successfully!";

            return RedirectToAction("Movies");
        }

        // =====================================
        // SHOWTIME MANAGEMENT
        // =====================================

        public ActionResult Showtimes()
        {
            var showtimes = db.Showtimes
                              .Include("Movie")
                              .OrderBy(s => s.ShowDate)
                              .ThenBy(s => s.ShowTime)
                              .ToList();

            return View(showtimes);
        }

        // GET: Create Showtime

        public ActionResult CreateShowtime()
        {
            LoadMovies();

            return View();
        }

        // POST: Create Showtime
        // Individual parameters avoid null complex-model binding.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateShowtime(
            int MovieId,
            DateTime ShowDate,
            string ShowTime,
            int TotalSeats)
        {
            TimeSpan parsedTime;

            bool valid = true;

            if (!db.Movies.Any(m => m.MovieId == MovieId))
            {
                ModelState.AddModelError(
                    "MovieId", "Please select a valid movie.");
                valid = false;
            }

            if (ShowDate == DateTime.MinValue)
            {
                ModelState.AddModelError(
                    "ShowDate", "Please select a valid show date.");
                valid = false;
            }

            if (!TimeSpan.TryParse(ShowTime, out parsedTime) ||
                parsedTime < TimeSpan.Zero ||
                parsedTime >= TimeSpan.FromDays(1))
            {
                ModelState.AddModelError(
                    "ShowTime", "Please select a valid show time.");
                valid = false;
            }

            if (TotalSeats <= 0)
            {
                ModelState.AddModelError(
                    "TotalSeats", "Total seats must be greater than zero.");
                valid = false;
            }

            if (!valid)
            {
                LoadMovies(MovieId);

                var invalidShowtime = new Showtime
                {
                    MovieId = MovieId,
                    ShowDate = ShowDate,
                    TotalSeats = TotalSeats
                };

                return View(invalidShowtime);
            }

            var showtime = new Showtime
            {
                MovieId = MovieId,
                ShowDate = ShowDate.Date,
                ShowTime = parsedTime,
                TotalSeats = TotalSeats,
                AvailableSeats = TotalSeats
            };

            db.Showtimes.Add(showtime);
            db.SaveChanges();

            TempData["Message"] = "Showtime added successfully!";

            return RedirectToAction("Showtimes");
        }

        // GET: Edit Showtime

        public ActionResult EditShowtime(int id)
        {
            var showtime = db.Showtimes.Find(id);

            if (showtime == null)
                return HttpNotFound();

            LoadMovies(showtime.MovieId);

            return View(showtime);
        }

        // POST: Edit Showtime
        // Individual parameters avoid null complex-model binding.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditShowtime(
            int ShowtimeId,
            int MovieId,
            DateTime ShowDate,
            string ShowTime,
            int TotalSeats)
        {
            var existing = db.Showtimes.Find(ShowtimeId);

            if (existing == null)
                return HttpNotFound();

            TimeSpan parsedTime;
            bool valid = true;

            if (!db.Movies.Any(m => m.MovieId == MovieId))
            {
                ModelState.AddModelError(
                    "MovieId", "Please select a valid movie.");
                valid = false;
            }

            if (ShowDate == DateTime.MinValue)
            {
                ModelState.AddModelError(
                    "ShowDate", "Please select a valid show date.");
                valid = false;
            }

            if (!TimeSpan.TryParse(ShowTime, out parsedTime) ||
                parsedTime < TimeSpan.Zero ||
                parsedTime >= TimeSpan.FromDays(1))
            {
                ModelState.AddModelError(
                    "ShowTime", "Please select a valid show time.");
                valid = false;
            }

            if (TotalSeats <= 0)
            {
                ModelState.AddModelError(
                    "TotalSeats", "Total seats must be greater than zero.");
                valid = false;
            }

            int bookedSeats =
                existing.TotalSeats - existing.AvailableSeats;

            if (TotalSeats < bookedSeats)
            {
                ModelState.AddModelError(
                    "TotalSeats",
                    "Total seats cannot be less than already booked seats.");

                valid = false;
            }

            if (!valid)
            {
                var invalidShowtime = new Showtime
                {
                    ShowtimeId = ShowtimeId,
                    MovieId = MovieId,
                    ShowDate = ShowDate,
                    TotalSeats = TotalSeats,
                    AvailableSeats = existing.AvailableSeats,
                    ShowTime = existing.ShowTime
                };

                if (TimeSpan.TryParse(ShowTime, out parsedTime))
                    invalidShowtime.ShowTime = parsedTime;

                LoadMovies(MovieId);

                return View(invalidShowtime);
            }

            existing.MovieId = MovieId;
            existing.ShowDate = ShowDate.Date;
            existing.ShowTime = parsedTime;
            existing.TotalSeats = TotalSeats;

            // Preserve already-booked seats.
            existing.AvailableSeats = TotalSeats - bookedSeats;

            db.SaveChanges();

            TempData["Message"] = "Showtime updated successfully!";

            return RedirectToAction("Showtimes");
        }

        // GET: Delete Showtime

        public ActionResult DeleteShowtime(int id)
        {
            var showtime = db.Showtimes
                             .Include("Movie")
                             .FirstOrDefault(s => s.ShowtimeId == id);

            if (showtime == null)
                return HttpNotFound();

            return View(showtime);
        }

        // POST: Confirm Delete Showtime

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDeleteShowtime(int id)
        {
            var showtime = db.Showtimes.Find(id);

            if (showtime == null)
                return HttpNotFound();

            bool hasBookings =
                db.Bookings.Any(b => b.ShowtimeId == id);

            if (hasBookings)
            {
                TempData["Message"] =
                    "Cannot delete this showtime because bookings already exist.";

                return RedirectToAction("Showtimes");
            }

            db.Showtimes.Remove(showtime);
            db.SaveChanges();

            TempData["Message"] = "Showtime deleted successfully!";

            return RedirectToAction("Showtimes");
        }

        // =====================================
        // HELPER METHOD
        // =====================================

        private void LoadMovies(int? selectedMovieId = null)
        {
            ViewBag.MovieId = new SelectList(
                db.Movies.ToList(),
                "MovieId",
                "Title",
                selectedMovieId);
        }

        // =====================================
        // DISPOSE DATABASE CONNECTION
        // =====================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
