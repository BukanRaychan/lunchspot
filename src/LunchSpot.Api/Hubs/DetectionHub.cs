using LunchSpot.Core.Interfaces.HubClients;
using LunchSpot.Core.Interfaces.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace LunchSpot.Api.Hubs;

public sealed class DetectionHub : Hub<IDetectionClient>, IDetectionHub
{
    public static string CanteenGroupName(Guid canteenId) => $"canteen-{canteenId}";

    public Task JoinCanteenGroup(Guid canteenId) =>
        Groups.AddToGroupAsync(Context.ConnectionId, CanteenGroupName(canteenId));

    public Task LeaveCanteenGroup(Guid canteenId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, CanteenGroupName(canteenId));
}
