
using System.Data.Entity;

namespace BookNGo_.Models
{
    public class BookNGoContext : DbContext
    {
        static BookNGoContext()
        {
            // Prevent EF from trying to recreate or
            // validate the existing database model.
            Database.SetInitializer<BookNGoContext>(null);
        }

        public BookNGoContext()
            : base("name=BookNGoDBConnection")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Showtime> Showtimes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ContactUs> ContactUs { get; set; }
        public DbSet<CardPayment> CardPayments { get; set; }
    }
}
