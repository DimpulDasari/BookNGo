using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace BookNGo_.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ShowtimeId { get; set; }

        [Required]
        public string SeatsBooked { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        [StringLength(50)]
        public string Status { get; set; }

        // Navigation
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ShowtimeId")]
        public virtual Showtime Showtime { get; set; }

        public virtual ICollection<Payment> Payments { get; set; }
        public virtual ICollection<CardPayment> CardPayments { get; set; }

    }
}