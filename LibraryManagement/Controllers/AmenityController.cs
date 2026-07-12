using AutoMapper;
using LibraryManagement.Business.DTOs.AmenityDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class AmenityController(
        IRepository<Amenity> amenityRepository,
        IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var amenities = await amenityRepository.GetAllAsync();

            var result = mapper.Map<List<AmenityReturnDto>>(amenities);

            return Ok(result);
        }
    }
}