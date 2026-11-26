
using BookNGo_.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace BookNGo_.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private BookNGoContext db = new BookNGoContext();

        // =====================================
        // ADMIN: VIEW ALL BOOKINGS
        // URL: /Booking
        // =====================================

        [AllowAnonymous]
        public ActionResult Index()
        {
            if (Session["UserId"] == null ||
                Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var bookings = db.Bookings
                .Include(b => b.User)
                .Include(b => b.Showtime.Movie)
                .OrderByDescending(b => b.BookingId)
                .ToList();

            return View(bookings);
        }

        // =====================================
        // CUSTOMER: SELECT SEATS
        // =====================================

        public ActionResult SelectSeats(int id)
        {
            var showtime = db.Showtimes.Find(id);

            if (showtime == null)
                return HttpNotFound();

            var movie = db.Movies.Find(showtime.MovieId);
            ViewBag.Movie = movie;

            var bookedSeatStrings = db.Bookings
                .Where(b => b.ShowtimeId == id &&
                            b.Status != "Cancelled")
                .Select(b => b.SeatsBooked)
                .ToList();

            ViewBag.BookedSeats = bookedSeatStrings;

            return View(showtime);
        }

        // =====================================
        // CUSTOMER: BOOK SEATS
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Book(int showtimeId, string selectedSeats)
        {
            int userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(selectedSeats))
            {
                TempData["Error"] = "Please select at least one seat.";

                return RedirectToAction(
                    "SelectSeats", new { id = showtimeId });
            }

            var showtime = db.Showtimes.Find(showtimeId);

            if (showtime == null)
                return HttpNotFound();

            var movie = db.Movies.Find(showtime.MovieId);

            var seatList = selectedSeats
                .Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .Distinct()
                .ToList();

            int seatCount = seatList.Count;

            if (seatCount == 0)
            {
                TempData["Error"] = "Please select at least one seat.";

                return RedirectToAction(
                    "SelectSeats", new { id = showtimeId });
            }

            if (showtime.AvailableSeats < seatCount)
            {
                TempData["Error"] = "Not enough seats available.";

                return RedirectToAction(
                    "SelectSeats", new { id = showtimeId });
            }

            decimal total = movie.Price * seatCount;

            var booking = new Booking
            {
                UserId = userId,
                ShowtimeId = showtimeId,
                SeatsBooked = string.Join(",", seatList),
                TotalAmount = total,
                Status = "Pending"
            };

            showtime.AvailableSeats -= seatCount;

            db.Bookings.Add(booking);
            db.SaveChanges();

            return RedirectToAction(
                "Payment", new { bookingId = booking.BookingId });
        }

        // =====================================
        // CUSTOMER: PAYMENT PAGE
        // =====================================

        public ActionResult Payment(int bookingId)
        {
            var booking = db.Bookings.Find(bookingId);

            if (booking == null ||
                booking.UserId != GetCurrentUserId())
                return HttpNotFound();

            return View(booking);
        }

        // =====================================
        // CUSTOMER: PROCESS PAYMENT
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProcessPayment(
            int bookingId,
            string paymentMode,
            string cardName,
            string cardNumber,
            string expiryDate,
            string cvv)
        {
            int userId = GetCurrentUserId();

            var booking = db.Bookings.FirstOrDefault(
                b => b.BookingId == bookingId &&
                     b.UserId == userId);

            if (booking == null)
                return HttpNotFound();

            if (paymentMode == "Pay at Counter")
            {
                booking.Status = "Pay at Counter";

                var payment = new Payment
                {
                    BookingId = bookingId,
                    Amount = booking.TotalAmount,
                    PaymentMode = "Pay at Counter",
                    PaymentDate = DateTime.Now
                };

                db.Payments.Add(payment);
            }
            else if (paymentMode == "Debit Card")
            {
                string masked = string.Empty;

                if (!string.IsNullOrEmpty(cardNumber) &&
                    cardNumber.Length >= 4)
                {
                    masked = "XXXX-XXXX-XXXX-" +
                        cardNumber.Substring(cardNumber.Length - 4);
                }

                var payment = new Payment
                {
                    BookingId = bookingId,
                    Amount = booking.TotalAmount,
                    PaymentMode = "Debit Card",
                    PaymentDate = DateTime.Now
                };

                db.Payments.Add(payment);

                var cardPayment = new CardPayment
                {
                    BookingId = bookingId,
                    CardHolderName = string.IsNullOrEmpty(cardName)
                        ? "N/A" : cardName,
                    MaskedCardNumber = masked,
                    PaymentDate = DateTime.Now
                };

                db.CardPayments.Add(cardPayment);

                booking.Status = "Confirmed";
            }
            else
            {
                TempData["Error"] =
                    "Please select a payment option.";

                return RedirectToAction(
                    "Payment", new { bookingId });
            }

            try
            {
                db.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var fullError = new System.Text.StringBuilder();

                foreach (var eve in ex.EntityValidationErrors)
                {
                    fullError.AppendLine(
                        "Entity: " +
                        eve.Entry.Entity.GetType().Name);

                    foreach (var ve in eve.ValidationErrors)
                    {
                        fullError.AppendLine(
                            ve.PropertyName + ": " +
                            ve.ErrorMessage);
                    }
                }

                TempData["Error"] = fullError.ToString();

                return RedirectToAction(
                    "Payment", new { bookingId });
            }

            TempData["Message"] =
                "Payment successful! Booking confirmed.";

            return RedirectToAction(
                "Confirmation", new { bookingId });
        }

        // =====================================
        // CUSTOMER: BOOKING CONFIRMATION
        // =====================================

        public ActionResult Confirmation(int bookingId)
        {
            var booking = db.Bookings.Find(bookingId);

            if (booking == null ||
                booking.UserId != GetCurrentUserId())
                return HttpNotFound();

            return View(booking);
        }

        // =====================================
        // CUSTOMER: MY BOOKINGS
        // =====================================

        public ActionResult MyBookings()
        {
            int userId = GetCurrentUserId();

            var bookings = db.Bookings
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingId)
                .ToList();

            return View(bookings);
        }

        // =====================================
        // GET CURRENT USER
        // =====================================

        private int GetCurrentUserId()
        {
            if (Session["UserId"] == null)
                return 0;

            return Convert.ToInt32(Session["UserId"]);
        }

        // =====================================
        // DISPOSE
        // =====================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
