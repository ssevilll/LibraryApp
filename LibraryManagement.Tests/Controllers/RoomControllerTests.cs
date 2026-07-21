using AutoMapper;
using LibraryManagement.API.Controllers;
using LibraryManagement.Business.DTOs.StudyRoomDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using LibraryManagement.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Linq.Expressions;

namespace LibraryManagement.Tests.Controllers
{
    public class RoomControllerTests
    {
        private readonly Mock<IRepository<StudyRoom>> _roomRepository = new();
        private readonly Mock<IRepository<Amenity>> _amenityRepository = new();
        private readonly Mock<IMapper> _mapper = new();

        private RoomController CreateController()
        {
            return new RoomController(
                _roomRepository.Object,
                _amenityRepository.Object,
                _mapper.Object);
        }

        [Fact]
        public async Task GetAllRooms_ShouldReturnOkWithRooms()
        {
            // Arrange
            var rooms = new List<StudyRoom>
    {
        new StudyRoom
        {
            Id = Guid.NewGuid(),
            Name = "Study Room A",
            Capacity = 4,
            RoomAmenities = new List<RoomAmenities>()
        },
        new StudyRoom
        {
            Id = Guid.NewGuid(),
            Name = "Study Room B",
            Capacity = 8,
            RoomAmenities = new List<RoomAmenities>()
        }
    };

            var roomDtos = new List<StudyRoomReturnDto>
    {
        new StudyRoomReturnDto
        {
            Id = rooms[0].Id,
            Name = "Study Room A"
        },
        new StudyRoomReturnDto
        {
            Id = rooms[1].Id,
            Name = "Study Room B"
        }
    };

            _roomRepository
                .Setup(x => x.GetAllAsync(
                    It.IsAny<Func<IQueryable<StudyRoom>, IQueryable<StudyRoom>>>()))
                .ReturnsAsync(rooms);

            _mapper
                .Setup(x => x.Map<List<StudyRoomReturnDto>>(
                    It.IsAny<IEnumerable<StudyRoom>>()))
                .Returns(roomDtos);

            var controller = CreateController();

            // Act
            var result = await controller.GetAllRooms();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedRooms =
                Assert.IsType<List<StudyRoomReturnDto>>(okResult.Value);

            Assert.Equal(2, returnedRooms.Count);
        }


        [Fact]
        public async Task GetRoomById_ShouldReturnOk_WhenRoomExists()
        {
            // Arrange
            var roomId = Guid.NewGuid();

            var room = new StudyRoom
            {
                Id = roomId,
                Name = "Quiet Study Room",
                Capacity = 6,
                RoomAmenities = new List<RoomAmenities>()
            };

            var roomDto = new StudyRoomReturnDto
            {
                Id = roomId,
                Name = "Quiet Study Room"
            };

            _roomRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<StudyRoom, bool>>>(),
                    It.IsAny<Func<IQueryable<StudyRoom>, IQueryable<StudyRoom>>>()))
                .ReturnsAsync(room);

            _mapper
                .Setup(x => x.Map<StudyRoomReturnDto>(
                    It.IsAny<StudyRoom>()))
                .Returns(roomDto);

            var controller = CreateController();

            // Act
            var result = await controller.GetRoomById(roomId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedRoom =
                Assert.IsType<StudyRoomReturnDto>(okResult.Value);

            Assert.Equal(roomId, returnedRoom.Id);
            Assert.Equal("Quiet Study Room", returnedRoom.Name);
        }


        [Fact]
        public async Task GetRoomById_ShouldReturnNotFound_WhenRoomDoesNotExist()
        {
            // Arrange
            var roomId = Guid.NewGuid();

            _roomRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<StudyRoom, bool>>>(),
                    It.IsAny<Func<IQueryable<StudyRoom>, IQueryable<StudyRoom>>>()))
                .ReturnsAsync((StudyRoom?)null);

            var controller = CreateController();

            // Act
            var result = await controller.GetRoomById(roomId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }


        [Fact]
        public async Task CreateRoom_ShouldCreateRoomSuccessfully()
        {
            // Arrange
            var libraryId = Guid.NewGuid();
            var amenityId = Guid.NewGuid();

            var dto = new StudyRoomCreateDto
            {
                Name = "Silent Study Room",
                Capacity = 6,
                IsAvailable = true,
                LibraryId = libraryId,
                AmenityIds = new List<Guid>
        {
            amenityId
        }
            };

            var room = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Capacity = dto.Capacity,
                IsAvailable = dto.IsAvailable,
                LibraryId = dto.LibraryId
            };

            var amenity = new Amenity
            {
                Id = amenityId
            };

            var roomDto = new StudyRoomReturnDto
            {
                Id = room.Id,
                Name = room.Name
            };

            _mapper
                .Setup(x => x.Map<StudyRoom>(dto))
                .Returns(room);

            _roomRepository
                .Setup(x => x.IsExistAsync(
                    It.IsAny<Expression<Func<StudyRoom, bool>>>()))
                .ReturnsAsync(false);

            _amenityRepository
                .Setup(x => x.GetByIdAsync(amenityId))
                .ReturnsAsync(amenity);

            _roomRepository
                .Setup(x => x.AddAsync(room))
                .Returns(Task.CompletedTask);

            _roomRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            _roomRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<StudyRoom, bool>>>(),
                    It.IsAny<Func<IQueryable<StudyRoom>, IQueryable<StudyRoom>>>()))
                .ReturnsAsync(room);

            _mapper
                .Setup(x => x.Map<StudyRoomReturnDto>(room))
                .Returns(roomDto);

            var controller = CreateController();

            // Act
            var result = await controller.CreateRoom(dto);

            // Assert
            var createdResult =
                Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal(nameof(RoomController.GetRoomById),
                createdResult.ActionName);

            Assert.Equal(room.Id,
                createdResult.RouteValues!["id"]);

            _roomRepository.Verify(
                x => x.AddAsync(room),
                Times.Once);

            _roomRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }


        [Fact]
        public async Task CreateRoom_ShouldReturnBadRequest_WhenRoomAlreadyExists()
        {
            // Arrange
            var libraryId = Guid.NewGuid();

            var dto = new StudyRoomCreateDto
            {
                Name = "Existing Room",
                Capacity = 6,
                IsAvailable = true,
                LibraryId = libraryId,
                AmenityIds = new List<Guid>()
            };

            var room = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                LibraryId = libraryId
            };

            _mapper
                .Setup(x => x.Map<StudyRoom>(dto))
                .Returns(room);

            _roomRepository
                .Setup(x => x.IsExistAsync(
                    It.IsAny<Expression<Func<StudyRoom, bool>>>()))
                .ReturnsAsync(true);

            var controller = CreateController();

            // Act
            var result = await controller.CreateRoom(dto);

            // Assert
            var badRequestResult =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.NotNull(badRequestResult.Value);

            _roomRepository.Verify(
                x => x.AddAsync(It.IsAny<StudyRoom>()),
                Times.Never);

            _roomRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }


        [Fact]
        public async Task CreateRoom_ShouldReturnBadRequest_WhenAmenityDoesNotExist()
        {
            // Arrange
            var libraryId = Guid.NewGuid();
            var amenityId = Guid.NewGuid();

            var dto = new StudyRoomCreateDto
            {
                Name = "Study Room",
                Capacity = 4,
                IsAvailable = true,
                LibraryId = libraryId,
                AmenityIds = new List<Guid>
        {
            amenityId
        }
            };

            var room = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                LibraryId = libraryId
            };

            _mapper
                .Setup(x => x.Map<StudyRoom>(dto))
                .Returns(room);

            _roomRepository
                .Setup(x => x.IsExistAsync(
                    It.IsAny<Expression<Func<StudyRoom, bool>>>()))
                .ReturnsAsync(false);

            _amenityRepository
                .Setup(x => x.GetByIdAsync(amenityId))
                .ReturnsAsync((Amenity?)null);

            var controller = CreateController();

            // Act
            var result = await controller.CreateRoom(dto);

            // Assert
            var badRequestResult =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.NotNull(badRequestResult.Value);

            _roomRepository.Verify(
                x => x.AddAsync(It.IsAny<StudyRoom>()),
                Times.Never);

            _roomRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }


        [Fact]
        public async Task UpdateRoom_ShouldReturnNoContent_WhenRoomIsUpdatedSuccessfully()
        {
            // Arrange
            var roomId = Guid.NewGuid();
            var libraryId = Guid.NewGuid();
            var amenityId = Guid.NewGuid();

            var dto = new StudyRoomUpdateDto
            {
                Name = "Updated Study Room",
                Capacity = 10,
                IsAvailable = true,
                LibraryId = libraryId,
                AmenityIds = new List<Guid>
        {
            amenityId
        }
            };

            var room = new StudyRoom
            {
                Id = roomId,
                Name = "Old Room",
                Capacity = 4,
                IsAvailable = false,
                LibraryId = Guid.NewGuid(),
                RoomAmenities = new List<RoomAmenities>
        {
            new RoomAmenities
            {
                RoomId = roomId,
                AmenityId = Guid.NewGuid()
            }
        }
            };

            var amenity = new Amenity
            {
                Id = amenityId
            };

            _roomRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<StudyRoom, bool>>>(),
                    It.IsAny<Func<IQueryable<StudyRoom>, IQueryable<StudyRoom>>>()))
                .ReturnsAsync(room);

            _amenityRepository
                .Setup(x => x.GetByIdAsync(amenityId))
                .ReturnsAsync(amenity);

            var controller = CreateController();

            // Act
            var result = await controller.UpdateRoom(roomId, dto);

            // Assert
            Assert.IsType<NoContentResult>(result);

            Assert.Equal("Updated Study Room", room.Name);
            Assert.Equal(10, room.Capacity);
            Assert.True(room.IsAvailable);
            Assert.Equal(libraryId, room.LibraryId);

            Assert.Single(room.RoomAmenities);
            Assert.Equal(amenityId, room.RoomAmenities.First().AmenityId);

            _roomRepository.Verify(
                x => x.Update(room),
                Times.Once);

            _roomRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }


        [Fact]
        public async Task UpdateRoom_ShouldReturnNotFound_WhenRoomDoesNotExist()
        {
            // Arrange
            var roomId = Guid.NewGuid();

            var dto = new StudyRoomUpdateDto
            {
                Name = "Updated Room",
                Capacity = 8,
                IsAvailable = true,
                LibraryId = Guid.NewGuid(),
                AmenityIds = new List<Guid>()
            };

            _roomRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<StudyRoom, bool>>>(),
                    It.IsAny<Func<IQueryable<StudyRoom>, IQueryable<StudyRoom>>>()))
                .ReturnsAsync((StudyRoom?)null);

            var controller = CreateController();

            // Act
            var result = await controller.UpdateRoom(roomId, dto);

            // Assert
            Assert.IsType<NotFoundResult>(result);

            _roomRepository.Verify(
                x => x.Update(It.IsAny<StudyRoom>()),
                Times.Never);

            _roomRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }


        [Fact]
        public async Task UpdateRoom_ShouldReturnBadRequest_WhenAmenityDoesNotExist()
        {
            // Arrange
            var roomId = Guid.NewGuid();
            var amenityId = Guid.NewGuid();

            var dto = new StudyRoomUpdateDto
            {
                Name = "Updated Room",
                Capacity = 8,
                IsAvailable = true,
                LibraryId = Guid.NewGuid(),
                AmenityIds = new List<Guid>
        {
            amenityId
        }
            };

            var room = new StudyRoom
            {
                Id = roomId,
                Name = "Old Room",
                Capacity = 4,
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>()
            };

            _roomRepository
                .Setup(x => x.GetByFilterAsync(
                    It.IsAny<Expression<Func<StudyRoom, bool>>>(),
                    It.IsAny<Func<IQueryable<StudyRoom>, IQueryable<StudyRoom>>>()))
                .ReturnsAsync(room);

            _amenityRepository
                .Setup(x => x.GetByIdAsync(amenityId))
                .ReturnsAsync((Amenity?)null);

            var controller = CreateController();

            // Act
            var result = await controller.UpdateRoom(roomId, dto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);

            _roomRepository.Verify(
                x => x.Update(It.IsAny<StudyRoom>()),
                Times.Never);

            _roomRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }


        [Fact]
        public async Task DeleteRoom_ShouldReturnNoContent_WhenRoomExists()
        {
            // Arrange
            var roomId = Guid.NewGuid();

            var room = new StudyRoom
            {
                Id = roomId,
                Name = "Study Room",
                Capacity = 6
            };

            _roomRepository
                .Setup(x => x.GetByIdAsync(roomId))
                .ReturnsAsync(room);

            var controller = CreateController();

            // Act
            var result = await controller.DeleteRoom(roomId);

            // Assert
            Assert.IsType<NoContentResult>(result);

            _roomRepository.Verify(
                x => x.Delete(roomId),
                Times.Once);

            _roomRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }



        [Fact]
        public async Task DeleteRoom_ShouldReturnNotFound_WhenRoomDoesNotExist()
        {
            // Arrange
            var roomId = Guid.NewGuid();

            _roomRepository
                .Setup(x => x.GetByIdAsync(roomId))
                .ReturnsAsync((StudyRoom?)null);

            var controller = CreateController();

            // Act
            var result = await controller.DeleteRoom(roomId);

            // Assert
            Assert.IsType<NotFoundResult>(result);

            _roomRepository.Verify(
                x => x.Delete(It.IsAny<Guid>()),
                Times.Never);

            _roomRepository.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }


        [Fact]
        public async Task DeleteRoom_ShouldDeleteCorrectRoom()
        {
            // Arrange
            var roomId = Guid.NewGuid();

            var room = new StudyRoom
            {
                Id = roomId,
                Name = "Meeting Room",
                Capacity = 10
            };

            _roomRepository
                .Setup(x => x.GetByIdAsync(roomId))
                .ReturnsAsync(room);

            var controller = CreateController();

            // Act
            await controller.DeleteRoom(roomId);

            // Assert
            _roomRepository.Verify(
                x => x.Delete(roomId),
                Times.Once);

            _roomRepository.Verify(
                x => x.Delete(It.Is<Guid>(id => id == roomId)),
                Times.Once);
        }



        [Fact]
        public async Task Filter_ShouldReturnRoomsWithAtLeastMinimumCapacity()
        {
            // Arrange
            var matchingRoom = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Large Room",
                Capacity = 20,
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>(),
                RoomReservations = new List<RoomReservation>()
            };

            var nonMatchingRoom = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Small Room",
                Capacity = 5,
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>(),
                RoomReservations = new List<RoomReservation>()
            };

            var rooms = new List<StudyRoom>
    {
        matchingRoom,
        nonMatchingRoom
    };

            _roomRepository
                .Setup(x => x.Query())
                .Returns(
        new TestAsyncEnumerable<StudyRoom>(
            rooms));

            _mapper
                .Setup(x => x.Map<IEnumerable<StudyRoomReturnDto>>(
                    It.IsAny<IEnumerable<StudyRoom>>()))
                .Returns((IEnumerable<StudyRoom> input) =>
                    input.Select(x => new StudyRoomReturnDto
                    {
                        Id = x.Id,
                        Name = x.Name
                    }));

            var controller = CreateController();

            var filter = new StudyRoomFilterDto
            {
                MinCapacity = 10
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedRooms =
                Assert.IsAssignableFrom<IEnumerable<StudyRoomReturnDto>>(
                    okResult.Value);

            Assert.Single(returnedRooms);
            Assert.Equal("Large Room", returnedRooms.First().Name);
        }



        [Fact]
        public async Task Filter_ShouldReturnRoomsContainingAllRequestedAmenities()
        {
            // Arrange
            var amenityId1 = Guid.NewGuid();
            var amenityId2 = Guid.NewGuid();
            var amenityId3 = Guid.NewGuid();

            var matchingRoom = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Matching Room",
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>
        {
            new RoomAmenities
            {
                AmenityId = amenityId1
            },
            new RoomAmenities
            {
                AmenityId = amenityId2
            }
        },
                RoomReservations = new List<RoomReservation>()
            };

            var nonMatchingRoom = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Non Matching Room",
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>
        {
            new RoomAmenities
            {
                AmenityId = amenityId1
            }
        },
                RoomReservations = new List<RoomReservation>()
            };

            var rooms = new List<StudyRoom>
    {
        matchingRoom,
        nonMatchingRoom
    };

            _roomRepository
                .Setup(x => x.Query())
                .Returns(
        new TestAsyncEnumerable<StudyRoom>(
            rooms));

            _mapper
                .Setup(x => x.Map<IEnumerable<StudyRoomReturnDto>>(
                    It.IsAny<IEnumerable<StudyRoom>>()))
                .Returns((IEnumerable<StudyRoom> input) =>
                    input.Select(x => new StudyRoomReturnDto
                    {
                        Id = x.Id,
                        Name = x.Name
                    }));

            var controller = CreateController();

            var filter = new StudyRoomFilterDto
            {
                AmenityIds = new List<Guid>
        {
            amenityId1,
            amenityId2
        }
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedRooms =
                Assert.IsAssignableFrom<IEnumerable<StudyRoomReturnDto>>(
                    okResult.Value);

            Assert.Single(returnedRooms);
            Assert.Equal("Matching Room", returnedRooms.First().Name);
        }



        [Fact]
        public async Task Filter_ShouldReturnOnlyAvailableRooms_WhenAvailableOnlyIsTrue()
        {
            // Arrange
            var availableRoom = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Available Room",
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>(),
                RoomReservations = new List<RoomReservation>()
            };

            var unavailableRoom = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Unavailable Room",
                IsAvailable = false,
                RoomAmenities = new List<RoomAmenities>(),
                RoomReservations = new List<RoomReservation>()
            };

            var rooms = new List<StudyRoom>
    {
        availableRoom,
        unavailableRoom
    };

            _roomRepository
                .Setup(x => x.Query())
                .Returns(
        new TestAsyncEnumerable<StudyRoom>(
            rooms));

            _mapper
                .Setup(x => x.Map<IEnumerable<StudyRoomReturnDto>>(
                    It.IsAny<IEnumerable<StudyRoom>>()))
                .Returns((IEnumerable<StudyRoom> input) =>
                    input.Select(x => new StudyRoomReturnDto
                    {
                        Id = x.Id,
                        Name = x.Name
                    }));

            var controller = CreateController();

            var filter = new StudyRoomFilterDto
            {
                AvailableOnly = true
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedRooms =
                Assert.IsAssignableFrom<IEnumerable<StudyRoomReturnDto>>(
                    okResult.Value);

            Assert.Single(returnedRooms);
            Assert.Equal("Available Room", returnedRooms.First().Name);
        }



        [Fact]
        public async Task Filter_ShouldApplyMultipleFiltersTogether()
        {
            // Arrange
            var libraryId = Guid.NewGuid();
            var amenityId = Guid.NewGuid();

            var matchingRoom = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Matching Room",
                LibraryId = libraryId,
                Capacity = 20,
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>
        {
            new RoomAmenities
            {
                AmenityId = amenityId
            }
        },
                RoomReservations = new List<RoomReservation>()
            };

            var wrongLibraryRoom = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Wrong Library",
                LibraryId = Guid.NewGuid(),
                Capacity = 20,
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>
        {
            new RoomAmenities
            {
                AmenityId = amenityId
            }
        },
                RoomReservations = new List<RoomReservation>()
            };

            var smallRoom = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Small Room",
                LibraryId = libraryId,
                Capacity = 5,
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>
        {
            new RoomAmenities
            {
                AmenityId = amenityId
            }
        },
                RoomReservations = new List<RoomReservation>()
            };

            var rooms = new List<StudyRoom>
    {
        matchingRoom,
        wrongLibraryRoom,
        smallRoom
    };

            _roomRepository
                .Setup(x => x.Query())
                .Returns(
        new TestAsyncEnumerable<StudyRoom>(
            rooms));

            _mapper
                .Setup(x => x.Map<IEnumerable<StudyRoomReturnDto>>(
                    It.IsAny<IEnumerable<StudyRoom>>()))
                .Returns((IEnumerable<StudyRoom> input) =>
                    input.Select(x => new StudyRoomReturnDto
                    {
                        Id = x.Id,
                        Name = x.Name
                    }));

            var controller = CreateController();

            var filter = new StudyRoomFilterDto
            {
                LibraryId = libraryId,
                MinCapacity = 10,
                AmenityIds = new List<Guid>
        {
            amenityId
        },
                AvailableOnly = true
            };

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedRooms =
                Assert.IsAssignableFrom<IEnumerable<StudyRoomReturnDto>>(
                    okResult.Value);

            Assert.Single(returnedRooms);
            Assert.Equal("Matching Room", returnedRooms.First().Name);
        }


        [Fact]
        public async Task Filter_ShouldReturnAllRooms_WhenNoFiltersAreProvided()
        {
            // Arrange
            var room1 = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Room 1",
                IsAvailable = true,
                RoomAmenities = new List<RoomAmenities>(),
                RoomReservations = new List<RoomReservation>()
            };

            var room2 = new StudyRoom
            {
                Id = Guid.NewGuid(),
                Name = "Room 2",
                IsAvailable = false,
                RoomAmenities = new List<RoomAmenities>(),
                RoomReservations = new List<RoomReservation>()
            };

            var rooms = new List<StudyRoom>
    {
        room1,
        room2
    };

            _roomRepository
                .Setup(x => x.Query())
                .Returns(
        new TestAsyncEnumerable<StudyRoom>(
            rooms));

            _mapper
                .Setup(x => x.Map<IEnumerable<StudyRoomReturnDto>>(
                    It.IsAny<IEnumerable<StudyRoom>>()))
                .Returns((IEnumerable<StudyRoom> input) =>
                    input.Select(x => new StudyRoomReturnDto
                    {
                        Id = x.Id,
                        Name = x.Name
                    }));

            var controller = CreateController();

            var filter = new StudyRoomFilterDto();

            // Act
            var result = await controller.Filter(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedRooms =
                Assert.IsAssignableFrom<IEnumerable<StudyRoomReturnDto>>(
                    okResult.Value);

            Assert.Equal(2, returnedRooms.Count());
        }



    }
}
