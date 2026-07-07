using AutoMapper;
using LibraryManagement.Business.DTOs.ReservationDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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
        public async Task<IActionResult> Reserve(ReservationCreateDto dto)
        {
            // Check room exists
            var room = await roomRepository.GetByIdAsync(dto.StudyRoomId);

            if (room is null)
                return NotFound("Study room not found.");

            // Check if the selected hour is already reserved
            bool isReserved = await reservationRepository.IsExistAsync(r =>
                r.StudyRoomId == dto.StudyRoomId &&
                r.ReservationDate == dto.ReservationDate &&
                r.StartTime == dto.StartTime &&
                r.Status != "Cancelled");

            if (isReserved)
                return BadRequest("This time slot is already reserved.");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId is null)
                return Unauthorized();

            var reservation = mapper.Map<RoomReservation>(dto);
            reservation.UserId = userId;

            await reservationRepository.AddAsync(reservation);
            await reservationRepository.SaveChangesAsync();

            return Ok("Reservation created successfully.");
        }
    }
}
