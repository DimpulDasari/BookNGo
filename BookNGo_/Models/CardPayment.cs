using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace BookNGo_.Models
{
    public class CardPayment
    {
        [Key]
        public int CardPaymentId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [StringLength(100)]
        public string CardHolderName { get; set; }

        [StringLength(20)]
        public string MaskedCardNumber { get; set; }

        public DateTime PaymentDate { get; set; }

        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }
    }
}