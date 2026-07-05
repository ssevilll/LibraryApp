using AutoMapper;
using LibraryManagement.Business.DTOs.AccountDTOs;
using LibraryManagement.Business.DTOs.AuthorDTOs;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.DTOs.GenreDTOs;
using LibraryManagement.Business.DTOs.LanguageDTOs;
using LibraryManagement.Business.DTOs.LibrarianDTOs;
using LibraryManagement.Business.DTOs.LibraryDTOs;
using LibraryManagement.Business.DTOs.StudyRoomDTOs;
using LibraryManagement.DataAccess.Models;

namespace LibraryManagement.Business.Profiles
{
    public class MapperProfile : Profile
    {
        public MapperProfile() 
        {
            //Book mappings
            CreateMap<Book, BookReturnDto>()
                .ForMember(dest => dest.AdditionalImages, opt => opt.MapFrom(src => src.AdditionalImages.Select(x => x.Url)))
                .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => src.Genres.Select(x => x.Name)))
                .ForMember(dest => dest.Languages, opt => opt.MapFrom(src => src.Languages.Select(x => x.Name)));
            CreateMap<BookCreateDto, Book>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.Library, opt => opt.Ignore())
                .ForMember(dest => dest.Genres, opt => opt.Ignore())
                .ForMember(dest => dest.AdditionalImages, opt => opt.Ignore())
                .ForMember(dest => dest.MainImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.Languages, opt => opt.Ignore());
            CreateMap<BookUpdateDto, Book>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.Library, opt => opt.Ignore())
                .ForMember(dest => dest.Genres, opt => opt.Ignore())
                .ForMember(dest => dest.AdditionalImages, opt => opt.Ignore())
                .ForMember(dest => dest.MainImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.Languages, opt => opt.Ignore());

            //Author mappings
            CreateMap<Author, AuthorReturnDto>();
            CreateMap<AuthorCreateDto, Author>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Books, opt => opt.Ignore());

            //Library mappings
            CreateMap<Library, LibraryReturnDto>()
                .ForMember(dest=>dest.StudyRooms, opt => opt.MapFrom(src => src.StudyRooms.Select(x => new StudyRoomReturnDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Capacity = x.Capacity,
                    IsAvailable = x.IsAvailable
                })));
            CreateMap<LibraryCreateDto, Library>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Books, opt => opt.Ignore())
                .ForMember(dest => dest.Librarians, opt => opt.Ignore())
                .ForMember(dest => dest.StudyRooms, opt => opt.Ignore());

            //Genre mappings
            CreateMap<Genre, GenreReturnDto>();
            CreateMap<GenreCreateDto, Genre>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());   

            //Language mappings
            CreateMap<Language, LanguageReturnDto>();
            CreateMap<LanguageCreateDto, Language>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            //Librarian mappings
            CreateMap<Librarian, LibrarianReturnDto>();

            //User mappings
            CreateMap<RegisterDto, AppUser>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.Email))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.Username))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.PasswordHash, o => o.Ignore())
                .ForMember(d => d.SecurityStamp, o => o.Ignore())
                .ForMember(d => d.ConcurrencyStamp, o => o.Ignore())
                .ForMember(d => d.NormalizedEmail, o => o.Ignore())
                .ForMember(d => d.NormalizedUserName, o => o.Ignore())
                .ForMember(d => d.EmailConfirmed, o => o.Ignore())
                .ForMember(d => d.PhoneNumber, o => o.Ignore())
                .ForMember(d => d.PhoneNumberConfirmed, o => o.Ignore())
                .ForMember(d => d.TwoFactorEnabled, o => o.Ignore())
                .ForMember(d => d.LockoutEnd, o => o.Ignore())
                .ForMember(d => d.LockoutEnabled, o => o.Ignore())
                .ForMember(d => d.AccessFailedCount, o => o.Ignore())
                .ForMember(d => d.Balance, o => o.Ignore())
                .ForMember(d => d.Loan, o => o.Ignore())
                .ForMember(d => d.IsSubscribed, o => o.Ignore())
                .ForMember(d => d.RefreshToken, o => o.Ignore())
                .ForMember(d => d.RefreshTokenExpiry, o => o.Ignore())
                .ForMember(d => d.RoomReservations, o => o.Ignore());
        }
    }
}
