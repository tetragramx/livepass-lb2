using System;
using System.ComponentModel.DataAnnotations;

namespace LivePass.Models
{
    public class BookingModel
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string EventType { get; set; } = "Concert";

        [Required]
        public DateTime Date { get; set; }

        [Range(1, 10)]
        public int Tickets { get; set; } = 1;

        public bool WantsNewsletter { get; set; }

        // Ticket category for radio buttons
        public string TicketCategory { get; set; } = "Standard";
    }
}
