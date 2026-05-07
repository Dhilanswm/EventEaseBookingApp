// Code Attribution
// Usage: Data annotation attributes for validation ([Required], [StringLength], [Display], [DataType])
// Author: Microsoft
// Link: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-8.0
// Date Accessed: May 2026

using System.ComponentModel.DataAnnotations;

namespace EventEaseBookingApp.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Event Name")]
        public string EventName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Display(Name = "Image URL")]
        [DataType(DataType.ImageUrl)]
        public string ImageUrl { get; set; } = "https://picsum.photos/seed/event/400/300"; // placeholder

        // Navigation
        public ICollection<Booking>? Bookings { get; set; }
    }
}