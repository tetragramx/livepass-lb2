using System;

namespace LivePass.Models
{
    public class EventModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Today;
        public string Location { get; set; } = string.Empty;
        public int Price { get; set; }
    }
}
