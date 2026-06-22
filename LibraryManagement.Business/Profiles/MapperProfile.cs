using AutoMapper;
using LibraryManagement.Business.DTOs.AuthorDTOs;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.DTOs.GenreDTOs;
using LibraryManagement.Business.DTOs.LanguageDTOs;
using LibraryManagement.Business.DTOs.LibrarianDTOs;
using LibraryManagement.Business.DTOs.LibraryDTOs;
using LibraryManagement.DataAccess.Models;

namespace LibraryManagement.Business.Profiles
{
    public class MapperProfile : Profile
    {
        public MapperProfile() 
        { 
            //Book mappings
            CreateMap<Book, BookReturnDto>();
            CreateMap<BookCreateDto, Book>();

            //Author mappings
            CreateMap<Author, AuthorReturnDto>();
            CreateMap<AuthorCreateDto, Author>();

            //Library mappings
            CreateMap<Library, LibraryReturnDto>();
            CreateMap<LibraryCreateDto, Library>();

            //Genre mappings
            CreateMap<Genre, GenreReturnDto>();
            CreateMap<GenreCreateDto, Genre>();

            //Language mappings
            CreateMap<Language, LanguageReturnDto>();
            CreateMap<LanguageCreateDto, Language>();

            //Librarian mappings
            CreateMap<Librarian, LibrarianReturnDto>();

        }
    }
}
