using LunchSpot.Application.Utils;
using LunchSpot.Core.Models;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Utils;

[TestFixture]
public class TableOverlapCheckerTest
{
  private static CanteenTable Table(int? x, int? y, double w, double h) =>
    new() { InterfacePositionX = x, InterfacePositionY = y, ContainerAreaWidth = w, ContainerAreaHeight = h };

  [Test]
  public void Overlaps_IdenticalPositionAndSize_ReturnsTrue()
  {
    CanteenTable a = Table(100, 100, 100, 100);
    CanteenTable b = Table(100, 100, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(a, b), Is.True);
  }

  [Test]
  public void Overlaps_OneFullyInsideTheOther_ReturnsTrue()
  {
    CanteenTable outer = Table(100, 100, 100, 100);
    CanteenTable inner = Table(100, 100, 20, 20);

    Assert.That(TableOverlapChecker.Overlaps(outer, inner), Is.True);
  }

  [Test]
  public void Overlaps_PartiallyOverlappingBoxes_ReturnsTrue()
  {
    CanteenTable a = Table(100, 100, 100, 100);
    CanteenTable b = Table(140, 100, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(a, b), Is.True);
  }

  [Test]
  public void Overlaps_DiagonallyOverlappingBoxes_ReturnsTrue()
  {
    CanteenTable a = Table(50, 50, 100, 100);
    CanteenTable b = Table(140, 140, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(a, b), Is.True);
  }

  [Test]
  public void Overlaps_SeparateBoxesWithGapBetween_ReturnsFalse()
  {
    CanteenTable a = Table(100, 100, 100, 100);
    CanteenTable b = Table(300, 100, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(a, b), Is.False);
  }

  [Test]
  public void Overlaps_BoxesExactlyTouchingAtAnEdge_ReturnsFalse()
  {
    CanteenTable a = Table(100, 100, 100, 100);
    CanteenTable b = Table(200, 100, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(a, b), Is.False);
  }

  [Test]
  public void Overlaps_BoxesExactlyTouchingAtACorner_ReturnsFalse()
  {
    CanteenTable a = Table(50, 50, 100, 100);
    CanteenTable b = Table(150, 150, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(a, b), Is.False);
  }

  [Test]
  public void Overlaps_DiagonallySeparatedWithNoContact_ReturnsFalse()
  {
    CanteenTable a = Table(50, 50, 100, 100);
    CanteenTable b = Table(250, 250, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(a, b), Is.False);
  }

  [Test]
  public void Overlaps_FirstTableUnplaced_ReturnsFalse()
  {
    CanteenTable unplaced = Table(null, null, 100, 100);
    CanteenTable placed = Table(100, 100, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(unplaced, placed), Is.False);
  }

  [Test]
  public void Overlaps_SecondTableUnplaced_ReturnsFalse()
  {
    CanteenTable placed = Table(100, 100, 100, 100);
    CanteenTable unplaced = Table(null, null, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(placed, unplaced), Is.False);
  }

  [Test]
  public void Overlaps_BothTablesUnplaced_ReturnsFalse()
  {
    CanteenTable a = Table(null, null, 100, 100);
    CanteenTable b = Table(null, null, 100, 100);

    Assert.That(TableOverlapChecker.Overlaps(a, b), Is.False);
  }
}
