// <copyright file="ExtensionMethodsTests.cs" organization="Maseya">
//     Copyright (c) 2026 spel werdz rite (SWR).
//     Licensed under the Mozilla Public License 2.0.
//     See LICENSE in the project root for license information, or visit
//     https://www.mozilla.org/MPL/2.0/.
// </copyright>

namespace Maseya.UI.WinForms.Tests;

public class ExtensionMethodsTests
{
    #region Inflate

    [Fact]
    public void Inflate_AsymmetricPadding_ExpandsRectangleCorrectly()
    {
        var rectangle = new Rectangle(10, 20, 100, 50);
        var padding = new Padding(1, 2, 3, 4);

        var result = rectangle.Inflate(padding);

        Assert.Equal(new Rectangle(9, 18, 104, 56), result);
    }

    [Fact]
    public void Inflate_ZeroPadding_ReturnsOriginalRectangle()
    {
        var rectangle = new Rectangle(10, 20, 100, 50);

        var result = rectangle.Inflate(Padding.Empty);

        Assert.Equal(rectangle, result);
    }

    [Fact]
    public void Inflate_NegativePadding_ContractsRectangle()
    {
        var rectangle = new Rectangle(10, 20, 100, 50);
        var padding = new Padding(-1, -2, -3, -4);

        var result = rectangle.Inflate(padding);

        Assert.Equal(new Rectangle(11, 22, 96, 44), result);
    }

    #endregion

    #region Deflate

    [Fact]
    public void Deflate_AsymmetricPadding_ContractsRectangleCorrectly()
    {
        var rectangle = new Rectangle(10, 20, 100, 50);
        var padding = new Padding(1, 2, 3, 4);

        var result = rectangle.Deflate(padding);

        Assert.Equal(new Rectangle(11, 22, 96, 44), result);
    }

    [Fact]
    public void Deflate_ZeroPadding_ReturnsOriginalRectangle()
    {
        var rectangle = new Rectangle(10, 20, 100, 50);

        var result = rectangle.Deflate(Padding.Empty);

        Assert.Equal(rectangle, result);
    }

    [Fact]
    public void Deflate_NegativePadding_ExpandsRectangle()
    {
        var rectangle = new Rectangle(10, 20, 100, 50);
        var padding = new Padding(-1, -2, -3, -4);

        var result = rectangle.Deflate(padding);

        Assert.Equal(new Rectangle(9, 18, 104, 56), result);
    }

    [Fact]
    public void Deflate_ExcessivePadding_PreservesNegativeDimensions()
    {
        var rectangle = new Rectangle(10, 20, 10, 10);
        var padding = new Padding(6, 7, 8, 9);

        var result = rectangle.Deflate(padding);

        Assert.Equal(new Rectangle(16, 27, -4, -6), result);
    }

    #endregion

    #region Center

    [Fact]
    public void Center_ReturnsCenterPoint()
    {
        var rectangle = new Rectangle(10, 20, 100, 50);

        Assert.Equal(new Point(60, 45), rectangle.Center());
    }

    [Fact]
    public void CenterX_ReturnsCenterCoordinateForOddWidth()
    {
        var rectangle = new Rectangle(-4, 20, 5, 50);

        Assert.Equal(-2, rectangle.CenterX());
    }

    [Fact]
    public void CenterY_ReturnsCenterCoordinateForOddHeight()
    {
        var rectangle = new Rectangle(10, -4, 100, 5);

        Assert.Equal(-2, rectangle.CenterY());
    }

    [Fact]
    public void Center_ThrowsWhenCenterCoordinateOverflows()
    {
        var rectangle = new Rectangle(Int32.MaxValue, 0, 2, 1);

        _ = Assert.Throws<OverflowException>(() => rectangle.CenterX());
    }

    #endregion

    #region Normalize

    [Fact]
    public void Normalize_WithPositiveDimensions_ReturnsOriginalRectangle()
    {
        var rectangle = new Rectangle(10, 20, 30, 40);

        Assert.Equal(rectangle, rectangle.Normalize());
    }

    [Fact]
    public void Normalize_WithNegativeWidth_ShiftsLeftAndMakesWidthPositive()
    {
        var rectangle = new Rectangle(10, 20, -5, 8);

        Assert.Equal(new Rectangle(5, 20, 5, 8), rectangle.Normalize());
    }

    [Fact]
    public void Normalize_WithNegativeHeight_ShiftsUpAndMakesHeightPositive()
    {
        var rectangle = new Rectangle(10, 20, 5, -8);

        Assert.Equal(new Rectangle(10, 12, 5, 8), rectangle.Normalize());
    }

    [Fact]
    public void Normalize_WithBothDimensionsNegative_ShiftsOriginAndMakesDimensionsPositive()
    {
        var rectangle = new Rectangle(10, 20, -5, -8);

        Assert.Equal(new Rectangle(5, 12, 5, 8), rectangle.Normalize());
    }

    [Fact]
    public void Normalize_WithMinimumWidth_ThrowsWhenPositiveWidthCannotBeRepresented()
    {
        var rectangle = new Rectangle(0, 0, Int32.MinValue, 1);

        _ = Assert.Throws<OverflowException>(() => rectangle.Normalize());
    }

    #endregion

    #region Union

    [Fact]
    public void Union_SelectsGreatestInsetForEachSide()
    {
        var padding = new Padding(1, 5, 9, 3);
        var other = new Padding(4, 2, 6, 8);

        var result = padding.Union(other);

        Assert.Equal(new Padding(4, 5, 9, 8), result);
    }

    [Fact]
    public void Union_WithEmptyPadding_ReturnsOtherPadding()
    {
        var other = new Padding(1, 2, 3, 4);

        var result = Padding.Empty.Union(other);

        Assert.Equal(other, result);
    }

    [Fact]
    public void Union_IsCommutative()
    {
        var padding = new Padding(1, 5, 9, 3);
        var other = new Padding(4, 2, 6, 8);

        Assert.Equal(padding.Union(other), other.Union(padding));
    }

    #endregion

    #region Intersect

    [Fact]
    public void Intersect_SelectsSmallestInsetForEachSide()
    {
        var padding = new Padding(1, 5, 9, 3);
        var other = new Padding(4, 2, 6, 8);

        var result = padding.Intersect(other);

        Assert.Equal(new Padding(1, 2, 6, 3), result);
    }

    [Fact]
    public void Intersect_WithEmptyPadding_ReturnsEmptyPadding()
    {
        var padding = new Padding(1, 2, 3, 4);

        var result = padding.Intersect(Padding.Empty);

        Assert.Equal(Padding.Empty, result);
    }

    [Fact]
    public void Intersect_IsCommutative()
    {
        var padding = new Padding(1, 5, 9, 3);
        var other = new Padding(4, 2, 6, 8);

        Assert.Equal(padding.Intersect(other), other.Intersect(padding));
    }

    #endregion

    #region RightToLeftSwap

    [Theory]
    [InlineData(AnchorStyles.Left, AnchorStyles.Right)]
    [InlineData(AnchorStyles.Right, AnchorStyles.Left)]
    [InlineData(AnchorStyles.Top | AnchorStyles.Left,
        AnchorStyles.Top | AnchorStyles.Right)]
    [InlineData(
        AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left |
            AnchorStyles.Right,
        AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left |
            AnchorStyles.Right)]
    public void RightToLeftSwap_ExchangesHorizontalAnchors(
        AnchorStyles anchor,
        AnchorStyles expected)
    {
        Assert.Equal(expected, anchor.RightToLeftSwap());
    }

    #endregion

    #region ContainsInclusive

    [Fact]
    public void ContainsInclusive_PointInsideRectangle_ReturnsTrue()
    {
        var rectangle = new Rectangle(10, 20, 100, 50);
        var point = new Point(50, 40);

        Assert.True(rectangle.ContainsInclusive(point));
    }

    [Theory]
    [InlineData(10, 20)]   // Top-left
    [InlineData(110, 20)]  // Top-right
    [InlineData(10, 70)]   // Bottom-left
    [InlineData(110, 70)]  // Bottom-right
    public void ContainsInclusive_PointOnBoundary_ReturnsTrue(
        int x, int y)
    {
        var rectangle = new Rectangle(10, 20, 100, 50);

        Assert.True(rectangle.ContainsInclusive(new Point(x, y)));
    }

    [Theory]
    [InlineData(9, 20)]    // Left
    [InlineData(111, 20)]  // Right
    [InlineData(10, 19)]   // Top
    [InlineData(10, 71)]   // Bottom
    public void ContainsInclusive_PointOutsideRectangle_ReturnsFalse(
        int x, int y)
    {
        var rectangle = new Rectangle(10, 20, 100, 50);

        Assert.False(rectangle.ContainsInclusive(new Point(x, y)));
    }

    [Fact]
    public void ContainsInclusive_ZeroSizedRectangle_ContainsOrigin()
    {
        var rectangle = new Rectangle(10, 20, 0, 0);

        Assert.True(rectangle.ContainsInclusive(new Point(10, 20)));
    }

    [Fact]
    public void ContainsInclusive_NegativeWidth_ReturnsFalse()
    {
        var rectangle = new Rectangle(10, 20, -10, 50);

        Assert.False(rectangle.ContainsInclusive(new Point(10, 20)));
    }

    [Fact]
    public void ContainsInclusive_NegativeHeight_ReturnsFalse()
    {
        var rectangle = new Rectangle(10, 20, 100, -10);

        Assert.False(rectangle.ContainsInclusive(new Point(10, 20)));
    }

    [Fact]
    public void ContainsInclusive_ExtremeCoordinates_DoesNotOverflow()
    {
        var rectangle = new Rectangle(Int32.MinValue, 0, 10, 10);

        Assert.False(
            rectangle.ContainsInclusive(new Point(Int32.MaxValue, 0)));
    }

    #endregion

    #region Inflate (Size)

    [Fact]
    public void Inflate_AsymmetricPadding_ExpandsSizeCorrectly()
    {
        var size = new Size(100, 50);
        var padding = new Padding(1, 2, 3, 4);

        var result = size.Inflate(padding);

        Assert.Equal(new Size(104, 56), result);
    }

    [Fact]
    public void Inflate_ZeroPadding_ReturnsOriginalSize()
    {
        var size = new Size(100, 50);

        var result = size.Inflate(Padding.Empty);

        Assert.Equal(size, result);
    }

    [Fact]
    public void Inflate_NegativePadding_ContractsSize()
    {
        var size = new Size(100, 50);
        var padding = new Padding(-1, -2, -3, -4);

        var result = size.Inflate(padding);

        Assert.Equal(new Size(96, 44), result);
    }

    #endregion

    #region Deflate (Size)

    [Fact]
    public void Deflate_AsymmetricPadding_ContractsSizeCorrectly()
    {
        var size = new Size(100, 50);
        var padding = new Padding(1, 2, 3, 4);

        var result = size.Deflate(padding);

        Assert.Equal(new Size(96, 44), result);
    }

    [Fact]
    public void Deflate_ZeroPadding_ReturnsOriginalSize()
    {
        var size = new Size(100, 50);

        var result = size.Deflate(Padding.Empty);

        Assert.Equal(size, result);
    }

    [Fact]
    public void Deflate_NegativePadding_ExpandsSize()
    {
        var size = new Size(100, 50);
        var padding = new Padding(-1, -2, -3, -4);

        var result = size.Deflate(padding);

        Assert.Equal(new Size(104, 56), result);
    }

    [Fact]
    public void DeflateSize_ExcessivePadding_PreservesNegativeDimensions()
    {
        var size = new Size(10, 10);
        var padding = new Padding(6, 7, 8, 9);

        var result = size.Deflate(padding);

        Assert.Equal(new Size(-4, -6), result);
    }

    #endregion

    #region GetPadding

    [Fact]
    public void GetPadding_AsymmetricRectangles_ReturnsCorrectPadding()
    {
        var outer = new Rectangle(10, 20, 100, 80);
        var inner = new Rectangle(15, 25, 80, 60);

        var result = outer.GetPadding(inner);

        Assert.Equal(new Padding(5, 5, 15, 15), result);
    }

    [Fact]
    public void GetPadding_IdenticalRectangles_ReturnsEmptyPadding()
    {
        var rectangle = new Rectangle(10, 20, 100, 80);

        var result = rectangle.GetPadding(rectangle);

        Assert.Equal(Padding.Empty, result);
    }

    #endregion

    #region RightToLeftSwap (AnchorStyles)

    [Fact]
    public void RightToLeftSwap_LeftAnchor_SwapsToRight()
    {
        var result = AnchorStyles.Left.RightToLeftSwap();

        Assert.Equal(AnchorStyles.Right, result);
    }

    [Fact]
    public void RightToLeftSwap_RightAnchor_SwapsToLeft()
    {
        var result = AnchorStyles.Right.RightToLeftSwap();

        Assert.Equal(AnchorStyles.Left, result);
    }

    [Fact]
    public void RightToLeftSwap_BothHorizontalAnchors_PreservesBoth()
    {
        var anchor = AnchorStyles.Left | AnchorStyles.Right;

        var result = anchor.RightToLeftSwap();

        Assert.Equal(anchor, result);
    }

    [Fact]
    public void RightToLeftSwap_NonHorizontalAnchors_PreservesValues()
    {
        var anchor = AnchorStyles.Top | AnchorStyles.Bottom;

        var result = anchor.RightToLeftSwap();

        Assert.Equal(anchor, result);
    }

    [Fact]
    public void RightToLeftSwap_CombinedAnchors_SwapsHorizontalValues()
    {
        var anchor = AnchorStyles.Top | AnchorStyles.Left;

        var result = anchor.RightToLeftSwap();

        Assert.Equal(AnchorStyles.Top | AnchorStyles.Right, result);
    }

    [Fact]
    public void RightToLeftSwap_AppliedTwice_ReturnsOriginalAnchor()
    {
        var anchor = AnchorStyles.Top |
            AnchorStyles.Bottom |
            AnchorStyles.Left;

        var result = anchor.RightToLeftSwap().RightToLeftSwap();

        Assert.Equal(anchor, result);
    }

    #endregion

    #region RightToLeftSwap (DockStyle)

    [Theory]
    [InlineData(DockStyle.None, DockStyle.None)]
    [InlineData(DockStyle.Left, DockStyle.Right)]
    [InlineData(DockStyle.Top, DockStyle.Top)]
    [InlineData(DockStyle.Right, DockStyle.Left)]
    [InlineData(DockStyle.Bottom, DockStyle.Bottom)]
    [InlineData(DockStyle.Fill, DockStyle.Fill)]
    public void RightToLeftSwap_ReturnsExpectedDock(DockStyle dock, DockStyle expected)
    {
        var result = dock.RightToLeftSwap();

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(DockStyle.None)]
    [InlineData(DockStyle.Left)]
    [InlineData(DockStyle.Top)]
    [InlineData(DockStyle.Right)]
    [InlineData(DockStyle.Bottom)]
    [InlineData(DockStyle.Fill)]
    public void RightToLeftSwap_AppliedTwice_ReturnsOriginalDock(DockStyle dock)
    {
        var result = dock.RightToLeftSwap().RightToLeftSwap();

        Assert.Equal(dock, result);
    }

    #endregion
}
