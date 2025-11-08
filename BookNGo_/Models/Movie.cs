using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookNGo_.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }
        public string Description { get; set; }

        [StringLength(50)]
        public string Genre { get; set; }

        [StringLength(50)]
        public string Language { get; set; }

        [StringLength(200)]
        public string PosterUrl { get; set; }

        [Required]
        public decimal Price { get; set; }

        // Navigation
        public virtual ICollection<Showtime> Showtimes { get; set; }
    }
}