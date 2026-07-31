using AutoMapper;
using LunchSpot.Application.Services;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.StatusDto;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Services;

[TestFixture]
public class StatusServiceTest
{
  private IStatusRepository _statusRepository = null!;
  private IMapper _mapper = null!;
  private StatusService _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _statusRepository = Substitute.For<IStatusRepository>();
    _mapper = Substitute.For<IMapper>();
    _sut = new StatusService(_statusRepository, _mapper);
  }

  [Test]
  public async Task GetAllStatusesAsync_StatusesExist_ReturnsSuccessWithMappedList()
  {
    // Arrange
    List<Status> statuses = [new() { Id = 1, Name = "Available" }];
    List<StatusResponseDto> mapped = [new() { Id = 1, Name = "Available" }];

    _statusRepository.GetAllAsync().Returns(statuses);
    _mapper.Map<List<StatusResponseDto>>(statuses).Returns(mapped);

    // Act
    ApiResponseDto<List<StatusResponseDto>> result = await _sut.GetAllStatusesAsync();

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.EquivalentTo(mapped));
    });
  }

  [Test]
  public async Task GetAllStatusesAsync_NoStatusesExist_ReturnsSuccessWithEmptyList()
  {
    // Arrange
    _statusRepository.GetAllAsync().Returns([]);
    _mapper.Map<List<StatusResponseDto>>(Arg.Any<List<Status>>()).Returns([]);

    // Act
    ApiResponseDto<List<StatusResponseDto>> result = await _sut.GetAllStatusesAsync();

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.Empty);
    });
  }

  [Test]
  public async Task GetStatusByIdAsync_StatusDoesNotExist_ReturnsError()
  {
    // Arrange
    const int id = 1;
    _statusRepository.GetById(id).Returns((Status?)null);

    // Act
    ApiResponseDto<StatusResponseDto> result = await _sut.GetStatusByIdAsync(id);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task GetStatusByIdAsync_StatusExists_ReturnsSuccessWithMappedResult()
  {
    // Arrange
    const int id = 1;
    Status status = new() { Id = id, Name = "Available" };
    StatusResponseDto mapped = new() { Id = id, Name = "Available" };

    _statusRepository.GetById(id).Returns(status);
    _mapper.Map<StatusResponseDto>(status).Returns(mapped);

    // Act
    ApiResponseDto<StatusResponseDto> result = await _sut.GetStatusByIdAsync(id);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.EqualTo(mapped));
    });
  }
}
