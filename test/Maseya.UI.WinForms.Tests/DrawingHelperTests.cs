// <copyright file="DrawingHelperTests.cs" organization="Maseya">
//     Copyright (c) 2026 spel werdz rite (SWR).
//     Licensed under the Mozilla Public License 2.0.
//     See LICENSE in the project root for license information, or visit
//     https://www.mozilla.org/MPL/2.0/.
// </copyright>

namespace Maseya.UI.WinForms.Tests;

using System.Drawing;
using System.Windows.Forms;

public class DrawingHelperTests
{
    [Fact]
    public void AddSize_AddsEachDimension()
    {
        Assert.Equal(
            new Size(13, 15),
            DrawingHelper.AddSize(new Size(10, 20), new Size(3, -5)));
    }

    [Fact]
    public void SubtractSize_SubtractsEachDimension()
    {
        Assert.Equal(
            new Size(7, 25),
            DrawingHelper.SubtractSize(new Size(10, 20), new Size(3, -5)));
    }

    [Fact]
    public void MultiplySize_MultipliesEachDimension()
    {
        Assert.Equal(
            new Size(30, -100),
            DrawingHelper.MultiplySize(new Size(10, 20), new Size(3, -5)));
    }

    [Fact]
    public void DivideSize_DividesEachDimension()
    {
        Assert.Equal(
            new Size(3, -4),
            DrawingHelper.DivideSize(new Size(10, 20), new Size(3, -5)));
    }

    [Fact]
    public void ModuloSize_ReturnsRemainderForEachDimension()
    {
        Assert.Equal(
            new Size(1, 0),
            DrawingHelper.ModuloSize(new Size(10, 20), new Size(3, -5)));
    }

    [Fact]
    public void MinSize_SelectsSmallestValueForEachDimension()
    {
        Assert.Equal(
            new Size(3, -5),
            DrawingHelper.MinSize(new Size(10, 20), new Size(3, -5)));
    }

    [Fact]
    public void MaxSize_SelectsLargestValueForEachDimension()
    {
        Assert.Equal(
            new Size(10, 20),
            DrawingHelper.MaxSize(new Size(10, 20), new Size(3, -5)));
    }

    [Theory]
    [InlineData(0, 10, 5, 15, 20, 25, 5, 15)]
    [InlineData(10, 30, 5, 15, 20, 25, 10, 25)]
    [InlineData(30, 0, 5, 15, 20, 25, 20, 15)]
    public void ClampSize_ClampsEachDimension(
        int width,
        int height,
        int minWidth,
        int minHeight,
        int maxWidth,
        int maxHeight,
        int expectedWidth,
        int expectedHeight)
    {
        Assert.Equal(
            new Size(expectedWidth, expectedHeight),
            DrawingHelper.ClampSize(
                new Size(width, height),
                new Size(minWidth, minHeight),
                new Size(maxWidth, maxHeight)));
    }

    [Fact]
    public void AbsSize_ReturnsAbsoluteValueOfEachDimension()
    {
        Assert.Equal(
            new Size(10, 20),
            DrawingHelper.AbsSize(new Size(-10, 20)));
    }

    [Fact]
    public void NegateSize_NegatesEachDimension()
    {
        Assert.Equal(
            new Size(10, -20),
            DrawingHelper.NegateSize(new Size(-10, 20)));
    }

    [Fact]
    public void AddPoint_AddsEachCoordinate()
    {
        Assert.Equal(
            new Point(13, 15),
            DrawingHelper.AddPoint(new Point(10, 20), new Point(3, -5)));
    }

    [Fact]
    public void SubtractPoint_SubtractsEachCoordinate()
    {
        Assert.Equal(
            new Point(7, 25),
            DrawingHelper.SubtractPoint(new Point(10, 20), new Point(3, -5)));
    }

    [Fact]
    public void MultiplyPoint_MultipliesEachCoordinate()
    {
        Assert.Equal(
            new Point(30, -100),
            DrawingHelper.MultiplyPoint(new Point(10, 20), new Point(3, -5)));
    }

    [Fact]
    public void DividePoint_DividesEachCoordinate()
    {
        Assert.Equal(
            new Point(3, -4),
            DrawingHelper.DividePoint(new Point(10, 20), new Point(3, -5)));
    }

    [Fact]
    public void ModuloPoint_ReturnsRemainderForEachCoordinate()
    {
        Assert.Equal(
            new Point(1, 0),
            DrawingHelper.ModuloPoint(new Point(10, 20), new Point(3, -5)));
    }

    [Fact]
    public void MinPoint_SelectsSmallestValueForEachCoordinate()
    {
        Assert.Equal(
            new Point(3, -5),
            DrawingHelper.MinPoint(new Point(10, 20), new Point(3, -5)));
    }

    [Fact]
    public void MaxPoint_SelectsLargestValueForEachCoordinate()
    {
        Assert.Equal(
            new Point(10, 20),
            DrawingHelper.MaxPoint(new Point(10, 20), new Point(3, -5)));
    }

    [Theory]
    [InlineData(0, 10, 5, 15, 20, 25, 5, 15)]
    [InlineData(10, 30, 5, 15, 20, 25, 10, 25)]
    [InlineData(30, 0, 5, 15, 20, 25, 20, 15)]
    public void ClampPoint_ClampsEachCoordinate(
        int x,
        int y,
        int minX,
        int minY,
        int maxX,
        int maxY,
        int expectedX,
        int expectedY)
    {
        Assert.Equal(
            new Point(expectedX, expectedY),
            DrawingHelper.ClampPoint(
                new Point(x, y),
                new Point(minX, minY),
                new Point(maxX, maxY)));
    }

    [Fact]
    public void AbsPoint_ReturnsAbsoluteValueOfEachCoordinate()
    {
        Assert.Equal(
            new Point(10, 20),
            DrawingHelper.AbsPoint(new Point(-10, 20)));
    }

    [Fact]
    public void NegatePoint_NegatesEachCoordinate()
    {
        Assert.Equal(
            new Point(10, -20),
            DrawingHelper.NegatePoint(new Point(-10, 20)));
    }

    [Fact]
    public void GetIndex_CombinesPointCoordinatesAndWidth()
    {
        Assert.Equal(23, DrawingHelper.GetIndex(new Point(3, 4), 5));
    }

    [Fact]
    public void GetIndex_ThrowsWhenWidthIsNotPositive()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(
            () => DrawingHelper.GetIndex(new Point(0, 0), 0));
    }

    [Fact]
    public void GetPointFromIndex_ReturnsCoordinates()
    {
        Assert.Equal(new Point(3, 4), DrawingHelper.GetPointFromIndex(23, 5));
    }

    [Fact]
    public void GetPointFromIndex_ThrowsWhenWidthIsNotPositive()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(
            () => DrawingHelper.GetPointFromIndex(0, -1));
    }

    [Theory]
    [InlineData(10, 110)]
    [InlineData(60, 60)]
    [InlineData(110, 10)]
    [InlineData(5, 115)]
    public void RightToLeftSwap_ReflectsXWithinBounds(int x, int expectedX)
    {
        Assert.Equal(
            expectedX,
            DrawingHelper.RightToLeftSwap(x, new Rectangle(10, 20, 100, 50)));
    }

    [Fact]
    public void RightToLeftSwap_PointReflectsXAndPreservesY()
    {
        Assert.Equal(
            new Point(95, 37),
            DrawingHelper.RightToLeftSwap(
                new Point(25, 37),
                new Rectangle(10, 20, 100, 50)));
    }

    [Fact]
    public void RightToLeftSwap_RectangleReflectsHorizontalEdges()
    {
        Assert.Equal(
            new Rectangle(80, 27, 15, 12),
            DrawingHelper.RightToLeftSwap(
                new Rectangle(25, 27, 15, 12),
                new Rectangle(10, 20, 100, 50)));
    }
}
