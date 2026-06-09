using System.Collections.Generic;

namespace LivePass.Services
{
    public static class BookingsService
    {
        private static List<LivePass.Models.BookingModel> _bookings = new List<LivePass.Models.BookingModel>();

        public static IReadOnlyList<LivePass.Models.BookingModel> All => _bookings.AsReadOnly();

        public static void Add(LivePass.Models.BookingModel b)
        {
            _bookings.Add(b);
        }

        public static LivePass.Models.BookingModel? Get(int index)
        {
            if (index >= 0 && index < _bookings.Count) return _bookings[index];
            return null;
        }
    }
}
