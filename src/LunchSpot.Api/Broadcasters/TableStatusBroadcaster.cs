using LunchSpot.Api.Hubs;
using LunchSpot.Core.DTOs.DetectionDto;
using LunchSpot.Core.Interfaces.HubClients;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.SignalR;

namespace LunchSpot.Api.Broadcasters;

public class TableStatusBroadcaster(IHubContext<DetectionHub, IDetectionClient> hubContext) : ITableStatusBroadcaster
{
  public async Task BroadcastTableStatusAsync(Guid canteenId, DetectionResultDto dto)
    {
        await hubContext.Clients.Group(DetectionHub.CanteenGroupName(canteenId)).CanteenTableStatus(dto);
    }
}
