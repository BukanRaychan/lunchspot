namespace LunchSpot.Core.Detection;

public class DetectedPerson
{
  public BoundingBox BoundingBox { get; init; } = null!;
  public double Confidence { get; set; }
}
