using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.DTOs;
using Application.Services.Interfaces;
using Dapper;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly IConfiguration _config;

    public AuthService(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IConfiguration config)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _config = config;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) != null)
            return new AuthResponseDto { Message = "Email already exists" };

        var user = new AppUser { UserName = dto.Email, Email = dto.Email, FullName = dto.FullName };
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return new AuthResponseDto { Message = string.Join(", ", result.Errors.Select(e => e.Description)) };

        if (!await _roleManager.RoleExistsAsync(dto.Role))
            await _roleManager.CreateAsync(new AppRole { Name = dto.Role, Description = $"{dto.Role} role" });
        await _userManager.AddToRoleAsync(user, dto.Role);

        return new AuthResponseDto { Message = "Registration successful", Token = GenerateJwtToken(user) };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return new AuthResponseDto { Message = "Invalid email or password" };

        return new AuthResponseDto { Message = "Login successful", Token = GenerateJwtToken(user) };
    }

    private string GenerateJwtToken(AppUser user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.GivenName, user.FullName)
        };
        var roles = _userManager.GetRolesAsync(user).Result;
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}





    public interface IStatsService
    {
        Task<int> GetBookingCountAsync(DateTime start, DateTime end);
        Task<decimal> GetTotalRevenueAsync(DateTime start, DateTime end);
        Task<double> GetRoomOccupancyRateAsync(DateTime start, DateTime end);
        Task<IEnumerable<HotelBookingStatsDto>> GetTopHotelsByBookingsAsync(DateTime start, DateTime end, int limit);
}




    public class StatsService : IStatsService
    {
        private readonly string _connString;

        public StatsService(IConfiguration config)
        {
            _connString = config.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException(nameof(config), "Connection string 'DefaultConnection' not found.");
        }

        public async Task<int> GetBookingCountAsync(DateTime start, DateTime end)
        {
            using var conn = new MySqlConnection(_connString);
            return await conn.QuerySingleAsync<int>(
                "SELECT COUNT(*) FROM Bookings WHERE CheckInDate >= @Start AND CheckOutDate <= @End",
                new { Start = start, End = end });
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime start, DateTime end)
        {
            using var conn = new MySqlConnection(_connString);
            return await conn.QuerySingleAsync<decimal>(
                @"SELECT COALESCE(SUM(DATEDIFF(LEAST(b.CheckOutDate, @End), GREATEST(b.CheckInDate, @Start)) * r.PricePerNight), 0)
                  FROM Bookings b
                  JOIN Rooms r ON b.RoomId = r.Id
                  WHERE b.CheckInDate <= @End AND b.CheckOutDate >= @Start",
                new { Start = start, End = end });
        }

        public async Task<double> GetRoomOccupancyRateAsync(DateTime start, DateTime end)
        {
            using var conn = new MySqlConnection(_connString);
            var daysInRange = (end - start).TotalDays;
            if (daysInRange <= 0) return 0;

            var totalRoomDays = await conn.QuerySingleAsync<int>("SELECT COUNT(*) FROM Rooms") * daysInRange;
            var bookedDays = await conn.QuerySingleAsync<int>(
                @"SELECT SUM(DATEDIFF(LEAST(CheckOutDate, @End), GREATEST(CheckInDate, @Start)))
                  FROM Bookings 
                  WHERE CheckInDate <= @End AND CheckOutDate >= @Start",
                new { Start = start, End = end });

            return totalRoomDays > 0 ? (bookedDays / totalRoomDays) * 100 : 0;
        }

        public async Task<IEnumerable<HotelBookingStatsDto>> GetTopHotelsByBookingsAsync(DateTime start, DateTime end, int limit)
        {
            using var conn = new MySqlConnection(_connString);
            return await conn.QueryAsync<HotelBookingStatsDto>(
                @"SELECT h.Name AS HotelName, COUNT(b.Id) AS BookingCount
                  FROM Hotels h
                  JOIN Rooms r ON h.Id = r.HotelId
                  JOIN Bookings b ON r.Id = b.RoomId
                  WHERE b.CheckInDate >= @Start AND b.CheckOutDate <= @End
                  GROUP BY h.Id, h.Name
                  ORDER BY BookingCount DESC
                  LIMIT @Limit",
                new { Start = start, End = end, Limit = limit });
        }
    }


