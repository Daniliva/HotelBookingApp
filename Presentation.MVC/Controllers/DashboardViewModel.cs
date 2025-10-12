namespace Presentation.MVC.Controllers
{
    public class DashboardViewModel
    {
        public int VisitCount { get; set; }
        public int HotelCount { get; set; }
        public int RoomCount { get; set; }
        public int BookingCount { get; set; }
        public List<int> BookingTrend { get; set; } = new List<int>();
    }
}