using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Services;
using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(configuration.GetConnectionString("DefaultConnection"),
                    new MySqlServerVersion(new Version(8, 0, 25))));
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IHotelRepository, HotelRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IHotelService, HotelService>();
            services.AddScoped<StatsService>();
            services.AddScoped<IAuthService, AuthService>();

     
            services.AddMemoryCache();

        
            Log.Logger = new LoggerConfiguration()
                .WriteTo.File("logs/hotelbooking-.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();
            services.AddLogging(logging =>
            {
                logging.AddSerilog();
            });

            return services;
        }
    }
}
