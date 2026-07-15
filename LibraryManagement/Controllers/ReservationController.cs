using AutoMapper;
using LibraryManagement.Business.DTOs.ReservationDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    public class ReservationController(
        IRepository<RoomReservation> reservationRepository,
        IRepository<StudyRoom> roomRepository,
        IMapper mapper
        ) : BaseController

    {
        //todo: authorize
        //[Authorize]
        [HttpPost]
        public async Task<IActionResult> Reserve([FromBody] ReservationCreateDto dto)
        {

            if (dto == null)
                return BadRequest("DTO is null");

            if (roomRepository == null)
                return StatusCode(500, "roomRepository is null");

            if (reservationRepository == null)
                return StatusCode(500, "reservationRepository is null");

            if (mapper == null)
                return StatusCode(500, "mapper is null");

            var room = await roomRepository.GetByIdAsync(dto.StudyRoomId);

            if (room is null)
                return NotFound("Study room not found.");

            // Check if the selected hour is already reserved
            bool isReserved = await reservationRepository.IsExistAsync(r =>
                r.StudyRoomId == dto.StudyRoomId &&
                r.ReservationDate == DateOnly.FromDateTime(dto.ReservationDate) &&
                r.StartTime == dto.StartTime);

            if (isReserved)
                return BadRequest("This time slot is already reserved.");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId is null)
                return Unauthorized();

            var reservation = mapper.Map<RoomReservation>(dto);

            reservation.ReservationDate = DateOnly.FromDateTime(dto.ReservationDate);
            reservation.UserId = userId;
            reservation.EndTime = dto.StartTime.Add(TimeSpan.FromHours(1));

            await reservationRepository.AddAsync(reservation);
            await reservationRepository.SaveChangesAsync();

            return Ok("Reservation created successfully.");
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetUserReservations()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId is null)
                return Unauthorized();
            //var reservations = await reservationRepository.GetAllAsync(r => r.UserId == userId)
            //    .Include(r => r.StudyRoom)
            //    .Include(r => r.StudyRoom.Library)
            //    .Include(r => r.User);

            //var reservations = await reservationRepository.GetAllAsync
            //    (q => q,
            //    r => r.UserId == userId
            //    .Include(r => r.StudyRoom)
            //     .ThenInclude(sr => sr.Library)
            //     .Include(r => r.User);

            var reservations = await reservationRepository.Query()
                .Where(r => r.UserId == userId)
                .Include(r => r.StudyRoom)
                    .ThenInclude(sr => sr.Library)
                .Include(r => r.User)
                .ToListAsync();

            var reservationDtos = mapper.Map<List<ReservationReturnDto>>(reservations);

            foreach (var reservationDto in reservationDtos)
            {
                reservationDto.RoomName = reservations
                    .FirstOrDefault(r => r.Id == reservationDto.Id)?.StudyRoom?.Name ?? string.Empty;
                reservationDto.LibraryName = reservations
                    .FirstOrDefault(r => r.Id == reservationDto.Id)?.StudyRoom?.Library?.Name ?? string.Empty;
                reservationDto.UserName = reservations
                    .FirstOrDefault(r => r.Id == reservationDto.Id)?.User?.UserName ?? string.Empty;
            }

            return Ok(reservationDtos);
        }


        [HttpGet]
        public async Task<IActionResult> GetAllReservations()
        {
            var reservations = await reservationRepository.GetAllAsync(q =>
                q.Include(r => r.StudyRoom)
                 .ThenInclude(sr => sr.Library)
                 .Include(r => r.User));

            var reservationDtos = mapper.Map<List<ReservationReturnDto>>(reservations);

            return Ok(reservationDtos);
        }
    }
}
