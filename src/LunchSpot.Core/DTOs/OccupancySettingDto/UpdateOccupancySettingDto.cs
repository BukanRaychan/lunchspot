namespace LunchSpot.Core.DTOs.OccupancySettingDto;

public class UpdateOccupancySettingDto
{
    public double PersonEnterThresholdSeconds { get; init; }
    public double PersonExitThresholdSeconds { get; init; }
    public double MinimumOverlapThreshold { get; init; }
    public int CacheDurationSeconds { get; init; }
}
