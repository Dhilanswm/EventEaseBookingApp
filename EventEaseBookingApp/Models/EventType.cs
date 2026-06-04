using System.ComponentModel.DataAnnotations;

namespace EventEaseBookingApp.Models
{
    public class EventType
    {
        [Key]
        public int EventTypeId { get; set; }

        [Required, StringLength(50)]
        public string TypeName { get; set; } = string.Empty;

        public ICollection<Event>? Events { get; set; }
    }
}
