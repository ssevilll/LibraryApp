using AutoMapper;
using LibraryManagement.Business.DTOs.MemberDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class MembersController(
        UserManager<AppUser> userManager,
        IRepository<AppUser> repository,
        IMapper mapper
        ) : BaseController
    {
        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> GetAllMembers()
        {
            var members = await userManager.GetUsersInRoleAsync("Member");
            var dto = mapper.Map<IEnumerable<MemberReturnDto>>(members);
            return Ok(dto);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetMemberById(Guid id)
        {
            var member = await repository.GetByIdAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<MemberReturnDto>(member));
        }
    }
}
