// <copyright file="ExtensionMethods.cs" organization="Maseya">
//     Copyright (c) 2026 spel werdz rite (SWR).
//     Licensed under the Mozilla Public License 2.0.
//     See LICENSE in the project root for license information, or visit
//     https://www.mozilla.org/MPL/2.0/.
// </copyright>

namespace Maseya.UI.WinForms;

using static System.Math;

/// <summary>
/// Provides general-purpose extension methods.
/// </summary>
public static class ExtensionMethods
{
    /// <summary>
    /// Expands a size by the specified padding.
    /// </summary>
    /// <param name="size">
    /// The size to expand.
    /// </param>
    /// <param name="padding">
    /// The padding by which to expand the size.
    /// </param>
    /// <returns>
    /// A new size expanded by the specified padding.
    /// </returns>
    public static Size Inflate(this Size size, Padding padding)
    {
        return new Size(
            size.Width + padding.Horizontal,
            size.Height + padding.Vertical);
    }

    /// <summary>
    /// Contracts a size by the specified padding.
    /// </summary>
    /// <param name="size">
    /// The size to contract.
    /// </param>
    /// <param name="padding">
    /// The padding by which to contract the size.
    /// </param>
    /// <returns>
    /// A new size contracted by the specified padding.
    /// </returns>
    public static Size Deflate(this Size size, Padding padding)
    {
        return new Size(
            size.Width - padding.Horizontal,
            size.Height - padding.Vertical);
    }

    /// <summary>
    /// Expands a rectangle by the specified padding.
    /// </summary>
    /// <param name="r">
    /// The rectangle to expand.
    /// </param>
    /// <param name="padding">
    /// The padding by which to expand the rectangle.
    /// </param>
    /// <returns>
    /// A new rectangle expanded outward by the specified padding.
    /// </returns>
    public static Rectangle Inflate(this Rectangle r, Padding padding)
    {
        return new Rectangle(
            r.X - padding.Left,
            r.Y - padding.Top,
            r.Width + padding.Horizontal,
            r.Height + padding.Vertical);
    }

    /// <summary>
    /// Contracts a rectangle by the specified padding.
    /// </summary>
    /// <param name="r">
    /// The rectangle to contract.
    /// </param>
    /// <param name="padding">
    /// The padding by which to contract the rectangle.
    /// </param>
    /// <returns>
    /// A new rectangle contracted inward by the specified padding.
    /// </returns>
    public static Rectangle Deflate(this Rectangle r, Padding padding)
    {
        return new Rectangle(
            r.X + padding.Left,
            r.Y + padding.Top,
            r.Width - padding.Horizontal,
            r.Height - padding.Vertical);
    }

    /// <summary>
    /// Gets the center point of a rectangle using integer coordinates.
    /// </summary>
    /// <param name="rectangle">
    /// The rectangle whose center to get.
    /// </param>
    /// <returns>
    /// The center point of the rectangle.
    /// </returns>
    public static Point Center(this Rectangle rectangle)
    {
        return new Point(rectangle.CenterX(), rectangle.CenterY());
    }

    /// <summary>
    /// Gets the horizontal center coordinate of a rectangle.
    /// </summary>
    /// <param name="rectangle">
    /// The rectangle whose center to get.
    /// </param>
    /// <returns>
    /// The horizontal center coordinate.
    /// </returns>
    public static int CenterX(this Rectangle rectangle)
    {
        return checked(rectangle.X + (rectangle.Width / 2));
    }

    /// <summary>
    /// Gets the vertical center coordinate of a rectangle.
    /// </summary>
    /// <param name="rectangle">
    /// The rectangle whose center to get.
    /// </param>
    /// <returns>
    /// The vertical center coordinate.
    /// </returns>
    public static int CenterY(this Rectangle rectangle)
    {
        return checked(rectangle.Y + (rectangle.Height / 2));
    }

    /// <summary>
    /// Converts a rectangle with negative dimensions to one with
    /// nonnegative dimensions while preserving its bounds.
    /// </summary>
    /// <param name="rectangle">
    /// The rectangle to normalize.
    /// </param>
    /// <returns>
    /// A rectangle with nonnegative dimensions.
    /// </returns>
    /// <exception cref="OverflowException">
    /// The normalized location or dimensions cannot be represented.
    /// </exception>
    public static Rectangle Normalize(this Rectangle rectangle)
    {
        var x = rectangle.X;
        var y = rectangle.Y;
        var width = rectangle.Width;
        var height = rectangle.Height;

        if (width < 0)
        {
            x = checked(x + width);
            width = checked(-width);
        }

        if (height < 0)
        {
            y = checked(y + height);
            height = checked(-height);
        }

        return new Rectangle(x, y, width, height);
    }

    /// <summary>
    /// Combines two padding values by selecting the greatest inset
    /// for each side.
    /// </summary>
    /// <param name="padding">
    /// The first padding value.
    /// </param>
    /// <param name="other">
    /// The second padding value.
    /// </param>
    /// <returns>
    /// A padding value containing the greatest inset from each
    /// corresponding side of the specified padding values.
    /// </returns>
    public static Padding Union(this Padding padding, Padding other)
    {
        return new Padding(
            Max(padding.Left, other.Left),
            Max(padding.Top, other.Top),
            Max(padding.Right, other.Right),
            Max(padding.Bottom, other.Bottom));
    }

    /// <summary>
    /// Combines two padding values by selecting the smallest inset
    /// for each side.
    /// </summary>
    /// <param name="padding">
    /// The first padding value.
    /// </param>
    /// <param name="other">
    /// The second padding value.
    /// </param>
    /// <returns>
    /// A padding value containing the smallest inset from each
    /// corresponding side of the specified padding values.
    /// </returns>
    public static Padding Intersect(this Padding padding, Padding other)
    {
        return new Padding(
            Min(padding.Left, other.Left),
            Min(padding.Top, other.Top),
            Min(padding.Right, other.Right),
            Min(padding.Bottom, other.Bottom));
    }

    /// <summary>
    /// Calculates the padding between an outer rectangle and
    /// an inner rectangle.
    /// </summary>
    /// <param name="outer">
    /// The outer rectangle.
    /// </param>
    /// <param name="inner">
    /// The inner rectangle.
    /// </param>
    /// <returns>
    /// A new padding representing the differences between the
    /// corresponding edges of the outer and inner rectangles.
    /// </returns>
    public static Padding GetPadding(this Rectangle outer, Rectangle inner)
    {
        return new Padding(
            inner.Left - outer.Left,
            inner.Top - outer.Top,
            outer.Right - inner.Right,
            outer.Bottom - inner.Bottom);
    }

    /// <summary>
    /// Determines whether a point is contained within a rectangle,
    /// including its right and bottom edges.
    /// </summary>
    /// <param name="rectangle">
    /// The rectangle to test.
    /// </param>
    /// <param name="point">
    /// The point to test.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the point is within or on the boundary
    /// of the rectangle; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool ContainsInclusive(this Rectangle rectangle, Point point)
    {
        return rectangle.Left <= point.X && point.X <= rectangle.Right &&
            rectangle.Top <= point.Y && point.Y <= rectangle.Bottom;
    }

    /// <summary>
    /// Swaps the left and right anchor styles.
    /// </summary>
    /// <param name="anchor">
    /// The anchor styles to swap.
    /// </param>
    /// <returns>
    /// The anchor styles with the left and right values exchanged.
    /// </returns>
    public static AnchorStyles RightToLeftSwap(this AnchorStyles anchor)
    {
        var left = (anchor & AnchorStyles.Left) != 0;
        var right = (anchor & AnchorStyles.Right) != 0;

        anchor &= ~(AnchorStyles.Left | AnchorStyles.Right);

        if (left)
        {
            anchor |= AnchorStyles.Right;
        }

        if (right)
        {
            anchor |= AnchorStyles.Left;
        }

        return anchor;
    }

    /// <summary>
    /// Swaps the left and right dock styles.
    /// </summary>
    /// <param name="dock">
    /// The dock style to swap.
    /// </param>
    /// <returns>
    /// The dock style with the left and right values exchanged.
    /// </returns>
    public static DockStyle RightToLeftSwap(this DockStyle dock)
    {
        return dock switch
        {
            DockStyle.Left => DockStyle.Right,
            DockStyle.Right => DockStyle.Left,
            _ => dock,
        };
    }
}
