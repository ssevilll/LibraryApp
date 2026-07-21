using AutoMapper;
using LibraryManagement.API.Controllers;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using LibraryManagement.DataAccess.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Linq.Expressions;

namespace LibraryManagement.Tests.Controllers
{
    public class BooksControllerTests
    {
        private readonly Mock<IRepository<Book>> _bookRepository = new();
        private readonly Mock<IRepository<Genre>> _genreRepository = new();
        private readonly Mock<IRepository<Language>> _languageRepository = new();
        private readonly Mock<IRepository<AppUser>> _userRepository = new();
        private readonly Mock<IRepository<Comment>> _commentRepository = new();
        private readonly Mock<IRepository<Image>> _imageRepository = new();
        private readonly Mock<IRepository<Library>> _libraryRepository = new();
        private readonly Mock<IRepository<Author>> _authorRepository = new();

        private readonly Mock<IMapper> _mapper = new();
        private readonly Mock<IBorrowingService> _borrowingService = new();
        private readonly Mock<IFileService> _fileService = new();

        private BooksController CreateController()
        {
            return new BooksController(
                _bookRepository.Object,
                _genreRepository.Object,
                _languageRepository.Object,
                _userRepository.Object,
                _commentRepository.Object,
                _imageRepository.Object,
                _libraryRepository.Object,
                _authorRepository.Object,
                _mapper.Object,
                _borrowingService.Object,
                _fileService.Object
            );
        }

        [Fact]
        public async Task GetBookById_ShouldReturnNotFound_WhenBookDoesNotExist()
        {
            // Arrange
            var bookId = Guid.NewGuid();

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync((Book?)null);

            var controller = CreateController();

            // Act
            var result = await controller.GetBookById(bookId);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal(404, notFoundResult.StatusCode);
        }


        [Fact]
        public async Task GetBookById_ShouldReturnNotFound_WhenAuthorDoesNotExist()
        {
            // Arrange
            var bookId = Guid.NewGuid();

            var book = new Book
            {
                Id = bookId,
                Title = "Test Book",
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid()
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(book);

            _mapper
                .Setup(x => x.Map<BookReturnDto>(book))
                .Returns(new BookReturnDto
                {
                    Id = book.Id,
                    AuthorId = book.AuthorId,
                    LibraryId = book.LibraryId
                });

            _authorRepository
                .Setup(x => x.GetByIdAsync(book.AuthorId))
                .ReturnsAsync((Author?)null);

            var controller = CreateController();

            // Act
            var result = await controller.GetBookById(bookId);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal(404, notFoundResult.StatusCode);
        }


        [Fact]
        public async Task GetBookById_ShouldReturnNotFound_WhenLibraryDoesNotExist()
        {
            // Arrange
            var bookId = Guid.NewGuid();

            var authorId = Guid.NewGuid();
            var libraryId = Guid.NewGuid();

            var book = new Book
            {
                Id = bookId,
                Title = "Test Book",
                AuthorId = authorId,
                LibraryId = libraryId
            };

            var author = new Author
            {
                Id = authorId,
                Name = "Test Author"
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(book);

            _mapper
                .Setup(x => x.Map<BookReturnDto>(book))
                .Returns(new BookReturnDto
                {
                    Id = book.Id,
                    AuthorId = book.AuthorId,
                    LibraryId = book.LibraryId
                });

            _authorRepository
                .Setup(x => x.GetByIdAsync(authorId))
                .ReturnsAsync(author);

            _libraryRepository
                .Setup(x => x.GetByIdAsync(libraryId))
                .ReturnsAsync((Library?)null);

            var controller = CreateController();

            // Act
            var result = await controller.GetBookById(bookId);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal(404, notFoundResult.StatusCode);
        }



        [Fact]
        public async Task GetBookById_ShouldReturnOk_WhenBookExists()
        {
            // Arrange
            var bookId = Guid.NewGuid();
            var authorId = Guid.NewGuid();
            var libraryId = Guid.NewGuid();

            var book = new Book
            {
                Id = bookId,
                Title = "Harry Potter",
                AuthorId = authorId,
                LibraryId = libraryId
            };

            var author = new Author
            {
                Id = authorId,
                Name = "J.K. Rowling"
            };

            var library = new Library
            {
                Id = libraryId,
                Name = "Central Library"
            };

            var bookDto = new BookReturnDto
            {
                Id = bookId,
                Title = "Harry Potter"
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(book);

            _authorRepository
                .Setup(x => x.GetByIdAsync(authorId))
                .ReturnsAsync(author);

            _libraryRepository
                .Setup(x => x.GetByIdAsync(libraryId))
                .ReturnsAsync(library);

            _mapper
                .Setup(x => x.Map<BookReturnDto>(book))
                .Returns(bookDto);

            var controller = CreateController();

            // Act
            var result = await controller.GetBookById(bookId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            _mapper.Verify(
                x => x.Map<BookReturnDto>(book),
                Times.Once);
        }


        [Fact]
        public async Task CreateBook_ShouldReturnBadRequest_WhenBookIsNull()
        {
            // Arrange
            var controller = CreateController();

            // Act
            var result = await controller.CreateBook(null!);

            // Assert
            var badRequestResult =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(400, badRequestResult.StatusCode);

            _bookRepository.Verify(
                x => x.AddAsync(It.IsAny<Book>()),
                Times.Never);

            _fileService.Verify(
                x => x.SaveFileAsync(
                    It.IsAny<IFormFile>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateBook_ShouldIgnoreNonexistentGenres()
        {
            // Arrange
            var genreId = Guid.NewGuid();

            var dto = new BookCreateDto
            {
                Title = "Test Book",
                Description = "Description",
                PublishedDate = DateTime.UtcNow.AddYears(-1),
                PageCount = 100,
                Rating = 4,
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid(),
                GenreIds = new List<Guid>
        {
            genreId
        }
            };

            var book = new Book();

            _mapper
                .Setup(x => x.Map<Book>(dto))
                .Returns(book);

            _genreRepository
                .Setup(x => x.GetByIdAsync(genreId))
                .ReturnsAsync((Genre?)null);

            _mapper
                .Setup(x => x.Map<BookReturnDto>(book))
                .Returns(new BookReturnDto());

            var controller = CreateController();

            // Act
            await controller.CreateBook(dto);

            // Assert
            Assert.Empty(book.Genres);
        }

        [Fact]
        public async Task CreateBook_ShouldAddBookLanguages()
        {
            // Arrange
            var languageId1 = Guid.NewGuid();
            var languageId2 = Guid.NewGuid();

            var language1 = new Language
            {
                Id = languageId1,
                Name = "English"
            };

            var language2 = new Language
            {
                Id = languageId2,
                Name = "Russian"
            };

            var dto = new BookCreateDto
            {
                Title = "Multilingual Book",
                Description = "Description",
                PublishedDate = DateTime.UtcNow.AddYears(-1),
                PageCount = 250,
                Rating = 5,
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid(),
                LanguageIds = new List<Guid>
        {
            languageId1,
            languageId2
        }
            };

            var book = new Book();

            _mapper
                .Setup(x => x.Map<Book>(dto))
                .Returns(book);

            _languageRepository
                .Setup(x => x.GetByIdAsync(languageId1))
                .ReturnsAsync(language1);

            _languageRepository
                .Setup(x => x.GetByIdAsync(languageId2))
                .ReturnsAsync(language2);

            _mapper
                .Setup(x => x.Map<BookReturnDto>(book))
                .Returns(new BookReturnDto());

            var controller = CreateController();

            // Act
            await controller.CreateBook(dto);

            // Assert
            Assert.Equal(2, book.BookLanguages.Count);

            Assert.Contains(
                book.BookLanguages,
                x => x.LanguageId == languageId1 &&
                     x.Language == language1);

            Assert.Contains(
                book.BookLanguages,
                x => x.LanguageId == languageId2 &&
                     x.Language == language2);
        }

        [Fact]
        public async Task CreateBook_ShouldSaveMainImage_WhenMainImageIsProvided()
        {
            // Arrange
            var image = new Mock<IFormFile>();

            image
                .Setup(x => x.Length)
                .Returns(1000);

            var dto = new BookCreateDto
            {
                Title = "Book With Image",
                Description = "Description",
                PublishedDate = DateTime.UtcNow.AddYears(-1),
                PageCount = 100,
                Rating = 4,
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid(),
                MainImage = image.Object
            };

            var book = new Book();

            _mapper
                .Setup(x => x.Map<Book>(dto))
                .Returns(book);

            _fileService
                .Setup(x => x.SaveFileAsync(image.Object, "books"))
                .ReturnsAsync("uploads/books/main-image.jpg");

            _mapper
                .Setup(x => x.Map<BookReturnDto>(book))
                .Returns(new BookReturnDto());

            var controller = CreateController();

            // Act
            await controller.CreateBook(dto);

            // Assert
            Assert.Equal(
                "uploads/books/main-image.jpg",
                book.MainImageUrl);

            _fileService.Verify(
                x => x.SaveFileAsync(
                    image.Object,
                    "books"),
                Times.Once);
        }


        [Fact]
        public async Task CreateBook_ShouldSaveAdditionalImages()
        {
            // Arrange
            var image1 = new Mock<IFormFile>();
            var image2 = new Mock<IFormFile>();

            var dto = new BookCreateDto
            {
                Title = "Book With Additional Images",
                Description = "Description",
                PublishedDate = DateTime.UtcNow.AddYears(-1),
                PageCount = 100,
                Rating = 4,
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid(),
                AdditionalImages = new List<IFormFile>
        {
            image1.Object,
            image2.Object
        }
            };

            var book = new Book();

            _mapper
                .Setup(x => x.Map<Book>(dto))
                .Returns(book);

            _fileService
                .Setup(x => x.SaveFileAsync(image1.Object, "books"))
                .ReturnsAsync("uploads/books/image1.jpg");

            _fileService
                .Setup(x => x.SaveFileAsync(image2.Object, "books"))
                .ReturnsAsync("uploads/books/image2.jpg");

            _mapper
                .Setup(x => x.Map<BookReturnDto>(book))
                .Returns(new BookReturnDto());

            var controller = CreateController();

            // Act
            await controller.CreateBook(dto);

            // Assert
            Assert.Equal(2, book.AdditionalImages.Count);

            Assert.Contains(
                book.AdditionalImages,
                x => x.Url == "uploads/books/image1.jpg");

            Assert.Contains(
                book.AdditionalImages,
                x => x.Url == "uploads/books/image2.jpg");

            _fileService.Verify(
                x => x.SaveFileAsync(
                    It.IsAny<IFormFile>(),
                    "books"),
                Times.Exactly(2));
        }


        [Fact]
        public async Task CreateBook_ShouldIgnoreNonexistentLanguages()
        {
            // Arrange
            var languageId = Guid.NewGuid();

            var dto = new BookCreateDto
            {
                Title = "Test Book",
                Description = "Description",
                PublishedDate = DateTime.UtcNow.AddYears(-1),
                PageCount = 100,
                Rating = 4,
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid(),
                LanguageIds = new List<Guid>
        {
            languageId
        }
            };

            var book = new Book();

            _mapper
                .Setup(x => x.Map<Book>(dto))
                .Returns(book);

            _languageRepository
                .Setup(x => x.GetByIdAsync(languageId))
                .ReturnsAsync((Language?)null);

            _mapper
                .Setup(x => x.Map<BookReturnDto>(book))
                .Returns(new BookReturnDto());

            var controller = CreateController();

            // Act
            await controller.CreateBook(dto);

            // Assert
            Assert.Empty(book.BookLanguages);
        }


        [Fact]
        public async Task UpdateBook_ShouldReturnBadRequest_WhenDtoIsNull()
        {
            // Arrange
            var bookId = Guid.NewGuid();

            var controller = CreateController();

            // Act
            var result = await controller.UpdateBook(
                bookId,
                null!);

            // Assert
            var badRequest =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.NotNull(badRequest.Value);

            _bookRepository.Verify(
                x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()),
                Times.Never);
        }


        [Fact]
        public async Task UpdateBook_ShouldReturnBadRequest_WhenModelStateIsInvalid()
        {
            // Arrange
            var bookId = Guid.NewGuid();

            var dto = new BookUpdateDto
            {
                Title = "Updated Book",
                Description = "Updated description",
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid()
            };

            var controller = CreateController();

            controller.ModelState.AddModelError(
                "Title",
                "Title is required.");

            // Act
            var result = await controller.UpdateBook(
                bookId,
                dto);

            // Assert
            var badRequest =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.NotNull(badRequest.Value);

            _bookRepository.Verify(
                x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()),
                Times.Never);
        }


        [Fact]
        public async Task UpdateBook_ShouldReturnNotFound_WhenBookDoesNotExist()
        {
            // Arrange
            var bookId = Guid.NewGuid();

            var dto = new BookUpdateDto
            {
                Title = "Updated Book",
                Description = "Updated description",
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid(),
                GenreIds = new List<Guid>(),
                LanguageIds = new List<Guid>()
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync((Book?)null);

            var controller = CreateController();

            // Act
            var result = await controller.UpdateBook(
                bookId,
                dto);

            // Assert
            var notFound =
                Assert.IsType<NotFoundObjectResult>(result);

            Assert.NotNull(notFound.Value);

            _bookRepository.Verify(
                x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()),
                Times.Once);
        }


        [Fact]
        public async Task UpdateBook_ShouldReturnConflict_WhenDuplicateBookExists()
        {
            // Arrange
            var bookId = Guid.NewGuid();
            var authorId = Guid.NewGuid();

            var existingBook = new Book
            {
                Id = bookId,
                Title = "Old Title",
                AuthorId = authorId,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>()
            };

            var dto = new BookUpdateDto
            {
                Title = "The Same Book",
                Description = "Updated description",
                AuthorId = authorId,
                LibraryId = Guid.NewGuid(),
                GenreIds = new List<Guid>(),
                LanguageIds = new List<Guid>()
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(existingBook);

            _bookRepository
                .Setup(x => x.IsExistAsync(
                    It.IsAny<Expression<Func<Book, bool>>>()))
                .ReturnsAsync(true);

            var controller = CreateController();

            // Act
            var result = await controller.UpdateBook(
                bookId,
                dto);

            // Assert
            var conflict =
                Assert.IsType<ConflictObjectResult>(result);

            Assert.NotNull(conflict.Value);

            _bookRepository.Verify(
                x => x.IsExistAsync(
                    It.IsAny<Expression<Func<Book, bool>>>()),
                Times.Once);

            _mapper.Verify(
                x => x.Map(
                    It.IsAny<BookUpdateDto>(),
                    It.IsAny<Book>()),
                Times.Never);

            _bookRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }


        [Fact]
        public async Task UpdateBook_ShouldDeleteOldImageAndSaveNewImage_WhenNewMainImageProvided()
        {
            // Arrange
            var bookId = Guid.NewGuid();
            var authorId = Guid.NewGuid();
            var libraryId = Guid.NewGuid();

            var existingBook = new Book
            {
                Id = bookId,
                Title = "Old Title",
                MainImageUrl = "uploads/books/old-image.jpg",
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>()
            };

            var dto = new BookUpdateDto
            {
                Title = "Updated Title",
                Description = "Updated Description",
                PublishedDate = DateTime.UtcNow.AddYears(-1),
                PageCount = 300,
                IsNew = false,
                InStock = true,
                AuthorId = authorId,
                LibraryId = libraryId,
                GenreIds = new List<Guid>(),
                LanguageIds = new List<Guid>(),
                MainImage = new Mock<IFormFile>().Object
            };

            var newImagePath = "uploads/books/new-image.jpg";

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(existingBook);

            _bookRepository
                .Setup(x => x.IsExistAsync(It.IsAny<Expression<Func<Book, bool>>>()))
                .ReturnsAsync(false);

            _fileService
                .Setup(x => x.SaveFileAsync(dto.MainImage, "books"))
                .ReturnsAsync(newImagePath);

            _mapper
                .Setup(x => x.Map(dto, existingBook));

            _mapper
                .Setup(x => x.Map<BookReturnDto>(It.IsAny<Book>()))
                .Returns(new BookReturnDto
                {
                    Id = bookId,
                    Title = "Updated Title"
                });

            var controller = CreateController();

            // Act
            var result = await controller.UpdateBook(bookId, dto);

            // Assert
            _fileService.Verify(
                x => x.DeleteFile("uploads/books/old-image.jpg"),
                Times.Once);

            _fileService.Verify(
                x => x.SaveFileAsync(dto.MainImage, "books"),
                Times.Once);

            Assert.IsType<OkObjectResult>(result);
        }


        [Fact]
        public async Task UpdateBook_ShouldNotChangeImage_WhenNoNewMainImageProvided()
        {
            // Arrange
            var bookId = Guid.NewGuid();

            var existingBook = new Book
            {
                Id = bookId,
                Title = "Old Title",
                MainImageUrl = "uploads/books/old-image.jpg",
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>()
            };

            var dto = new BookUpdateDto
            {
                Title = "Updated Title",
                Description = "Updated Description",
                PublishedDate = DateTime.UtcNow.AddYears(-1),
                PageCount = 300,
                IsNew = false,
                InStock = true,
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid(),
                GenreIds = new List<Guid>(),
                LanguageIds = new List<Guid>(),
                MainImage = null
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(existingBook);

            _bookRepository
                .Setup(x => x.IsExistAsync(It.IsAny<Expression<Func<Book, bool>>>()))
                .ReturnsAsync(false);

            _mapper
                .Setup(x => x.Map(dto, existingBook));

            _mapper
                .Setup(x => x.Map<BookReturnDto>(It.IsAny<Book>()))
                .Returns(new BookReturnDto
                {
                    Id = bookId,
                    Title = "Updated Title"
                });

            var controller = CreateController();

            // Act
            var result = await controller.UpdateBook(bookId, dto);

            // Assert
            _fileService.Verify(
                x => x.DeleteFile(It.IsAny<string>()),
                Times.Never);

            _fileService.Verify(
                x => x.SaveFileAsync(
                    It.IsAny<IFormFile>(),
                    It.IsAny<string>()),
                Times.Never);

            Assert.IsType<OkObjectResult>(result);
        }


        [Fact]
        public async Task UpdateBook_ShouldUpdateGenres()
        {
            // Arrange
            var bookId = Guid.NewGuid();
            var genreId = Guid.NewGuid();

            var genre = new Genre
            {
                Id = genreId,
                Name = "Fantasy"
            };

            var existingBook = new Book
            {
                Id = bookId,
                Genres = new List<Genre>
        {
            new Genre
            {
                Id = Guid.NewGuid(),
                Name = "Old Genre"
            }
        },
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>()
            };

            var dto = new BookUpdateDto
            {
                Title = "Updated Book",
                Description = "Description",
                PublishedDate = DateTime.UtcNow.AddYears(-1),
                PageCount = 200,
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid(),
                GenreIds = new List<Guid> { genreId },
                LanguageIds = new List<Guid>()
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(existingBook);

            _bookRepository
                .Setup(x => x.IsExistAsync(It.IsAny<Expression<Func<Book, bool>>>()))
                .ReturnsAsync(false);

            _genreRepository
                .Setup(x => x.GetByIdAsync(genreId))
                .ReturnsAsync(genre);

            _mapper
                .Setup(x => x.Map(dto, existingBook));

            _mapper
                .Setup(x => x.Map<BookReturnDto>(It.IsAny<Book>()))
                .Returns(new BookReturnDto());

            var controller = CreateController();

            // Act
            await controller.UpdateBook(bookId, dto);

            // Assert
            Assert.Single(existingBook.Genres);
            Assert.Equal(genreId, existingBook.Genres[0].Id);

            _genreRepository.Verify(
                x => x.GetByIdAsync(genreId),
                Times.Once);
        }


        [Fact]
        public async Task UpdateBook_ShouldUpdateLanguages()
        {
            // Arrange
            var bookId = Guid.NewGuid();
            var languageId = Guid.NewGuid();

            var existingBook = new Book
            {
                Id = bookId,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>
        {
            new BookLanguage
            {
                LanguageId = Guid.NewGuid()
            }
        },
                AdditionalImages = new List<Image>()
            };

            var dto = new BookUpdateDto
            {
                Title = "Updated Book",
                Description = "Description",
                PublishedDate = DateTime.UtcNow.AddYears(-1),
                PageCount = 200,
                AuthorId = Guid.NewGuid(),
                LibraryId = Guid.NewGuid(),
                GenreIds = new List<Guid>(),
                LanguageIds = new List<Guid> { languageId }
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(existingBook);

            _bookRepository
                .Setup(x => x.IsExistAsync(It.IsAny<Expression<Func<Book, bool>>>()))
                .ReturnsAsync(false);

            _mapper
                .Setup(x => x.Map(dto, existingBook));

            _mapper
                .Setup(x => x.Map<BookReturnDto>(It.IsAny<Book>()))
                .Returns(new BookReturnDto());

            var controller = CreateController();

            // Act
            await controller.UpdateBook(bookId, dto);

            // Assert
            Assert.Single(existingBook.BookLanguages);
            Assert.Equal(languageId, existingBook.BookLanguages[0].LanguageId);
        }


        [Fact]
        public async Task DeleteBook_ShouldDeleteBookAndAllImages_WhenBookExists()
        {
            // Arrange
            var bookId = Guid.NewGuid();

            var book = new Book
            {
                Id = bookId,
                MainImageUrl = "uploads/books/main.jpg",
                AdditionalImages = new List<Image>
        {
            new Image
            {
                Url = "uploads/books/image1.jpg"
            },
            new Image
            {
                Url = "uploads/books/image2.jpg"
            }
        }
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(book);

            var controller = CreateController();

            // Act
            var result = await controller.DeleteBook(bookId);

            // Assert
            Assert.IsType<OkObjectResult>(result);

            _fileService.Verify(
                x => x.DeleteFile("uploads/books/main.jpg"),
                Times.Once);

            _fileService.Verify(
                x => x.DeleteFile("uploads/books/image1.jpg"),
                Times.Once);

            _fileService.Verify(
                x => x.DeleteFile("uploads/books/image2.jpg"),
                Times.Once);

            _bookRepository.Verify(
                x => x.Delete(bookId),
                Times.Once);

            _bookRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }


        [Fact]
        public async Task DeleteBook_ShouldDeleteBookWithoutDeletingFiles_WhenBookHasNoImages()
        {
            // Arrange
            var bookId = Guid.NewGuid();

            var book = new Book
            {
                Id = bookId,
                MainImageUrl = null!,
                AdditionalImages = new List<Image>()
            };

            _bookRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<Book, bool>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(book);

            var controller = CreateController();

            // Act
            var result = await controller.DeleteBook(bookId);

            // Assert
            Assert.IsType<OkObjectResult>(result);

            _fileService.Verify(
                x => x.DeleteFile(It.IsAny<string>()),
                Times.Never);

            _bookRepository.Verify(
                x => x.Delete(bookId),
                Times.Once);

            _bookRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }



        [Fact]
        public async Task Filter_ShouldReturnOk_WhenBooksMatch()
        {
            // Arrange
            var books = new List<Book>
    {
        new Book
        {
            Id = Guid.NewGuid(),
            Title = "Harry Potter",
            Author = new Author
            {
                Name = "J.K. Rowling"
            },
            Genres = new List<Genre>(),
            BookLanguages = new List<BookLanguage>(),
            AdditionalImages = new List<Image>(),
            Borrowings = new List<Borrowing>()
        },
        new Book
        {
            Id = Guid.NewGuid(),
            Title = "The Hobbit",
            Author = new Author
            {
                Name = "J.R.R. Tolkien"
            },
            Genres = new List<Genre>(),
            BookLanguages = new List<BookLanguage>(),
            AdditionalImages = new List<Image>(),
            Borrowings = new List<Borrowing>()
        }
    };

            var filter = new BookFilterDto();

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns(new List<BookReturnDto>
                {
            new BookReturnDto(),
            new BookReturnDto()
                });

            var controller = CreateController();

            // Act
            var result = await controller.Filter(filter);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }


        [Fact]
        public async Task Filter_ShouldReturnNotFound_WhenNoBooksMatch()
        {
            // Arrange
            var filter = new BookFilterDto
            {
                Search = "NonExistingBook"
            };

            var books = new List<Book>
    {
        new Book
        {
            Id = Guid.NewGuid(),
            Title = "Harry Potter",
            Author = new Author
            {
                Name = "J.K. Rowling"
            },
            Genres = new List<Genre>(),
            BookLanguages = new List<BookLanguage>(),
            AdditionalImages = new List<Image>(),
            Borrowings = new List<Borrowing>()
        }
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns(new List<BookReturnDto>());

            var controller = CreateController();

            // Act
            var result = await controller.Filter(filter);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }


        [Fact]
        public async Task Filter_ShouldReturnMatchingBook_WhenSearchMatchesAuthor()
        {
            // Arrange
            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Hobbit",
                Author = new Author
                {
                    Name = "J.R.R. Tolkien"
                },
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                Search = "Tolkien"
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }


        [Fact]
        public async Task Filter_ShouldReturnOnlyBooksBySelectedAuthor()
        {
            // Arrange
            var selectedAuthorId = Guid.NewGuid();
            var anotherAuthorId = Guid.NewGuid();

            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Hobbit",
                AuthorId = selectedAuthorId,
                Author = new Author
                {
                    Id = selectedAuthorId,
                    Name = "J.R.R. Tolkien"
                },
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Harry Potter",
                AuthorId = anotherAuthorId,
                Author = new Author
                {
                    Id = anotherAuthorId,
                    Name = "J.K. Rowling"
                },
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                AuthorId = selectedAuthorId
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var response = Assert.IsType<ResponseModel<IEnumerable<BookReturnDto>>>(
                okResult.Value);

            Assert.Single(response.Data);
            Assert.Equal("The Hobbit", response.Data.First().Title);
        }


        [Fact]
        public async Task Filter_ShouldReturnBooksContainingSelectedGenre()
        {
            // Arrange
            var selectedGenreId = Guid.NewGuid();
            var anotherGenreId = Guid.NewGuid();

            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Hobbit",
                Genres = new List<Genre>
        {
            new Genre
            {
                Id = selectedGenreId,
                Name = "Fantasy"
            }
        },
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "The Notebook",
                Genres = new List<Genre>
        {
            new Genre
            {
                Id = anotherGenreId,
                Name = "Romance"
            }
        },
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                GenreIds = new List<Guid>
        {
            selectedGenreId
        }
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);
        }


        [Fact]
        public async Task Filter_ShouldReturnBooksWithSelectedLanguage()
        {
            // Arrange
            var selectedLanguageId = Guid.NewGuid();
            var anotherLanguageId = Guid.NewGuid();

            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "English Book",
                BookLanguages = new List<BookLanguage>
        {
            new BookLanguage
            {
                LanguageId = selectedLanguageId
            }
        },
                Genres = new List<Genre>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "French Book",
                BookLanguages = new List<BookLanguage>
        {
            new BookLanguage
            {
                LanguageId = anotherLanguageId
            }
        },
                Genres = new List<Genre>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                LanguageId = selectedLanguageId
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);
        }


        [Fact]
        public async Task Filter_ShouldReturnBooksWithAtLeastMinimumPageCount()
        {
            // Arrange
            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Long Book",
                PageCount = 500,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Short Book",
                PageCount = 100,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                MinPages = 300
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);
        }


        [Fact]
        public async Task Filter_ShouldReturnBooksWithAtMostMaximumPageCount()
        {
            // Arrange
            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Short Book",
                PageCount = 100,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Long Book",
                PageCount = 500,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                MaxPages = 300
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);
        }


        [Fact]
        public async Task Filter_ShouldReturnBooksFromSpecifiedYear()
        {
            // Arrange
            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "New Book",
                PublishedDate = new DateTime(2022, 1, 1),
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Old Book",
                PublishedDate = new DateTime(2018, 1, 1),
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                FromYear = 2020
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);

            _mapper.Verify(
                x => x.Map<IEnumerable<BookReturnDto>>(
                    It.Is<IEnumerable<Book>>(input =>
                        input.Count() == 1 &&
                        input.First().Id == matchingBook.Id)),
                Times.Once);
        }


        [Fact]
        public async Task Filter_ShouldReturnBooksUpToSpecifiedYear()
        {
            // Arrange
            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Old Book",
                PublishedDate = new DateTime(2018, 1, 1),
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "New Book",
                PublishedDate = new DateTime(2022, 1, 1),
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                ToYear = 2020
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);

            _mapper.Verify(
                x => x.Map<IEnumerable<BookReturnDto>>(
                    It.Is<IEnumerable<Book>>(input =>
                        input.Count() == 1 &&
                        input.First().Id == matchingBook.Id)),
                Times.Once);
        }


        [Fact]
        public async Task Filter_ShouldReturnOnlyBooksThatAreInStock_WhenAvailableNowIsTrue()
        {
            // Arrange
            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Available Book",
                InStock = true,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Borrowed Book",
                InStock = false,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                AvailableNow = true
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);

            _mapper.Verify(
                x => x.Map<IEnumerable<BookReturnDto>>(
                    It.Is<IEnumerable<Book>>(input =>
                        input.Count() == 1 &&
                        input.First().Id == matchingBook.Id)),
                Times.Once);
        }


        [Fact]
        public async Task Filter_ShouldReturnBooksWithMinimumRating()
        {
            // Arrange
            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Highly Rated Book",
                Rating = 4.8m,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Low Rated Book",
                Rating = 3.5m,
                Genres = new List<Genre>(),
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                MinRating = 4.5
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);

            _mapper.Verify(
                x => x.Map<IEnumerable<BookReturnDto>>(
                    It.Is<IEnumerable<Book>>(input =>
                        input.Count() == 1 &&
                        input.First().Id == matchingBook.Id)),
                Times.Once);
        }


        [Fact]
        public async Task Filter_ShouldReturnBooksWithMatchingGenreNames()
        {
            // Arrange
            var matchingGenre = new Genre
            {
                Id = Guid.NewGuid(),
                Name = "Fantasy"
            };

            var nonMatchingGenre = new Genre
            {
                Id = Guid.NewGuid(),
                Name = "Mystery"
            };

            var matchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Fantasy Book",
                Genres = new List<Genre>
        {
            matchingGenre
        },
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var nonMatchingBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Mystery Book",
                Genres = new List<Genre>
        {
            nonMatchingGenre
        },
                BookLanguages = new List<BookLanguage>(),
                AdditionalImages = new List<Image>(),
                Borrowings = new List<Borrowing>()
            };

            var books = new List<Book>
    {
        matchingBook,
        nonMatchingBook
    };

            _bookRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(books);

            _mapper
                .Setup(x => x.Map<IEnumerable<BookReturnDto>>(
                    It.IsAny<IEnumerable<Book>>()))
                .Returns((IEnumerable<Book> input) =>
                    input.Select(x => new BookReturnDto
                    {
                        Id = x.Id,
                        Title = x.Title
                    }));

            var controller = CreateController();

            var filter = new BookFilterDto
            {
                GenreNames = new List<string>
        {
            "Fantasy"
        }
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);

            _mapper.Verify(
                x => x.Map<IEnumerable<BookReturnDto>>(
                    It.Is<IEnumerable<Book>>(input =>
                        input.Count() == 1 &&
                        input.First().Id == matchingBook.Id)),
                Times.Once);
        }




    }
}