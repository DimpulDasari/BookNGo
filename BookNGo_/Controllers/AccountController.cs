using BookNGo_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace BookNGo_.Controllers
{
    public class AccountController : Controller
    {
        private BookNGoContext db = new BookNGoContext();

        // GET: /Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User model)
        {
            if (!ModelState.IsValid) return View(model);

            var exists = db.Users.Any(u => u.Email == model.Email);
            if (exists)
            {
                ModelState.AddModelError("", "Email already registered.");
                return View(model);
            }

            // NOTE: For production, hash the password. Plaintext used here for simplicity.
            db.Users.Add(model);
            db.SaveChanges();

            // Set auth cookie & session
            FormsAuthentication.SetAuthCookie(model.Email, false);
            Session["UserId"] = model.UserId;
            Session["UserName"] = model.Name;

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email and Password required.");
                return View();
            }

            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid credentials.");
                return View();
            }

            FormsAuthentication.SetAuthCookie(user.Email, false);
            Session["UserId"] = user.UserId;
            Session["UserName"] = user.Name;

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Logout
        [Authorize]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }

        // Account/Logout
        [Authorize]
        [HttpGet]
        public ActionResult DeleteAccount()
        {
            // Just show confirmation page
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDeleteAccount()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            var user = db.Users.Find(userId);
            if (user == null) return HttpNotFound();

            // Get all user's bookings
            var bookings = db.Bookings.Where(b => b.UserId == userId).ToList();

            foreach (var booking in bookings)
            {
                // Restore available seats
                var showtime = db.Showtimes.Find(booking.ShowtimeId);
                if (showtime != null)
                    showtime.AvailableSeats += booking.SeatsBooked.Split(',').Length;

                // Remove related payments
                var payments = db.Payments.Where(p => p.BookingId == booking.BookingId).ToList();
                foreach (var p in payments)
                    db.Payments.Remove(p);

                // Remove related card payments
                var cardPayments = db.CardPayments.Where(c => c.BookingId == booking.BookingId).ToList();
                foreach (var cp in cardPayments)
                    db.CardPayments.Remove(cp);

                db.Bookings.Remove(booking);
            }

            // Delete user
            db.Users.Remove(user);
            db.SaveChanges();

            // Logout
            FormsAuthentication.SignOut();
            Session.Clear();
            TempData["Message"] = "Your account and all bookings have been deleted successfully.";

            return RedirectToAction("Index", "Home");
        }
    }
}