using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Room ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Room ID must be a positive number.")]
        [Display(Name = "Room")]
        public int RoomId { get; set; }

        [Display(Name = "User ID")]
        public string? UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Check-in date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-In Date")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Check-out date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-Out Date")]
        public DateTime CheckOutDate { get; set; }
    }
}