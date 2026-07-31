namespace LunchSpot.Core.Interfaces.Hubs;

public interface IDetectionHub
{
    Task JoinCanteenGroup(Guid canteenId);

    Task LeaveCanteenGroup(Guid canteenId);
}
