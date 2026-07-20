using AutoMapper;
using LibraryManagement.Business.DTOs.GalleryDTOs;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class GalleryController(
        IRepository<Gallery> galleryRepository,
        IMapper mapper,
        IFileService fileService
        ) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllGalleries()
        {
            var galleries = await galleryRepository.GetAllAsync();
            var dtoGalleries = mapper.Map<IEnumerable<GalleryReturnDto>>(galleries);
            return Ok(dtoGalleries);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetGalleryById(Guid id)
        {
            var gallery = await galleryRepository.GetByIdAsync(id);
            if (gallery == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<GalleryReturnDto>(gallery));
        }

        [Authorize(Roles ="ADMIN")]
        [HttpPost]
        public async Task<IActionResult> CreateGallery([FromForm] GalleryCreateDto gallery)
        {
            if (gallery == null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var newGallery = mapper.Map<Gallery>(gallery);

            if (gallery.Photo != null)
            {
                newGallery.Url = await fileService.SaveFileAsync(gallery.Photo, "galleries");
            }

            await galleryRepository.AddAsync(newGallery);
            await galleryRepository.SaveChangesAsync();
            var returnDto = mapper.Map<GalleryReturnDto>(newGallery);
            return CreatedAtAction(nameof(GetGalleryById), new { id = newGallery.Id }, returnDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGallery(Guid id)
        {
            var gallery = await galleryRepository.GetByIdAsync(id);

            if (gallery == null)
                return NotFound();

            fileService.DeleteFile(gallery.Url);

            galleryRepository.Delete(id);
            await galleryRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}
