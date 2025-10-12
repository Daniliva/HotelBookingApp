using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IHotelRepository : IRepository<Hotel>
    {
        Task<IEnumerable<Hotel>> SearchByCityAsync(string city);
    }
}