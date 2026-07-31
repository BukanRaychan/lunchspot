namespace LunchSpot.Core.Interfaces.Services;

using DTOs.DetectionDto;

public interface ITableStatusBroadcaster
{
    Task BroadcastTableStatusAsync(Guid canteenId, DetectionResultDto dto);
}
