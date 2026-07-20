using AutoMapper;
using LibraryManagement.Business.DTOs.AccountDTOs;
using LibraryManagement.Business.DTOs.AmenityDTOs;
using LibraryManagement.Business.DTOs.AnnouncementDTOs;
using LibraryManagement.Business.DTOs.AuthorDTOs;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.DTOs.BorrowingDTOs;
using LibraryManagement.Business.DTOs.CommentDTOs;
using LibraryManagement.Business.DTOs.GalleryDTOs;
using LibraryManagement.Business.DTOs.GenreDTOs;
using LibraryManagement.Business.DTOs.LanguageDTOs;
using LibraryManagement.Business.DTOs.LibrarianDTOs;
using LibraryManagement.Business.DTOs.LibraryDTOs;
using LibraryManagement.Business.DTOs.MemberDTOs;
using LibraryManagement.Business.DTOs.ReservationDTOs;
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
                .ForMember(dest => dest.GenreIds, o => o.MapFrom(s => s.Genres.Select(g => g.Id)))
                .ForMember(dest => dest.LanguageIds, o => o.MapFrom(s => s.BookLanguages.Select(x => x.LanguageId)))
                .ForMember(dest => dest.Genres, o => o.MapFrom(s => s.Genres.Select(g => g.Name)))
                .ForMember(dest => dest.AdditionalImages, opt => opt.MapFrom(src => src.AdditionalImages.Select(ai => ai.Url).ToList()))
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name))
                .ForMember(dest => dest.LibraryName, opt => opt.MapFrom(src => src.Library.Name))
                .ForMember(dest => dest.Languages, opt => opt.MapFrom(src => src.BookLanguages.Select(bl => bl.Language.Name).ToList()));
            CreateMap<BookCreateDto, Book>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.Library, opt => opt.Ignore())
                .ForMember(dest => dest.Genres, opt => opt.Ignore())
                .ForMember(dest => dest.AdditionalImages, opt => opt.Ignore())
                .ForMember(dest => dest.MainImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.BookLanguages, opt => opt.Ignore())
                .ForMember(dest => dest.Borrowings, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, opt => opt.Ignore())
                .ForMember(dest => dest.ShelfBooks, opt => opt.Ignore());
            CreateMap<BookUpdateDto, Book>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.Library, opt => opt.Ignore())
                .ForMember(dest => dest.Genres, opt => opt.Ignore())
                .ForMember(dest => dest.AdditionalImages, opt => opt.Ignore())
                .ForMember(dest => dest.Rating, opt => opt.Ignore())
                .ForMember(dest => dest.MainImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.BookLanguages, opt => opt.Ignore())
                .ForMember(dest => dest.Borrowings, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, opt => opt.Ignore())
                .ForMember(dest => dest.ShelfBooks, opt => opt.Ignore());
            CreateMap<BookFilterDto, Book>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Title, opt => opt.Ignore())
                .ForMember(dest => dest.Description, opt => opt.Ignore())
                .ForMember(dest => dest.PublishedDate, opt => opt.Ignore())
                .ForMember(dest => dest.MainImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.PageCount, opt => opt.Ignore())
                .ForMember(dest => dest.Rating, opt => opt.Ignore())
                .ForMember(dest => dest.IsNew, opt => opt.Ignore())
                .ForMember(dest => dest.InStock, opt => opt.Ignore())
                .ForMember(dest => dest.LibraryId, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.Library, opt => opt.Ignore())
                .ForMember(dest => dest.Genres, opt => opt.Ignore())
                .ForMember(dest => dest.AdditionalImages, opt => opt.Ignore())
                .ForMember(dest => dest.BookLanguages, opt => opt.Ignore())
                .ForMember(dest => dest.Borrowings, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, opt => opt.Ignore())
                .ForMember(dest => dest.ShelfBooks, opt => opt.Ignore());

            //Author mappings
            CreateMap<Author, AuthorReturnDto>();
            CreateMap<AuthorCreateDto, Author>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Books, opt => opt.Ignore());
            CreateMap<AuthorUpdateDto, Author>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Books, opt => opt.Ignore());

            //Library mappings
            CreateMap<Library, LibraryReturnDto>();
            CreateMap<LibraryCreateDto, Library>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Books, opt => opt.Ignore())
                .ForMember(dest => dest.Librarians, opt => opt.Ignore())
                .ForMember(dest => dest.StudyRooms, opt => opt.Ignore());
            CreateMap<LibraryUpdateDto, Library>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Books, opt => opt.Ignore())
                .ForMember(dest => dest.Librarians, opt => opt.Ignore())
                .ForMember(dest => dest.StudyRooms, opt => opt.Ignore());

            //Genre mappings
            CreateMap<Genre, GenreReturnDto>();

            CreateMap<GenreCreateDto, Genre>()
                .ForMember(x => x.Id, opt => opt.Ignore());

            CreateMap<GenreUpdateDto, Genre>()
                .ForMember(x => x.Id, opt => opt.Ignore());

            //Language mappings
            CreateMap<Language, LanguageReturnDto>();
            CreateMap<LanguageCreateDto, Language>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<LanguageUpdateDto, Language>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            //Librarian mappings
            CreateMap<LibrarianCreateDto, Librarian>()
                .ForMember(d => d.UserId, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.IsBlocked, o => o.Ignore())
                .ForMember(d => d.Library, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.SalaryStatus, o => o.Ignore());
            CreateMap<LibrarianUpdateDto, Librarian>()
                .ForMember(d => d.UserId, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Library, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.SalaryStatus, o => o.Ignore());
            CreateMap<Librarian, LibrarianReturnDto>()
                .ForMember(dest => dest.FullName,opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.LibraryName, opt => opt.MapFrom(src => src.Library.Name))
                .ForMember(dest => dest.HasPendingPayout, opt => opt.MapFrom(src => src.SalaryStatus == DataAccess.Enums.SalaryStatus.PendingApproval))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User.Id));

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
                .ForMember(d => d.RoomReservations, o => o.Ignore())
                .ForMember(d => d.Borrowings, o => o.Ignore())
                .ForMember(d => d.IsSubscribed, o => o.MapFrom(s => s.IsSubscriber))
                .ForMember(d => d.Payments, o => o.Ignore())
                .ForMember(d => d.Comments, o => o.Ignore())
                .ForMember(d => d.Shelves, o => o.Ignore())
                .ForMember(d => d.MemberConversations, o => o.Ignore())
                .ForMember(d => d.LibrarianConversations, o => o.Ignore())
                .ForMember(d => d.MessagesSent, o => o.Ignore());


            //StudyRoom mappings
            CreateMap<StudyRoomCreateDto, StudyRoom>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Library, o => o.Ignore())
                .ForMember(d => d.RoomReservations, o => o.Ignore())
                .ForMember(d => d.RoomAmenities, o => o.Ignore());

            CreateMap<StudyRoomUpdateDto, StudyRoom>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Library, o => o.Ignore())
                .ForMember(d => d.RoomReservations, o => o.Ignore())
                .ForMember(d => d.RoomAmenities, o => o.Ignore());

            CreateMap<StudyRoom, StudyRoomReturnDto>()
                .ForMember(d => d.LibraryName, o => o.MapFrom(s => s.Library.Name))
                .ForMember(d => d.LibraryId, o => o.MapFrom(s => s.Library.Id))
                .ForMember(d => d.Amenities, o => o.MapFrom(s => s.RoomAmenities.Select(x => x.Amenity.Name).ToList()))
                .ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.AmenityIds, o => o.MapFrom(s => s.RoomAmenities.Select(x => x.Amenity.Id).ToList()));

            //RoomAmenity mappings
            CreateMap<Amenity, AmenityReturnDto>();

            //Reservation mappings
            CreateMap<ReservationCreateDto, RoomReservation>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.StudyRoom, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.UserId, o => o.Ignore())
                .ForMember(d => d.EndTime, o => o.Ignore())
                .ForMember(d => d.ReservationDate, o => o.Ignore());

            CreateMap<RoomReservation, ReservationReturnDto>()
                .ForMember(d => d.RoomName, o => o.MapFrom(s => s.StudyRoom.Name))
                .ForMember(d => d.LibraryName, o => o.MapFrom(s => s.StudyRoom.Library.Name))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User.FullName))
                .ForMember(d => d.ReservationDate, o => o.MapFrom(s => s.ReservationDate))
                .ForMember(d => d.StartTime, o => o.MapFrom(s => s.StartTime))
                .ForMember(d => d.EndTime, o => o.MapFrom(s => s.EndTime));

            //Announcement mappings
            CreateMap<Announcement, AnnouncementReturnDto>()
                .ForMember(d => d.AnnounceDate, o => o.MapFrom(s => s.AnnounceDate))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
                .ForMember(d => d.Publisher, o => o.MapFrom(s => s.Publisher))
                .ForMember(d => d.Content, o => o.MapFrom(s => s.Content))
                .ForMember(d => d.IsImportant, o => o.MapFrom(s => s.IsImportant))
                .ForMember(d => d.Id, o => o.MapFrom(s => s.Id));

            CreateMap<AnnouncementCreateDto, Announcement>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.AnnounceDate, o => o.Ignore())
                .ForMember(d => d.Publisher, o => o.MapFrom(s => s.Publisher))
                .ForMember(d => d.Content, o => o.MapFrom(s => s.Content))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
                .ForMember(d => d.IsImportant, o => o.MapFrom(s => s.IsImportant));

            CreateMap<AnnouncementUpdateDto, Announcement>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Publisher, o => o.MapFrom(s => s.Publisher))
                .ForMember(d => d.Content, o => o.MapFrom(s => s.Content))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
                .ForMember(d => d.IsImportant, o => o.MapFrom(s => s.IsImportant))
                .ForMember(d => d.AnnounceDate, o => o.Ignore());

            //Gallery mappings
            CreateMap<Gallery, GalleryReturnDto>()
                .ForMember(d => d.Url, o => o.MapFrom(s => s.Url));

            CreateMap<GalleryCreateDto, Gallery>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Url, o => o.MapFrom(s => s.Photo.FileName));

            //Member mappings
            CreateMap<AppUser, MemberReturnDto>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.Email))
                .ForMember(d => d.IsSubscribed, o => o.MapFrom(s => s.IsSubscribed))
                .ForMember(d => d.Loan, o => o.MapFrom(s => s.Loan))
                .ForMember(d => d.Balance, o => o.MapFrom(s => s.Balance));


            //Borrowing mappings
            CreateMap<Borrowing, BorrowingReturnDto>()
                .ForMember(d => d.BookTitle, o => o.MapFrom(s => s.Book.Title))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User.FullName))
                .ForMember(d => d.BorrowedDate, o => o.MapFrom(s => s.BorrowedDate))
                .ForMember(d => d.DueDate, o => o.MapFrom(s => s.DueDate))
                .ForMember(d => d.ReturnedDate, o => o.MapFrom(s => s.ReturnedDate))
                .ForMember(d => d.BorrowStatus, o => o.MapFrom(s => s.CurrentStatus))
                .ForMember(d => d.Fine, o => o.MapFrom(s => s.Fine))
                .ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.LibraryName, o => o.MapFrom(s => s.Book.Library.Name));

            CreateMap<BorrowingUpdateDto, Borrowing>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Book, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.BorrowedDate, o => o.Ignore())
                .ForMember(d => d.DueDate, o => o.Ignore())
                .ForMember(d => d.ReturnedDate, o => o.Ignore())
                .ForMember(d => d.BookStatus, o => o.MapFrom(s => s.BookStatus))
                .ForMember(d => d.Fine, o => o.Ignore())
                .ForMember(d => d.BookId, o => o.Ignore())
                .ForMember(d => d.UserId, o => o.Ignore());

            //comment mappings
            CreateMap<Comment, CommentReturnDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.AppUser.FullName))
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Text))
                .ForMember(dest => dest.Rate, opt => opt.MapFrom(src => src.Rate));
        }
    }
}
