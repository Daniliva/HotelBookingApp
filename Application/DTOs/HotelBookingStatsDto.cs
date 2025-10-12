using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class HotelBookingStatsDto
    {
        [Display(Name = "Hotel Name")]
        public string HotelName { get; set; } = string.Empty;

        [Display(Name = "Booking Count")]
        public int BookingCount { get; set; }
    }
}