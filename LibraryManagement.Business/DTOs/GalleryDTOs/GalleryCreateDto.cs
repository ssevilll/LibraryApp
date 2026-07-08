using Microsoft.AspNetCore.Http;

namespace LibraryManagement.Business.DTOs.GalleryDTOs
{
    public class GalleryCreateDto
    {
        public IFormFile Photo { get; set; } = null!;
    }

    //todo: validator
}
