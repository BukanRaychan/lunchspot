using LunchSpot.Core.Models;

namespace LunchSpot.Application.Utils;

public static class TableOverlapChecker
{
  public static bool Overlaps(CanteenTable a, CanteenTable b)
  {
    if (a.InterfacePositionX is null || a.InterfacePositionY is null) return false;
    if (b.InterfacePositionX is null || b.InterfacePositionY is null) return false;

    double aMinX = a.InterfacePositionX.Value - a.ContainerAreaWidth / 2;
    double aMaxX = a.InterfacePositionX.Value + a.ContainerAreaWidth / 2;
    double aMinY = a.InterfacePositionY.Value - a.ContainerAreaHeight / 2;
    double aMaxY = a.InterfacePositionY.Value + a.ContainerAreaHeight / 2;

    double bMinX = b.InterfacePositionX.Value - b.ContainerAreaWidth / 2;
    double bMaxX = b.InterfacePositionX.Value + b.ContainerAreaWidth / 2;
    double bMinY = b.InterfacePositionY.Value - b.ContainerAreaHeight / 2;
    double bMaxY = b.InterfacePositionY.Value + b.ContainerAreaHeight / 2;

    return aMinX < bMaxX && aMaxX > bMinX && aMinY < bMaxY && aMaxY > bMinY;
  }
}
