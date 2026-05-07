// Code Attribution
// Usage: Data annotation attributes for validation ([Required], [StringLength], [Display])
// Author: Microsoft
// Link: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-8.0
// Date Accessed: May 2026

using System.ComponentModel.DataAnnotations;

namespace EventEaseBookingApp.Models
{
    public class Venue
    {
        [Key]
        public int VenueId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Venue Name")]
        public string VenueName { get; set; }

        [Required, StringLength(200)]
        public string Location { get; set; }

        [Required]
        [Display(Name = "Capacity")]
        public int Capacity { get; set; }

        [Display(Name = "Image URL")]
        [DataType(DataType.ImageUrl)]
        public string ImageUrl { get; set; } = "https://picsum.photos/seed/venue/400/300"; // placeholder

        // Navigation
        public ICollection<Event>? Events { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
    }
}