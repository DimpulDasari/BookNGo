
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookNGo_.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required, StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(100)]
        public string Password { get; set; }

        // User Role: Admin or Customer
        [Required, StringLength(20)]
        public string Role { get; set; }

        // Navigation Property
        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
