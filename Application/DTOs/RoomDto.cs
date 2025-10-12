using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hotel ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Hotel ID must be a positive number.")]
        public int HotelId { get; set; }

        [Required(ErrorMessage = "Price per night is required.")]
        [Range(0.01, 10000, ErrorMessage = "Price per night must be between 0.01 and 10,000.")]
        [Display(Name = "Price Per Night")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal PricePerNight { get; set; }

        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, 20, ErrorMessage = "Capacity must be between 1 and 20.")]
        [Display(Name = "Capacity")]
        public int Capacity { get; set; }
    }
}