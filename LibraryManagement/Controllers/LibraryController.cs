using AutoMapper;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.DTOs.BorrowingDTOs;
using LibraryManagement.Business.DTOs.LibrarianDTOs;
using LibraryManagement.Business.DTOs.LibraryDTOs;
using LibraryManagement.Business.DTOs.ReservationDTOs;
using LibraryManagement.Business.DTOs.StudyRoomDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    public class LibraryController(IRepository<Library> repository,
        IRepository<Book> bookRepository,
        IRepository<Librarian> librarianRepository,
        IRepository<Author> authorRepository,
        IRepository<Library> libraryRepository,
        IRepository<Borrowing> borrowingRepository,
        IRepository<RoomReservation> reservationRepository,
        UserManager<AppUser> userManager,
        IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllLibraries()
        {
            var libraries = await repository.GetAllAsync(
                q => q
                    .Include(l => l.Books)
                        .ThenInclude(b => b.Genres)
                    .Include(l => l.Books)
                        .ThenInclude(b => b.AdditionalImages)
                        .Include(l => l.Books)
                        .ThenInclude(b => b.BookLanguages)
                        .ThenInclude(bl => bl.Language)
                    .Include(l => l.Librarians)
                        .ThenInclude(lb => lb.User)
                    .Include(l => l.StudyRooms)
                        .ThenInclude(sr => sr.RoomAmenities)
                        .ThenInclude(ra => ra.Amenity));

            var libraryReturn = mapper.Map<List<LibraryReturnDto>>(libraries);

            return Ok(libraryReturn);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLibraryById(Guid id)
        {
            var library = await repository.GetAllAsync(
                q => q
                    .Include(l => l.Books)
                        .ThenInclude(b => b.Genres)
                    .Include(l => l.Books)
                        .ThenInclude(b => b.AdditionalImages)
                    .Include(l => l.Books)
                        .ThenInclude(b => b.BookLanguages)
                        .ThenInclude(bl => bl.Language)
                    .Include(l => l.Librarians)
                        .ThenInclude(lb => lb.User)
                    .Include(l => l.StudyRooms)
                        .ThenInclude(sr => sr.RoomAmenities)
                        .ThenInclude(ra => ra.Amenity));

            if (library == null)
                return NotFound();

            var libraryReturn = mapper.Map<LibraryReturnDto>(library);

            return Ok(libraryReturn);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> CreateLibrary(LibraryCreateDto library)
        {
            if (library == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (await repository.IsExistAsync(l => l.Name == library.Name))
            {
                return Conflict($"Library with name '{library.Name}' already exists.");
            }
            var libraryEntity = mapper.Map<Library>(library);
            await repository.AddAsync(libraryEntity);
            await repository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLibraryById), new { id = libraryEntity.Id }, library);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLibrary(Guid id, LibraryUpdateDto library)
        {
            if (library == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingLibrary = await repository.GetByIdAsync(id);
            if (existingLibrary == null)
            {
                return NotFound();
            }
            mapper.Map(library, existingLibrary);
            repository.Update(existingLibrary);
            await repository.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLibraryAsync(Guid id)
        {
            if (!await repository.IsExistAsync(l => l.Id == id))
            {
                return NotFound();
            }
            repository.Delete(id);
            await repository.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("books")]
        public async Task<IActionResult> GetBooksByLibraryId()
        {

            var user = await userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized(
                    ResponseModelHelper.CreateBadRequestResponse<object>(
                        "Unauthorized."));
            }

            var librarian = await librarianRepository.GetByFilterAsync(
                l => l.UserId == user.Id);

            if (librarian == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<object>(
                        "Librarian profile not found."));
            }

            var id = librarian.LibraryId;

            var books = await bookRepository.GetAllAsync(
                q => q
                    .Where(b => b.LibraryId == id)
                    .Include(b => b.Genres)
                    .Include(b => b.AdditionalImages)
                    .Include(b => b.Library)
                    .Include(b => b.Author)
                    .Include(b => b.BookLanguages)
                    .ThenInclude(bl => bl.Language));

            var result = mapper.Map<List<BookReturnDto>>(books);

            foreach (var book in result)
            {
                var author = await authorRepository.GetByIdAsync(book.AuthorId);
                var library = await libraryRepository.GetByIdAsync(book.LibraryId);
                book.AuthorName = author?.Name;
                book.LibraryName = library?.Name;
            }

            return Ok(result);
        }

        [HttpGet("rooms")]
        public async Task<IActionResult> GetStudyRoomsByLibraryId()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(
                    ResponseModelHelper.CreateBadRequestResponse<object>(
                        "Unauthorized."));
            }
            var librarian = await librarianRepository.GetByFilterAsync(
                l => l.UserId == user.Id);
            if (librarian == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<object>(
                        "Librarian profile not found."));
            }
            var id = librarian.LibraryId;
            var library = await repository.GetByFilterAsync(
                l => l.Id == id,
                q => q.Include(l => l.StudyRooms)
                      .ThenInclude(sr => sr.RoomAmenities)
                      .ThenInclude(ra => ra.Amenity));
            if (library == null)
            {
                return NotFound();
            }
            var studyRoomReturnDtos = mapper.Map<List<StudyRoomReturnDto>>(library.StudyRooms);
            return Ok(studyRoomReturnDtos);
        }

        [HttpGet("borrowings")]
        public async Task<IActionResult> GetBorrowingsByLibrary()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized(
                    ResponseModelHelper.CreateBadRequestResponse<object>(
                        "Unauthorized."));
            }

            var librarian = await librarianRepository.GetByFilterAsync(
                l => l.UserId == user.Id);

            if (librarian == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<object>(
                        "Librarian profile not found."));
            }

            var borrowings = await borrowingRepository.GetAllAsync(
                q => q
                    .Where(b => b.Book.LibraryId == librarian.LibraryId)
                    .Include(b => b.Book)
                    .Include(b => b.User));

            var result = mapper.Map<List<BorrowingReturnDto>>(borrowings);

            return Ok(result);
        }


        [HttpGet("reservations")]
        public async Task<IActionResult> GetReservationsByLibrary()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(
                    ResponseModelHelper.CreateBadRequestResponse<object>(
                        "Unauthorized."));
            }
            var librarian = await librarianRepository.GetByFilterAsync(
                l => l.UserId == user.Id);
            if (librarian == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<object>(
                        "Librarian profile not found."));
            }
            var reservations = await reservationRepository.GetAllAsync(
                q => q
                    .Where(r => r.StudyRoom.LibraryId == librarian.LibraryId)
                    .Include(r => r.StudyRoom)
                        .ThenInclude(sr => sr.Library)
                    .Include(r => r.User));
            var result = mapper.Map<List<ReservationReturnDto>>(reservations);
            return Ok(result);
        }


        [HttpGet("{id}/librarians")]
        public async Task<IActionResult> GetLibrariansByLibraryId(Guid id)
        {
            var librarians = await librarianRepository.GetAllAsync(
                q => q
                    .Where(l => l.LibraryId == id)
                    .Include(l => l.User)
            );
            var librarianReturn = mapper.Map<List<LibrarianReturnDto>>(librarians);
            foreach (var librarian in librarianReturn)
            {
                var library = await repository.GetByIdAsync(librarian.LibraryId);
                if (library == null)
                    {
                    return NotFound();
                    }
                librarian.LibraryName = library.Name;
            }
            return Ok(librarianReturn);
        }

        //get study rooms by library id
        [HttpGet("{id}/studyrooms")]
        public async Task<IActionResult> GetStudyRoomsByLibraryId(Guid id)
        {
            var library = await repository.GetByFilterAsync(
                l => l.Id == id,
                q => q.Include(l => l.StudyRooms)
                      .ThenInclude(sr => sr.RoomAmenities)
                      .ThenInclude(ra => ra.Amenity));
            if (library == null)
            {
                return NotFound();
            }
            var studyRoomReturnDtos = mapper.Map<List<StudyRoomReturnDto>>(library.StudyRooms);
            return Ok(studyRoomReturnDtos);
        }
    }
}
