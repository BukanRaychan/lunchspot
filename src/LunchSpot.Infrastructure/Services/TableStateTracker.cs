using System.Collections.Concurrent;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.StatusDto;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.DetectionDto;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using LunchSpot.Core.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LunchSpot.Infrastructure.Services;

public class TableStateTracker(
  IServiceScopeFactory scopeFactory,
  ILogger<TableStateTracker> logger)
  : ITableStateTracker
{
    private readonly ConcurrentDictionary<Guid, TableDetectionState> _detectionStates = new();

    private OccupancySetting? _cachedSetting;
    private DateTime _cacheTimestamp = DateTime.MinValue;

    public async Task ProcessOccupancyResultAsync(TableOccupancyResult occupancyResult)
    {
        DateTime now = DateTime.UtcNow;

        TimeSpan cacheDuration = _cachedSetting?.CacheDuration ?? TimeSpan.FromMinutes(1);
        if (_cachedSetting == null || now - _cacheTimestamp > cacheDuration)
        {
          using IServiceScope scope = scopeFactory.CreateScope();
          IOccupancySettingRepository occupancySettingRepository = scope.ServiceProvider.GetRequiredService<IOccupancySettingRepository>();
          _cachedSetting = await occupancySettingRepository.GetAsync();
          _cacheTimestamp = now;
        }

        OccupancySetting setting = _cachedSetting;

        foreach (var (tableId, detectedAsOccupied) in occupancyResult.Occupancies)
        {
          CanteenTable? table = occupancyResult.EvaluatedTables.FirstOrDefault(t => t.Id == tableId);
            if (table == null) continue;

            int currentStatusId = table.StatusId ?? (int)StatusEnum.Available;
            bool currentlyOccupiedInDb = currentStatusId == (int)StatusEnum.Occupied;

            if (detectedAsOccupied == currentlyOccupiedInDb)
            {
                _detectionStates.TryRemove(tableId, out _);
                continue;
            }

            TableDetectionState state = _detectionStates.GetOrAdd(tableId, _ => new TableDetectionState(detectedAsOccupied, now));

            bool stateFlickered = state.IsOccupied != detectedAsOccupied;
            if (stateFlickered)
            {
                TableDetectionState newState = new TableDetectionState(detectedAsOccupied, now);
                _detectionStates[tableId] = newState;
                state = newState;
            }

            double elapsedSeconds = (now - state.FirstDetectedAt).TotalSeconds;
            double threshold = detectedAsOccupied 
                ? setting.PersonEnterThresholdSeconds 
                : setting.PersonExitThresholdSeconds;

            if (!(elapsedSeconds >= threshold))
            {
              continue;
            }

            int newStatusId = detectedAsOccupied ? (int)StatusEnum.Occupied : (int)StatusEnum.Available; 
                
            bool updated;
            using (IServiceScope scope = scopeFactory.CreateScope())
            {
              ICanteenTableRepository canteenTableRepository = scope.ServiceProvider.GetRequiredService<ICanteenTableRepository>();
              updated = await canteenTableRepository.UpdateStatusTableAsync(new UpdateCanteenTableStatusDto 
              { 
                Id = tableId, 
                StatusId = newStatusId 
              });
            }

            if (updated)
            {
              table.StatusId = newStatusId;
                    
              logger.LogInformation("Table {TableId} status changed to {NewStatusId} after {ElapsedSeconds:F1}s threshold.", tableId, newStatusId, elapsedSeconds);

              DetectionResultDto dto = new DetectionResultDto
              {
                CanteenTableId = tableId,
                TableName = table.Name,
                Status = new StatusResponseDto
                {
                  Id = newStatusId,
                  Name = ((StatusEnum)newStatusId).ToString()
                }
              };

              using IServiceScope broadcastScope = scopeFactory.CreateScope();
              ITableStatusBroadcaster broadcaster = broadcastScope.ServiceProvider.GetRequiredService<ITableStatusBroadcaster>();
              await broadcaster.BroadcastTableStatusAsync(table.CanteenId, dto);
            }

            _detectionStates.TryRemove(tableId, out _);
        }
    }

    public void InvalidateSettingCache()
    {
        _cachedSetting = null;
    }
}

public record TableDetectionState(bool IsOccupied, DateTime FirstDetectedAt);
