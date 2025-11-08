using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace BookNGo_.Models
{
    public class Showtime
    {
        [Key]
        public int ShowtimeId { get; set; }

        [Required]
        public int MovieId { get; set; }

        [Required]
        public DateTime ShowDate { get; set; }

        [Required]
        public TimeSpan ShowTime { get; set; }

        [Required]
        public int TotalSeats { get; set; }

        [Required]
        public int AvailableSeats { get; set; }

        // Navigation
        [ForeignKey("MovieId")]
        public virtual Movie Movie { get; set; }
        public virtual ICollection<Booking> Bookings { get; set; }
    }
}