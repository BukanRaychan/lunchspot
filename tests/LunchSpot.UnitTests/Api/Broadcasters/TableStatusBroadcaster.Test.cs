using LunchSpot.Api.Broadcasters;
using LunchSpot.Api.Hubs;
using LunchSpot.Core.DTOs.DetectionDto;
using LunchSpot.Core.Interfaces.HubClients;
using Microsoft.AspNetCore.SignalR;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Broadcasters;

[TestFixture]
public class TableStatusBroadcasterTest
{
    private IHubContext<DetectionHub, IDetectionClient> _hubContext = null!;
    private IHubClients<IDetectionClient> _hubClients = null!;
    private IDetectionClient _detectionClient = null!;
    private TableStatusBroadcaster _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _hubContext = Substitute.For<IHubContext<DetectionHub, IDetectionClient>>();

        _hubClients = Substitute.For<IHubClients<IDetectionClient>>();

        _detectionClient = Substitute.For<IDetectionClient>();

        _hubContext.Clients.Returns(_hubClients);
        _hubClients.Group(Arg.Any<string>()).Returns(_detectionClient);

        _sut = new TableStatusBroadcaster(_hubContext);
    }

    [Test]
    public async Task BroadcastTableStatusAsync_WhenCalled_SendsMessageToCanteenGroup()
    {
        // Arrange
        Guid canteenId = Guid.NewGuid();
        DetectionResultDto dto = new();

        // Act
        await _sut.BroadcastTableStatusAsync(canteenId, dto);

        // Assert
        _hubClients.Received(1).Group(DetectionHub.CanteenGroupName(canteenId));
        await _detectionClient.Received(1).CanteenTableStatus(dto);
    }
}
