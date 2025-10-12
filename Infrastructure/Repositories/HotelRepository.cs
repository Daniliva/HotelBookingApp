using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class HotelRepository : Repository<Hotel>, IHotelRepository
    {
        public HotelRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Hotel>> SearchByCityAsync(string city)
        {
            return await base.context.Hotels.Include(x=>x.Rooms).Where(h => h.Address.Contains(city)).ToListAsync();
        }
        public override async Task<Hotel?> GetByIdAsync(int id) => await context.Set<Hotel>().Include(x=>x.Rooms).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
    }
}