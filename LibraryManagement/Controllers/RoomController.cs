using AutoMapper;
using LibraryManagement.Business.DTOs.StudyRoomDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//todo: add authorization to the controller
//todo: response helper class for standardizing responses
namespace LibraryManagement.API.Controllers
{
    public class RoomController(
        IRepository<StudyRoom> roomRepository,
        IRepository<Amenity> amenityRepository,
        IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllRooms()
        {
            var rooms = await roomRepository.GetAllAsync(q =>
                q.Include(r => r.Library)
                 .Include(r => r.RoomAmenities)
                    .ThenInclude(ra => ra.Amenity));

            var roomDtos = mapper.Map<List<StudyRoomReturnDto>>(rooms);

            return Ok(roomDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomById(Guid id)
        {
            var room = await roomRepository.GetByFilterAsync(
                r => r.Id == id,
                q => q.Include(r => r.Library)
                      .Include(r => r.RoomAmenities)
                        .ThenInclude(ra => ra.Amenity));

            if (room == null)
                return NotFound();

            var roomDto = mapper.Map<StudyRoomReturnDto>(room);

            return Ok(roomDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] StudyRoomCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Message = "Invalid filter data",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                });
            }

            var room = mapper.Map<StudyRoom>(dto);

            if (roomRepository.IsExistAsync(r => r.Name == room.Name && r.LibraryId == room.LibraryId).Result)
                return BadRequest($"Room with name '{room.Name}' already exists in the library with id '{room.LibraryId}'.");

            room.RoomAmenities = new List<RoomAmenities>();

            foreach (var amenityId in dto.AmenityIds)
            {
                var amenity = await amenityRepository.GetByIdAsync(amenityId);

                if (amenity == null)
                    return BadRequest($"Amenity with id '{amenityId}' was not found.");

                room.RoomAmenities.Add(new RoomAmenities
                {
                    AmenityId = amenityId
                });
            }

            await roomRepository.AddAsync(room);
            await roomRepository.SaveChangesAsync();

            room = await roomRepository.GetByFilterAsync(
                r => r.Id == room.Id,
                q => q.Include(r => r.Library)
                      .Include(r => r.RoomAmenities)
                        .ThenInclude(ra => ra.Amenity));

            return CreatedAtAction(
                nameof(GetRoomById),
                new { id = room!.Id },
                mapper.Map<StudyRoomReturnDto>(room));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(Guid id, [FromBody] StudyRoomUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Message = "Invalid filter data",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                });
            }

            var room = await roomRepository.GetByFilterAsync(
                r => r.Id == id,
                q => q.Include(r => r.RoomAmenities));

            if (room == null)
                return NotFound();

            room.Name = dto.Name;
            room.Capacity = dto.Capacity;
            room.IsAvailable = dto.IsAvailable;
            room.LibraryId = dto.LibraryId;

            room.RoomAmenities.Clear();

            foreach (var amenityId in dto.AmenityIds)
            {
                var amenity = await amenityRepository.GetByIdAsync(amenityId);

                if (amenity == null)
                    return BadRequest($"Amenity with id '{amenityId}' was not found.");

                room.RoomAmenities.Add(new RoomAmenities
                {
                    RoomId = room.Id,
                    AmenityId = amenityId
                });
            }

            roomRepository.Update(room);
            await roomRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(Guid id)
        {
            var room = await roomRepository.GetByIdAsync(id);

            if (room == null)
                return NotFound();

            roomRepository.Delete(id);
            await roomRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}