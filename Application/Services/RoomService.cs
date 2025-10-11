using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class RoomService : GenericService<Room, RoomDto>, IRoomService
{
    public RoomService(IRoomRepository roomRepo, IMapper mapper) : base(roomRepo, mapper) { }
}