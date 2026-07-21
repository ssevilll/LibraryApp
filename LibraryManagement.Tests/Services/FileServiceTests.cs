using LibraryManagement.Business.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Moq;

namespace LibraryManagement.Tests.Services;

public class FileServiceTests : IDisposable
{
    private readonly string _testRootPath;

    private readonly Mock<IWebHostEnvironment> _environmentMock;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;

    private readonly FileService _fileService;

    public FileServiceTests()
    {
        _testRootPath = Path.Combine(
            Path.GetTempPath(),
            "LibraryManagementTests",
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(_testRootPath);

        _environmentMock = new Mock<IWebHostEnvironment>();

        _environmentMock
            .Setup(x => x.WebRootPath)
            .Returns(_testRootPath);

        _environmentMock
            .Setup(x => x.ContentRootPath)
            .Returns(_testRootPath);

        _httpContextAccessorMock =
            new Mock<IHttpContextAccessor>();

        _fileService = new FileService(
            _environmentMock.Object,
            _httpContextAccessorMock.Object);
    }

    [Fact]
    public async Task SaveFileAsync_ShouldSaveFileAndReturnCorrectUrl()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();

        var fileName = "book-cover.jpg";

        var fileContent = "test file content";

        var fileBytes =
            System.Text.Encoding.UTF8.GetBytes(fileContent);

        await using var inputStream =
            new MemoryStream(fileBytes);

        fileMock
            .Setup(x => x.FileName)
            .Returns(fileName);

        fileMock
            .Setup(x => x.CopyToAsync(
                It.IsAny<Stream>(),
                It.IsAny<CancellationToken>()))
            .Returns<Stream, CancellationToken>(
                async (stream, cancellationToken) =>
                {
                    await inputStream.CopyToAsync(
                        stream,
                        cancellationToken);
                });

        // Act
        var result = await _fileService.SaveFileAsync(
            fileMock.Object,
            "books");

        // Assert
        Assert.StartsWith(
            "uploads/books/",
            result);

        Assert.EndsWith(
            ".jpg",
            result);

        var relativePath = result
            .Replace(
                "/",
                Path.DirectorySeparatorChar.ToString());

        var fullPath = Path.Combine(
            _testRootPath,
            relativePath);

        Assert.True(File.Exists(fullPath));

        var savedContent =
            await File.ReadAllTextAsync(fullPath);

        Assert.Equal(
            fileContent,
            savedContent);
    }

    [Fact]
    public async Task SaveFileAsync_ShouldCreateFolder_WhenFolderDoesNotExist()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();

        var fileBytes =
            System.Text.Encoding.UTF8.GetBytes("test");

        await using var inputStream =
            new MemoryStream(fileBytes);

        fileMock
            .Setup(x => x.FileName)
            .Returns("test.png");

        fileMock
            .Setup(x => x.CopyToAsync(
                It.IsAny<Stream>(),
                It.IsAny<CancellationToken>()))
            .Returns<Stream, CancellationToken>(
                async (stream, cancellationToken) =>
                {
                    await inputStream.CopyToAsync(
                        stream,
                        cancellationToken);
                });

        var folder = "new-folder";

        // Act
        await _fileService.SaveFileAsync(
            fileMock.Object,
            folder);

        // Assert
        var expectedFolder = Path.Combine(
            _testRootPath,
            "uploads",
            folder);

        Assert.True(
            Directory.Exists(expectedFolder));
    }

    [Fact]
    public async Task SaveFileAsync_ShouldGenerateUniqueFileNames()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();

        fileMock
            .Setup(x => x.FileName)
            .Returns("image.jpg");

        fileMock
            .Setup(x => x.CopyToAsync(
                It.IsAny<Stream>(),
                It.IsAny<CancellationToken>()))
            .Returns<Stream, CancellationToken>(
                async (stream, cancellationToken) =>
                {
                    await stream.WriteAsync(
                        new byte[] { 1, 2, 3 },
                        cancellationToken);
                });

        // Act
        var firstResult =
            await _fileService.SaveFileAsync(
                fileMock.Object,
                "books");

        var secondResult =
            await _fileService.SaveFileAsync(
                fileMock.Object,
                "books");

        // Assert
        Assert.NotEqual(
            firstResult,
            secondResult);
    }

    [Fact]
    public void DeleteFile_ShouldDeleteExistingFile()
    {
        // Arrange
        var folder = Path.Combine(
            _testRootPath,
            "uploads",
            "books");

        Directory.CreateDirectory(folder);

        var fileName = "book.jpg";

        var filePath = Path.Combine(
            folder,
            fileName);

        File.WriteAllText(
            filePath,
            "test");

        var fileUrl =
            "uploads/books/book.jpg";

        // Act
        _fileService.DeleteFile(fileUrl);

        // Assert
        Assert.False(
            File.Exists(filePath));
    }

    [Fact]
    public void DeleteFile_ShouldDeleteFile_WhenFullUrlIsProvided()
    {
        // Arrange
        var folder = Path.Combine(
            _testRootPath,
            "uploads",
            "books");

        Directory.CreateDirectory(folder);

        var fileName = "book.jpg";

        var filePath = Path.Combine(
            folder,
            fileName);

        File.WriteAllText(
            filePath,
            "test");

        var requestContext =
            new DefaultHttpContext();

        requestContext.Request.Scheme =
            "https";

        requestContext.Request.Host =
            new HostString("localhost:5001");

        _httpContextAccessorMock
            .Setup(x => x.HttpContext)
            .Returns(requestContext);

        var fileUrl =
            "https://localhost:5001/uploads/books/book.jpg";

        // Act
        _fileService.DeleteFile(fileUrl);

        // Assert
        Assert.False(
            File.Exists(filePath));
    }



    public void Dispose()
    {
        if (Directory.Exists(_testRootPath))
        {
            Directory.Delete(
                _testRootPath,
                recursive: true);
        }
    }
}