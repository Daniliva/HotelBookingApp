using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mapping;

    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<HotelDto, Hotel>();
            CreateMap<RoomDto, Room>();
        CreateMap<Hotel, HotelDto>();
            CreateMap<Room, RoomDto>();
            CreateMap<Booking, BookingDto>();
            CreateMap<RegisterDto, AppUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName));
        }
}

