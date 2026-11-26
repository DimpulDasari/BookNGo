
using BookNGo_.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace BookNGo_.Controllers
{
    public class AccountController : Controller
    {
        private BookNGoContext db = new BookNGoContext();

        // =====================================
        // GET: REGISTER
        // =====================================

        [HttpGet]
        public ActionResult Register()
        {
            return View(new User());
        }

        // =====================================
        // POST: REGISTER NEW CUSTOMER
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User model)
        {
            if (model == null)
            {
                ModelState.AddModelError(
                    "", "Invalid registration details.");

                return View(new User());
            }

            // Clean input
            model.Name = model.Name == null
                ? ""
                : model.Name.Trim();

            model.Email = model.Email == null
                ? ""
                : model.Email.Trim();

            // Always assign Customer role
            model.Role = "Customer";

            // Validate entered details
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check whether email already exists
            bool emailExists = db.Users.Any(
                u => u.Email == model.Email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already registered. Please use another email.");

                return View(model);
            }

            try
            {
                // Create new customer
                User newUser = new User
                {
                    Name = model.Name,
                    Email = model.Email,
                    Password = model.Password,
                    Role = "Customer"
                };

                // Save customer to database
                db.Users.Add(newUser);
                db.SaveChanges();

                // Automatically authenticate new customer
                FormsAuthentication.SetAuthCookie(
                    newUser.Email, false);

                // Store customer details in session
                Session["UserId"] = newUser.UserId;
                Session["UserName"] = newUser.Name;
                Session["UserRole"] = newUser.Role;

                TempData["Message"] =
                    "Account created successfully! Welcome to BookNGo.";

                return RedirectToAction("Index", "Home");
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var entityError in ex.EntityValidationErrors)
                {
                    foreach (var error in entityError.ValidationErrors)
                    {
                        ModelState.AddModelError(
                            error.PropertyName,
                            error.ErrorMessage);
                    }
                }

                return View(model);
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to create your account. Please check your details and try again.");

                return View(model);
            }
        }

        // =====================================
        // GET: LOGIN
        // =====================================

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // =====================================
        // POST: LOGIN
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            email = email == null ? "" : email.Trim();

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(
                    "",
                    "Email and Password are required.");

                return View();
            }

            var user = db.Users.FirstOrDefault(
                u => u.Email == email &&
                     u.Password == password);

            if (user == null)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid email or password.");

                return View();
            }

            // Authentication
            FormsAuthentication.SetAuthCookie(
                user.Email, false);

            // Store session details
            Session["UserId"] = user.UserId;
            Session["UserName"] = user.Name;
            Session["UserRole"] = user.Role;

            // Redirect according to role
            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }

        // =====================================
        // LOGOUT
        // =====================================

        [Authorize]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Index", "Home");
        }

        // =====================================
        // GET: DELETE ACCOUNT
        // =====================================

        [Authorize]
        [HttpGet]
        public ActionResult DeleteAccount()
        {
            return View();
        }

        // =====================================
        // POST: CONFIRM DELETE ACCOUNT
        // =====================================

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDeleteAccount()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login");
            }

            int userId = Convert.ToInt32(
                Session["UserId"]);

            var user = db.Users.Find(userId);

            if (user == null)
            {
                return HttpNotFound();
            }

            // Get customer's bookings
            var bookings = db.Bookings
                .Where(b => b.UserId == userId)
                .ToList();

            foreach (var booking in bookings)
            {
                // Restore available seats
                var showtime = db.Showtimes.Find(
                    booking.ShowtimeId);

                if (showtime != null)
                {
                    int bookedSeatCount =
                        string.IsNullOrWhiteSpace(booking.SeatsBooked)
                        ? 0
                        : booking.SeatsBooked
                            .Split(',')
                            .Length;

                    showtime.AvailableSeats += bookedSeatCount;
                }

                // Delete related payments
                var payments = db.Payments
                    .Where(p => p.BookingId == booking.BookingId)
                    .ToList();

                foreach (var payment in payments)
                {
                    db.Payments.Remove(payment);
                }

                // Delete related card payments
                var cardPayments = db.CardPayments
                    .Where(c => c.BookingId == booking.BookingId)
                    .ToList();

                foreach (var cardPayment in cardPayments)
                {
                    db.CardPayments.Remove(cardPayment);
                }

                // Delete booking
                db.Bookings.Remove(booking);
            }

            // Delete customer
            db.Users.Remove(user);

            db.SaveChanges();

            // Logout
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();

            TempData["Message"] =
                "Your account and bookings have been deleted successfully.";

            return RedirectToAction("Index", "Home");
        }

        // =====================================
        // DISPOSE DATABASE CONNECTION
        // =====================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
