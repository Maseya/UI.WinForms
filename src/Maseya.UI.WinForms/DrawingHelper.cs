namespace Maseya.UI.WinForms;

using static Math;

public static class DrawingHelper
{
    public static Size AddSize(Size size1, Size size2)
    {
        return new Size(size1.Width + size2.Width, size1.Height + size2.Height);
    }

    public static Size SubtractSize(Size size1, Size size2)
    {
        return new Size(size1.Width - size2.Width, size1.Height - size2.Height);
    }

    public static Size MultiplySize(Size size1, Size size2)
    {
        return new Size(size1.Width * size2.Width, size1.Height * size2.Height);
    }

    public static Size DivideSize(Size size1, Size size2)
    {
        return new Size(size1.Width / size2.Width, size1.Height / size2.Height);
    }

    public static Size ModuloSize(Size size1, Size size2)
    {
        return new Size(size1.Width % size2.Width, size1.Height % size2.Height);
    }

    public static Size MinSize(Size size1, Size size2)
    {
        return new Size(Min(size1.Width, size2.Width), Min(size1.Height, size2.Height));
    }

    public static Size MaxSize(Size size1, Size size2)
    {
        return new Size(Max(size1.Width, size2.Width), Max(size1.Height, size2.Height));
    }

    public static Size ClampSize(Size size, Size min, Size max)
    {
        return new Size(
            Clamp(size.Width, min.Width, max.Width),
            Clamp(size.Height, min.Height, max.Height));
    }

    public static Size AbsSize(Size size)
    {
        return new Size(Abs(size.Width), Abs(size.Height));
    }

    public static Size NegateSize(Size size)
    {
        return new Size(-size.Width, -size.Height);
    }

    public static Point AddPoint(Point point1, Point point2)
    {
        return new Point(point1.X + point2.X, point1.Y + point2.Y);
    }

    public static Point SubtractPoint(Point point1, Point point2)
    {
        return new Point(point1.X - point2.X, point1.Y - point2.Y);
    }

    public static Point MultiplyPoint(Point point1, Point point2)
    {
        return new Point(point1.X * point2.X, point1.Y * point2.Y);
    }

    public static Point DividePoint(Point point1, Point point2)
    {
        return new Point(point1.X / point2.X, point1.Y / point2.Y);
    }

    public static Point ModuloPoint(Point point1, Point point2)
    {
        return new Point(point1.X % point2.X, point1.Y % point2.Y);
    }

    public static Point MinPoint(Point point1, Point point2)
    {
        return new Point(Min(point1.X, point2.X), Min(point1.Y, point2.Y));
    }

    public static Point MaxPoint(Point point1, Point point2)
    {
        return new Point(Max(point1.X, point2.X), Max(point1.Y, point2.Y));
    }

    public static Point ClampPoint(Point point, Point min, Point max)
    {
        return new Point(
            Clamp(point.X, min.X, max.X),
            Clamp(point.Y, min.Y, max.Y));
    }

    public static Point AbsPoint(Point point)
    {
        return new Point(Abs(point.X), Abs(point.Y));
    }

    public static Point NegatePoint(Point point)
    {
        return new Point(-point.X, -point.Y);
    }

    public static int GetIndex(Point point, int width)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);

        return point.X + (width * point.Y);
    }

    public static Point GetPointFromIndex(int index, int width)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);

        return new Point(index % width, index / width);
    }

    public static int GetCenteredPosition(int elementSize, int containerSize)
    {
        return (containerSize - elementSize) / 2;
    }

    public static Rectangle RectangleFromCenterAndSize(
        int centerX,
        int centerY,
        int width,
        int height)
    {
        return new Rectangle(
            centerX - (width / 2),
            centerY - (height / 2),
            width,
            height);
    }

    public static Rectangle RectangleFromCenterAndSize(Point center, Size size)
    {
        return RectangleFromCenterAndSize(
            center.X,
            center.Y,
            size.Width,
            size.Height);
    }

    public static int RightToLeftSwap(int x, Rectangle bounds)
    {
        return bounds.Right + bounds.Left - x;
    }

    public static Point RightToLeftSwap(Point point, Rectangle bounds)
    {
        return new Point(RightToLeftSwap(point.X, bounds), point.Y);
    }

    public static Rectangle RightToLeftSwap(
        Rectangle rectangle,
        Rectangle bounds)
    {
        return new Rectangle(
            RightToLeftSwap(rectangle.Right, bounds),
            rectangle.Y,
            rectangle.Width,
            rectangle.Height);
    }

    internal static void RightToLeftSwap(Control control, bool recursive = false)
    {
        control.Dock = control.Dock.RightToLeftSwap();

        foreach (Control child in control.Controls)
        {
            child.Bounds = RightToLeftSwap(child.Bounds, control.ClientRectangle);

            if (recursive)
            {
                RightToLeftSwap(child);
            }
            else
            {
                child.Dock = child.Dock.RightToLeftSwap();
            }
        }
    }
}
