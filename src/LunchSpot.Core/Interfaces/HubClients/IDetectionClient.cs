using LunchSpot.Core.DTOs.DetectionDto;

namespace LunchSpot.Core.Interfaces.HubClients;

public interface IDetectionClient
{
    Task CanteenTableStatus(DetectionResultDto detectionResultDto);
}