// <copyright file="CheckerboardTextureHelper.cs" organization="Maseya">
//     Copyright (c) 2026 spel werdz rite (SWR).
//     Licensed under the Mozilla Public License 2.0.
//     See LICENSE in the project root for license information, or visit
//     https://www.mozilla.org/MPL/2.0/.
// </copyright>

namespace Maseya.UI.WinForms;

using System;
using System.ComponentModel;
using System.Drawing.Drawing2D;

using static System.Math;

/// <summary>
/// Provides a reusable checkerboard texture brush with configurable colors
/// and checker dimensions.
/// </summary>
/// <remarks>
/// The texture brush is generated lazily and cached until the checkerboard
/// configuration changes. The component owns the cached brush and disposes
/// it when the component is disposed or the brush is replaced.
///
/// This component is not thread-safe. Access it from the owning UI thread.
/// </remarks>
public class CheckerboardTextureHelper : Component
{
    private bool _disposed;

    private Color _color1 = SystemColors.ControlLightLight;
    private Color _color2 = SystemColors.ControlDark;
    private Size _checkerSize = new(4, 4);

    private TextureBrush? _checkerBrush = null;

    private bool _requiresUpdate = true;

    /// <summary>
    /// Initializes a new instance of the
    /// <see cref="CheckerboardTextureHelper"/> class.
    /// </summary>
    public CheckerboardTextureHelper()
    {
    }

    /// <summary>
    /// Initializes a new instance of the
    /// <see cref="CheckerboardTextureHelper"/> class and adds it to the
    /// specified container.
    /// </summary>
    /// <param name="container">
    /// The container that owns the component.
    /// </param>
    public CheckerboardTextureHelper(IContainer container)
    {
        container.Add(this);
    }

    /// <summary>
    /// Gets or sets the first color used by the checkerboard pattern.
    /// </summary>
    /// <value>
    /// The first checkerboard color. Defaults to
    /// <see cref="SystemColors.ControlLightLight"/>.
    /// </value>
    /// <remarks>
    /// Changing this property invalidates the cached texture and raises
    /// <see cref="CheckerTextureChanged"/>.
    /// </remarks>
    [Category("Texture")]
    [Description("The first checkerboard color.")]
    [DefaultValue(typeof(Color), "ControlLightLight")]
    public Color Color1
    {
        get
        {
            return _color1;
        }

        set
        {
            SetCheckerTexture(value, Color2, CheckerSize);
        }
    }

    /// <summary>
    /// Gets or sets the second color used by the checkerboard pattern.
    /// </summary>
    /// <value>
    /// The second checkerboard color. Defaults to
    /// <see cref="SystemColors.ControlDark"/>.
    /// </value>
    /// <remarks>
    /// Changing this property invalidates the cached texture and raises
    /// <see cref="CheckerTextureChanged"/>.
    /// </remarks>
    [Category("Texture")]
    [Description("The second checkerboard color.")]
    [DefaultValue(typeof(Color), "ControlDark")]
    public Color Color2
    {
        get
        {
            return _color2;
        }

        set
        {
            SetCheckerTexture(Color1, value, CheckerSize);
        }
    }

    /// <summary>
    /// Gets or sets the dimensions of each checkerboard cell.
    /// </summary>
    /// <value>
    /// The width and height, in physical pixels, of each checkerboard cell.
    /// Both dimensions are constrained to a minimum of one pixel.
    /// Defaults to 4 by 4 pixels.
    /// </value>
    /// <remarks>
    /// Changing this property invalidates the cached texture and raises
    /// <see cref="CheckerTextureChanged"/>.
    ///
    /// This property does not perform DPI scaling. Consumers that require
    /// DPI-scaled checkerboard cells must calculate the appropriate physical
    /// dimensions and update this property when the control's DPI changes.
    /// </remarks>
    [Category("Texture")]
    [Description("The rectangular size of each checker cell.")]
    [DefaultValue(typeof(Size), "4, 4")]
    public Size CheckerSize
    {
        get
        {
            return _checkerSize;
        }

        set
        {
            SetCheckerTexture(Color1, Color2, value);
        }
    }

    /// <summary>
    /// Gets the cached checkerboard texture brush, generating it if necessary.
    /// </summary>
    /// <value>
    /// The texture brush representing the current checkerboard configuration.
    /// </value>
    /// <exception cref="ObjectDisposedException">
    /// The component has been disposed.
    /// </exception>
    /// <remarks>
    /// The component owns the returned brush. Consumers must not dispose it,
    /// modify its properties or transform, or retain it beyond the drawing
    /// operation in which it is used.
    ///
    /// The brush is regenerated lazily when the checkerboard configuration
    /// changes. A previously returned brush may therefore be disposed when
    /// the configuration changes and the property is accessed again.
    /// </remarks>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TextureBrush CheckerBrush
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_requiresUpdate)
            {
                var newBrush = CreateCheckerBrush();
                _checkerBrush?.Dispose();
                _checkerBrush = newBrush;

                _requiresUpdate = false;
            }

            return _checkerBrush!;
        }
    }

    /// <summary>
    /// Occurs when the checkerboard configuration changes.
    /// </summary>
    /// <remarks>
    /// The cached texture is invalidated before this event is raised.
    /// The texture is regenerated lazily when <see cref="CheckerBrush"/>
    /// is next accessed.
    ///
    /// Consumers should handle this event to invalidate any controls that
    /// draw using the checkerboard texture.
    /// </remarks>
    [Category("Texture")]
    [Description("Occurs when the checkerboard texture changes.")]
    public event EventHandler? CheckerTextureChanged;

    /// <summary>
    /// Creates a checkerboard texture brush using the specified colors
    /// and cell dimensions.
    /// </summary>
    /// <param name="color1">The first checkerboard color.</param>
    /// <param name="color2">The second checkerboard color.</param>
    /// <param name="size">
    /// The width and height, in physical pixels, of each checkerboard cell.
    /// Dimensions smaller than one pixel are normalized to one pixel.
    /// </param>
    /// <returns>
    /// A new <see cref="TextureBrush"/> containing the checkerboard pattern.
    /// </returns>
    /// <remarks>
    /// The returned brush is owned by the caller and must be disposed when
    /// no longer needed.
    ///
    /// The brush tiles a bitmap containing a 2-by-2 arrangement of alternating
    /// checkerboard cells. This method does not perform DPI scaling.
    /// </remarks>
    public static TextureBrush CreateCheckerBrush(
        Color color1,
        Color color2,
        Size size)
    {
        size = new Size(Max(size.Width, 1), Max(size.Height, 1));

        using var bitmap = new Bitmap(size.Width * 2, size.Height * 2);
        using (var g = Graphics.FromImage(bitmap))
        {
            using var brush1 = new SolidBrush(color1);
            using var brush2 = new SolidBrush(color2);

            g.FillRectangle(
                brush: brush1,
                x: 0,
                y: 0,
                width: size.Width,
                height: size.Height);
            g.FillRectangle(
                brush: brush2,
                x: size.Width,
                y: 0,
                width: size.Width,
                height: size.Height);
            g.FillRectangle(
                brush: brush2,
                x: 0,
                y: size.Height,
                width: size.Width,
                height: size.Height);
            g.FillRectangle(
                brush: brush1,
                x: size.Width,
                y: size.Height,
                width: size.Width,
                height: size.Height);
        }

        return new TextureBrush(bitmap, WrapMode.Tile);
    }

    /// <summary>
    /// Creates a new checkerboard texture brush using the current configuration.
    /// </summary>
    /// <returns>
    /// A new <see cref="TextureBrush"/> containing the checkerboard pattern.
    /// </returns>
    /// <remarks>
    /// The returned brush is owned by the caller and must be disposed when
    /// no longer needed. Unlike <see cref="CheckerBrush"/>, this method
    /// creates a new brush on every call and does not cache it.
    /// </remarks>
    public TextureBrush CreateCheckerBrush()
    {
        return CreateCheckerBrush(Color1, Color2, CheckerSize);
    }

    /// <summary>
    /// Updates the checkerboard colors and cell dimensions.
    /// </summary>
    /// <param name="color1">The first checkerboard color.</param>
    /// <param name="color2">The second checkerboard color.</param>
    /// <param name="checkerSize">
    /// The width and height, in physical pixels, of each checkerboard cell.
    /// Dimensions smaller than one pixel are normalized to one pixel.
    /// </param>
    /// <remarks>
    /// If the specified configuration differs from the current configuration,
    /// the cached texture is invalidated and <see cref="CheckerTextureChanged"/>
    /// is raised.
    ///
    /// The texture is not regenerated immediately. It is regenerated lazily
    /// when <see cref="CheckerBrush"/> is next accessed.
    /// </remarks>
    public void SetCheckerTexture(Color color1, Color color2, Size checkerSize)
    {
        var newSize = new Size(Max(checkerSize.Width, 1), Max(checkerSize.Height, 1));
        if (color1 == _color1 && color2 == _color2 && newSize == _checkerSize)
        {
            return;
        }

        _color1 = color1;
        _color2 = color2;
        _checkerSize = newSize;

        _requiresUpdate = true;
        OnCheckerTextureChanged(EventArgs.Empty);
    }

    /// <summary>
    /// Raises the <see cref="CheckerTextureChanged"/> event.
    /// </summary>
    /// <param name="e">
    /// An <see cref="EventArgs"/> that contains the event data.
    /// </param>
    protected virtual void OnCheckerTextureChanged(EventArgs e)
    {
        CheckerTextureChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Releases the resources used by the component.
    /// </summary>
    /// <param name="disposing">
    /// <see langword="true"/> to release managed and unmanaged resources;
    /// <see langword="false"/> to release only unmanaged resources.
    /// </param>
    /// <remarks>
    /// Disposes the cached texture brush when disposing managed resources.
    /// After disposal, accessing <see cref="CheckerBrush"/> throws an
    /// <see cref="ObjectDisposedException"/>.
    /// </remarks>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _checkerBrush?.Dispose();
            _checkerBrush = null;
            _disposed = true;
        }

        base.Dispose(disposing);
    }
}
