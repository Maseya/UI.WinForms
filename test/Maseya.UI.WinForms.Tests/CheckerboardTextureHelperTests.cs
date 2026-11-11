// <copyright file="CheckerboardTextureHelperTests.cs" organization="Maseya">
//     Copyright (c) 2026 spel werdz rite (SWR).
//     Licensed under the Mozilla Public License 2.0.
//     See LICENSE in the project root for license information, or visit
//     https://www.mozilla.org/MPL/2.0/.
// </copyright>

namespace Maseya.UI.WinForms.Tests;

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

using Xunit;

public class CheckerboardTextureHelperTests
{
    [Fact]
    public void ContainerConstructor_AddsComponentToContainer()
    {
        using var container = new Container();
        var helper = new CheckerboardTextureHelper(container);

        _ = helper.CheckerBrush;

        container.Dispose();

        _ = Assert.Throws<ObjectDisposedException>(
            () => _ = helper.CheckerBrush);
    }

    [Fact]
    public void Color1_SetValue_UpdatesConfigurationAndRaisesEvent()
    {
        using var helper = new CheckerboardTextureHelper();
        var eventCount = 0;

        helper.CheckerTextureChanged += (_, _) => eventCount++;

        helper.Color1 = Color.Red;

        Assert.Equal(Color.Red, helper.Color1);
        Assert.Equal(1, eventCount);
    }

    [Fact]
    public void Color2_SetValue_UpdatesConfigurationAndRaisesEvent()
    {
        using var helper = new CheckerboardTextureHelper();
        var eventCount = 0;

        helper.CheckerTextureChanged += (_, _) => eventCount++;

        helper.Color2 = Color.Blue;

        Assert.Equal(Color.Blue, helper.Color2);
        Assert.Equal(1, eventCount);
    }

    [Fact]
    public void CheckerSize_SetValue_UpdatesConfigurationAndRaisesEvent()
    {
        using var helper = new CheckerboardTextureHelper();
        var eventCount = 0;
        var size = new Size(8, 6);

        helper.CheckerTextureChanged += (_, _) => eventCount++;

        helper.CheckerSize = size;

        Assert.Equal(size, helper.CheckerSize);
        Assert.Equal(1, eventCount);
    }

    [Fact]
    public void SetCheckerTexture_UpdatesAllConfigurationAndRaisesOneEvent()
    {
        using var helper = new CheckerboardTextureHelper();
        var eventCount = 0;
        var size = new Size(8, 6);

        helper.CheckerTextureChanged += (_, _) => eventCount++;

        helper.SetCheckerTexture(Color.Red, Color.Blue, size);

        Assert.Equal(Color.Red, helper.Color1);
        Assert.Equal(Color.Blue, helper.Color2);
        Assert.Equal(size, helper.CheckerSize);
        Assert.Equal(1, eventCount);
    }

    [Fact]
    public void SetCheckerTexture_UnchangedConfiguration_DoesNotRaiseEvent()
    {
        using var helper = new CheckerboardTextureHelper();
        var eventCount = 0;

        helper.CheckerTextureChanged += (_, _) => eventCount++;

        helper.SetCheckerTexture(
            helper.Color1,
            helper.Color2,
            helper.CheckerSize);

        Assert.Equal(0, eventCount);
    }

    [Theory]
    [InlineData(0, 0, 1, 1)]
    [InlineData(-2, 3, 1, 3)]
    [InlineData(4, -5, 4, 1)]
    public void SetCheckerTexture_NormalizesCheckerSize(
        int width,
        int height,
        int expectedWidth,
        int expectedHeight)
    {
        using var helper = new CheckerboardTextureHelper();

        helper.SetCheckerTexture(
            helper.Color1,
            helper.Color2,
            new Size(width, height));

        Assert.Equal(
            new Size(expectedWidth, expectedHeight),
            helper.CheckerSize);
    }

    [Fact]
    public void CheckerBrush_RepeatedAccess_ReturnsCachedBrush()
    {
        using var helper = new CheckerboardTextureHelper();

        var first = helper.CheckerBrush;
        var second = helper.CheckerBrush;

        Assert.Same(first, second);
    }

    [Fact]
    public void CheckerBrush_AfterConfigurationChange_RegeneratesBrush()
    {
        using var helper = new CheckerboardTextureHelper();

        var original = helper.CheckerBrush;

        helper.Color1 = Color.Red;

        var replacement = helper.CheckerBrush;

        Assert.NotSame(original, replacement);
        Assert.Same(replacement, helper.CheckerBrush);
    }

    [Fact]
    public void CreateCheckerBrush_Static_ProducesExpectedPattern()
    {
        using var brush = CheckerboardTextureHelper.CreateCheckerBrush(
            Color.Red,
            Color.Blue,
            new Size(2, 2));

        using var bitmap = RenderBrush(brush, 8, 8);

        AssertPixel(bitmap, 0, 0, Color.Red);
        AssertPixel(bitmap, 1, 1, Color.Red);
        AssertPixel(bitmap, 2, 0, Color.Blue);
        AssertPixel(bitmap, 0, 2, Color.Blue);
        AssertPixel(bitmap, 2, 2, Color.Red);

        // Verify that the pattern repeats beyond the first tile.
        AssertPixel(bitmap, 4, 0, Color.Red);
        AssertPixel(bitmap, 6, 0, Color.Blue);
        AssertPixel(bitmap, 0, 4, Color.Red);
        AssertPixel(bitmap, 0, 6, Color.Blue);
    }

    [Fact]
    public void CreateCheckerBrush_Static_NormalizesCheckerSize()
    {
        using var brush = CheckerboardTextureHelper.CreateCheckerBrush(
            Color.Red,
            Color.Blue,
            new Size(0, -1));

        using var bitmap = RenderBrush(brush, 2, 2);

        AssertPixel(bitmap, 0, 0, Color.Red);
        AssertPixel(bitmap, 1, 0, Color.Blue);
        AssertPixel(bitmap, 0, 1, Color.Blue);
        AssertPixel(bitmap, 1, 1, Color.Red);
    }

    [Fact]
    public void CreateCheckerBrush_Instance_UsesCurrentConfiguration()
    {
        using var helper = new CheckerboardTextureHelper();

        helper.SetCheckerTexture(
            Color.Red,
            Color.Blue,
            new Size(2, 2));

        using var brush = helper.CreateCheckerBrush();
        using var bitmap = RenderBrush(brush, 4, 4);

        AssertPixel(bitmap, 0, 0, Color.Red);
        AssertPixel(bitmap, 2, 0, Color.Blue);
        AssertPixel(bitmap, 0, 2, Color.Blue);
        AssertPixel(bitmap, 2, 2, Color.Red);
    }

    [Fact]
    public void CreateCheckerBrush_Instance_ReturnsIndependentBrushes()
    {
        using var helper = new CheckerboardTextureHelper();

        using var first = helper.CreateCheckerBrush();
        using var second = helper.CreateCheckerBrush();

        Assert.NotSame(first, second);
    }

    [Fact]
    public void Dispose_WithoutCachedBrush_DoesNotThrow()
    {
        var helper = new CheckerboardTextureHelper();

        helper.Dispose();

        _ = Assert.Throws<ObjectDisposedException>(
            () => _ = helper.CheckerBrush);
    }

    [Fact]
    public void Dispose_WithCachedBrush_DisposesComponent()
    {
        var helper = new CheckerboardTextureHelper();
        _ = helper.CheckerBrush;

        helper.Dispose();

        _ = Assert.Throws<ObjectDisposedException>(
            () => _ = helper.CheckerBrush);
    }

    [Fact]
    public void Dispose_CanBeCalledMultipleTimes()
    {
        var helper = new CheckerboardTextureHelper();

        helper.Dispose();
        helper.Dispose();

        _ = Assert.Throws<ObjectDisposedException>(
            () => _ = helper.CheckerBrush);
    }

    private static Bitmap RenderBrush(
        TextureBrush brush,
        int width,
        int height)
    {
        var bitmap = new Bitmap(width, height);

        using var graphics = Graphics.FromImage(bitmap);
        graphics.FillRectangle(brush, 0, 0, width, height);

        return bitmap;
    }

    private static void AssertPixel(
        Bitmap bitmap,
        int x,
        int y,
        Color expected)
    {
        Assert.Equal(expected.ToArgb(), bitmap.GetPixel(x, y).ToArgb());
    }
}
