using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Security.Permissions;
using Unity;

namespace System.Drawing;

/// <summary>Encapsulates a GDI+ drawing surface. This class cannot be inherited.</summary>
public sealed class Graphics : MarshalByRefObject, IDeviceContext, IDisposable
{
	/// <summary>Provides a callback method for deciding when the <see cref="Overload:System.Drawing.Graphics.DrawImage" /> method should prematurely cancel execution and stop drawing an image.</summary>
	/// <param name="callbackdata">Internal pointer that specifies data for the callback method. This parameter is not passed by all <see cref="Overload:System.Drawing.Graphics.DrawImage" /> overloads. You can test for its absence by checking for the value <see cref="F:System.IntPtr.Zero" />.</param>
	/// <returns>This method returns <see langword="true" /> if it decides that the <see cref="Overload:System.Drawing.Graphics.DrawImage" /> method should prematurely stop execution. Otherwise it returns <see langword="false" /> to indicate that the <see cref="Overload:System.Drawing.Graphics.DrawImage" /> method should continue execution.</returns>
	public delegate bool DrawImageAbort(IntPtr callbackdata);

	/// <summary>Provides a callback method for the <see cref="Overload:System.Drawing.Graphics.EnumerateMetafile" /> method.</summary>
	/// <param name="recordType">Member of the <see cref="T:System.Drawing.Imaging.EmfPlusRecordType" /> enumeration that specifies the type of metafile record.</param>
	/// <param name="flags">Set of flags that specify attributes of the record.</param>
	/// <param name="dataSize">Number of bytes in the record data.</param>
	/// <param name="data">Pointer to a buffer that contains the record data.</param>
	/// <param name="callbackData">Not used.</param>
	/// <returns>Return <see langword="true" /> if you want to continue enumerating records; otherwise, <see langword="false" />.</returns>
	public delegate bool EnumerateMetafileProc(EmfPlusRecordType recordType, int flags, int dataSize, IntPtr data, PlayRecordCallback callbackData);

	/// <summary>Gets or sets a <see cref="T:System.Drawing.Region" /> that limits the drawing region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>A <see cref="T:System.Drawing.Region" /> that limits the portion of this <see cref="T:System.Drawing.Graphics" /> that is currently available for drawing.</returns>
	public Region Clip
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets a <see cref="T:System.Drawing.RectangleF" /> structure that bounds the clipping region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>A <see cref="T:System.Drawing.RectangleF" /> structure that represents a bounding rectangle for the clipping region of this <see cref="T:System.Drawing.Graphics" />.</returns>
	public RectangleF ClipBounds
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(RectangleF);
		}
	}

	/// <summary>Gets a value that specifies how composited images are drawn to this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>This property specifies a member of the <see cref="T:System.Drawing.Drawing2D.CompositingMode" /> enumeration. The default is <see cref="F:System.Drawing.Drawing2D.CompositingMode.SourceOver" />.</returns>
	public CompositingMode CompositingMode
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(CompositingMode);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the rendering quality of composited images drawn to this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>This property specifies a member of the <see cref="T:System.Drawing.Drawing2D.CompositingQuality" /> enumeration. The default is <see cref="F:System.Drawing.Drawing2D.CompositingQuality.Default" />.</returns>
	public CompositingQuality CompositingQuality
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(CompositingQuality);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the horizontal resolution of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>The value, in dots per inch, for the horizontal resolution supported by this <see cref="T:System.Drawing.Graphics" />.</returns>
	public float DpiX
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(float);
		}
	}

	/// <summary>Gets the vertical resolution of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>The value, in dots per inch, for the vertical resolution supported by this <see cref="T:System.Drawing.Graphics" />.</returns>
	public float DpiY
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(float);
		}
	}

	/// <summary>Gets or sets the interpolation mode associated with this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>One of the <see cref="T:System.Drawing.Drawing2D.InterpolationMode" /> values.</returns>
	public InterpolationMode InterpolationMode
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(InterpolationMode);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets a value indicating whether the clipping region of this <see cref="T:System.Drawing.Graphics" /> is empty.</summary>
	/// <returns>
	///   <see langword="true" /> if the clipping region of this <see cref="T:System.Drawing.Graphics" /> is empty; otherwise, <see langword="false" />.</returns>
	public bool IsClipEmpty
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value indicating whether the visible clipping region of this <see cref="T:System.Drawing.Graphics" /> is empty.</summary>
	/// <returns>
	///   <see langword="true" /> if the visible portion of the clipping region of this <see cref="T:System.Drawing.Graphics" /> is empty; otherwise, <see langword="false" />.</returns>
	public bool IsVisibleClipEmpty
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets or sets the scaling between world units and page units for this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>This property specifies a value for the scaling between world units and page units for this <see cref="T:System.Drawing.Graphics" />.</returns>
	public float PageScale
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(float);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the unit of measure used for page coordinates in this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>One of the <see cref="T:System.Drawing.GraphicsUnit" /> values other than <see cref="F:System.Drawing.GraphicsUnit.World" />.</returns>
	/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">
	///   <see cref="P:System.Drawing.Graphics.PageUnit" /> is set to <see cref="F:System.Drawing.GraphicsUnit.World" />, which is not a physical unit.</exception>
	public GraphicsUnit PageUnit
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(GraphicsUnit);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value specifying how pixels are offset during rendering of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>This property specifies a member of the <see cref="T:System.Drawing.Drawing2D.PixelOffsetMode" /> enumeration</returns>
	public PixelOffsetMode PixelOffsetMode
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PixelOffsetMode);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the rendering origin of this <see cref="T:System.Drawing.Graphics" /> for dithering and for hatch brushes.</summary>
	/// <returns>A <see cref="T:System.Drawing.Point" /> structure that represents the dither origin for 8-bits-per-pixel and 16-bits-per-pixel dithering and is also used to set the origin for hatch brushes.</returns>
	public Point RenderingOrigin
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Point);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the rendering quality for this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>One of the <see cref="T:System.Drawing.Drawing2D.SmoothingMode" /> values.</returns>
	public SmoothingMode SmoothingMode
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(SmoothingMode);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the gamma correction value for rendering text.</summary>
	/// <returns>The gamma correction value used for rendering antialiased and ClearType text.</returns>
	public int TextContrast
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the rendering mode for text associated with this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>One of the <see cref="T:System.Drawing.Text.TextRenderingHint" /> values.</returns>
	public TextRenderingHint TextRenderingHint
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(TextRenderingHint);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a copy of the geometric world transformation for this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>A copy of the <see cref="T:System.Drawing.Drawing2D.Matrix" /> that represents the geometric world transformation for this <see cref="T:System.Drawing.Graphics" />.</returns>
	public Matrix Transform
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the bounding rectangle of the visible clipping region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>A <see cref="T:System.Drawing.RectangleF" /> structure that represents a bounding rectangle for the visible clipping region of this <see cref="T:System.Drawing.Graphics" />.</returns>
	public RectangleF VisibleClipBounds
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(RectangleF);
		}
	}

	internal Graphics()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a comment to the current <see cref="T:System.Drawing.Imaging.Metafile" />.</summary>
	/// <param name="data">Array of bytes that contains the comment.</param>
	public void AddMetafileComment(byte[] data)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Saves a graphics container with the current state of this <see cref="T:System.Drawing.Graphics" /> and opens and uses a new graphics container.</summary>
	/// <returns>This method returns a <see cref="T:System.Drawing.Drawing2D.GraphicsContainer" /> that represents the state of this <see cref="T:System.Drawing.Graphics" /> at the time of the method call.</returns>
	public GraphicsContainer BeginContainer()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Saves a graphics container with the current state of this <see cref="T:System.Drawing.Graphics" /> and opens and uses a new graphics container with the specified scale transformation.</summary>
	/// <param name="dstrect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that, together with the <paramref name="srcrect" /> parameter, specifies a scale transformation for the container.</param>
	/// <param name="srcrect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that, together with the <paramref name="dstrect" /> parameter, specifies a scale transformation for the container.</param>
	/// <param name="unit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure for the container.</param>
	/// <returns>This method returns a <see cref="T:System.Drawing.Drawing2D.GraphicsContainer" /> that represents the state of this <see cref="T:System.Drawing.Graphics" /> at the time of the method call.</returns>
	public GraphicsContainer BeginContainer(Rectangle dstrect, Rectangle srcrect, GraphicsUnit unit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Saves a graphics container with the current state of this <see cref="T:System.Drawing.Graphics" /> and opens and uses a new graphics container with the specified scale transformation.</summary>
	/// <param name="dstrect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that, together with the <paramref name="srcrect" /> parameter, specifies a scale transformation for the new graphics container.</param>
	/// <param name="srcrect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that, together with the <paramref name="dstrect" /> parameter, specifies a scale transformation for the new graphics container.</param>
	/// <param name="unit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure for the container.</param>
	/// <returns>This method returns a <see cref="T:System.Drawing.Drawing2D.GraphicsContainer" /> that represents the state of this <see cref="T:System.Drawing.Graphics" /> at the time of the method call.</returns>
	public GraphicsContainer BeginContainer(RectangleF dstrect, RectangleF srcrect, GraphicsUnit unit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Clears the entire drawing surface and fills it with the specified background color.</summary>
	/// <param name="color">
	///   <see cref="T:System.Drawing.Color" /> structure that represents the background color of the drawing surface.</param>
	public void Clear(Color color)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Performs a bit-block transfer of color data, corresponding to a rectangle of pixels, from the screen to the drawing surface of the <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="upperLeftSource">The point at the upper-left corner of the source rectangle.</param>
	/// <param name="upperLeftDestination">The point at the upper-left corner of the destination rectangle.</param>
	/// <param name="blockRegionSize">The size of the area to be transferred.</param>
	/// <exception cref="T:System.ComponentModel.Win32Exception">The operation failed.</exception>
	public void CopyFromScreen(Point upperLeftSource, Point upperLeftDestination, Size blockRegionSize)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Performs a bit-block transfer of color data, corresponding to a rectangle of pixels, from the screen to the drawing surface of the <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="upperLeftSource">The point at the upper-left corner of the source rectangle.</param>
	/// <param name="upperLeftDestination">The point at the upper-left corner of the destination rectangle.</param>
	/// <param name="blockRegionSize">The size of the area to be transferred.</param>
	/// <param name="copyPixelOperation">One of the <see cref="T:System.Drawing.CopyPixelOperation" /> values.</param>
	/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">
	///   <paramref name="copyPixelOperation" /> is not a member of <see cref="T:System.Drawing.CopyPixelOperation" />.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">The operation failed.</exception>
	public void CopyFromScreen(Point upperLeftSource, Point upperLeftDestination, Size blockRegionSize, CopyPixelOperation copyPixelOperation)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Performs a bit-block transfer of the color data, corresponding to a rectangle of pixels, from the screen to the drawing surface of the <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="sourceX">The x-coordinate of the point at the upper-left corner of the source rectangle.</param>
	/// <param name="sourceY">The y-coordinate of the point at the upper-left corner of the source rectangle.</param>
	/// <param name="destinationX">The x-coordinate of the point at the upper-left corner of the destination rectangle.</param>
	/// <param name="destinationY">The y-coordinate of the point at the upper-left corner of the destination rectangle.</param>
	/// <param name="blockRegionSize">The size of the area to be transferred.</param>
	/// <exception cref="T:System.ComponentModel.Win32Exception">The operation failed.</exception>
	public void CopyFromScreen(int sourceX, int sourceY, int destinationX, int destinationY, Size blockRegionSize)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Performs a bit-block transfer of the color data, corresponding to a rectangle of pixels, from the screen to the drawing surface of the <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="sourceX">The x-coordinate of the point at the upper-left corner of the source rectangle.</param>
	/// <param name="sourceY">The y-coordinate of the point at the upper-left corner of the source rectangle</param>
	/// <param name="destinationX">The x-coordinate of the point at the upper-left corner of the destination rectangle.</param>
	/// <param name="destinationY">The y-coordinate of the point at the upper-left corner of the destination rectangle.</param>
	/// <param name="blockRegionSize">The size of the area to be transferred.</param>
	/// <param name="copyPixelOperation">One of the <see cref="T:System.Drawing.CopyPixelOperation" /> values.</param>
	/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">
	///   <paramref name="copyPixelOperation" /> is not a member of <see cref="T:System.Drawing.CopyPixelOperation" />.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">The operation failed.</exception>
	public void CopyFromScreen(int sourceX, int sourceY, int destinationX, int destinationY, Size blockRegionSize, CopyPixelOperation copyPixelOperation)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Releases all resources used by this <see cref="T:System.Drawing.Graphics" />.</summary>
	public void Dispose()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws an arc representing a portion of an ellipse specified by a <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the arc.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that defines the boundaries of the ellipse.</param>
	/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the starting point of the arc.</param>
	/// <param name="sweepAngle">Angle in degrees measured clockwise from the <paramref name="startAngle" /> parameter to ending point of the arc.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawArc(Pen pen, Rectangle rect, float startAngle, float sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws an arc representing a portion of an ellipse specified by a <see cref="T:System.Drawing.RectangleF" /> structure.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the arc.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that defines the boundaries of the ellipse.</param>
	/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the starting point of the arc.</param>
	/// <param name="sweepAngle">Angle in degrees measured clockwise from the <paramref name="startAngle" /> parameter to ending point of the arc.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" /></exception>
	public void DrawArc(Pen pen, RectangleF rect, float startAngle, float sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws an arc representing a portion of an ellipse specified by a pair of coordinates, a width, and a height.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the arc.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the rectangle that defines the ellipse.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the rectangle that defines the ellipse.</param>
	/// <param name="width">Width of the rectangle that defines the ellipse.</param>
	/// <param name="height">Height of the rectangle that defines the ellipse.</param>
	/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the starting point of the arc.</param>
	/// <param name="sweepAngle">Angle in degrees measured clockwise from the <paramref name="startAngle" /> parameter to ending point of the arc.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawArc(Pen pen, int x, int y, int width, int height, int startAngle, int sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws an arc representing a portion of an ellipse specified by a pair of coordinates, a width, and a height.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the arc.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the rectangle that defines the ellipse.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the rectangle that defines the ellipse.</param>
	/// <param name="width">Width of the rectangle that defines the ellipse.</param>
	/// <param name="height">Height of the rectangle that defines the ellipse.</param>
	/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the starting point of the arc.</param>
	/// <param name="sweepAngle">Angle in degrees measured clockwise from the <paramref name="startAngle" /> parameter to ending point of the arc.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawArc(Pen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a Bézier spline defined by four <see cref="T:System.Drawing.Point" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> structure that determines the color, width, and style of the curve.</param>
	/// <param name="pt1">
	///   <see cref="T:System.Drawing.Point" /> structure that represents the starting point of the curve.</param>
	/// <param name="pt2">
	///   <see cref="T:System.Drawing.Point" /> structure that represents the first control point for the curve.</param>
	/// <param name="pt3">
	///   <see cref="T:System.Drawing.Point" /> structure that represents the second control point for the curve.</param>
	/// <param name="pt4">
	///   <see cref="T:System.Drawing.Point" /> structure that represents the ending point of the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawBezier(Pen pen, Point pt1, Point pt2, Point pt3, Point pt4)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a Bézier spline defined by four <see cref="T:System.Drawing.PointF" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="pt1">
	///   <see cref="T:System.Drawing.PointF" /> structure that represents the starting point of the curve.</param>
	/// <param name="pt2">
	///   <see cref="T:System.Drawing.PointF" /> structure that represents the first control point for the curve.</param>
	/// <param name="pt3">
	///   <see cref="T:System.Drawing.PointF" /> structure that represents the second control point for the curve.</param>
	/// <param name="pt4">
	///   <see cref="T:System.Drawing.PointF" /> structure that represents the ending point of the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawBezier(Pen pen, PointF pt1, PointF pt2, PointF pt3, PointF pt4)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a Bézier spline defined by four ordered pairs of coordinates that represent points.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="x1">The x-coordinate of the starting point of the curve.</param>
	/// <param name="y1">The y-coordinate of the starting point of the curve.</param>
	/// <param name="x2">The x-coordinate of the first control point of the curve.</param>
	/// <param name="y2">The y-coordinate of the first control point of the curve.</param>
	/// <param name="x3">The x-coordinate of the second control point of the curve.</param>
	/// <param name="y3">The y-coordinate of the second control point of the curve.</param>
	/// <param name="x4">The x-coordinate of the ending point of the curve.</param>
	/// <param name="y4">The y-coordinate of the ending point of the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawBezier(Pen pen, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a series of Bézier splines from an array of <see cref="T:System.Drawing.PointF" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that represent the points that determine the curve. The number of points in the array should be a multiple of 3 plus 1, such as 4, 7, or 10.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawBeziers(Pen pen, PointF[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a series of Bézier splines from an array of <see cref="T:System.Drawing.Point" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that represent the points that determine the curve. The number of points in the array should be a multiple of 3 plus 1, such as 4, 7, or 10.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawBeziers(Pen pen, Point[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a closed cardinal spline defined by an array of <see cref="T:System.Drawing.PointF" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and height of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that define the spline.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawClosedCurve(Pen pen, PointF[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a closed cardinal spline defined by an array of <see cref="T:System.Drawing.PointF" /> structures using a specified tension.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and height of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that define the spline.</param>
	/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
	/// <param name="fillmode">Member of the <see cref="T:System.Drawing.Drawing2D.FillMode" /> enumeration that determines how the curve is filled. This parameter is required but is ignored.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawClosedCurve(Pen pen, PointF[] points, float tension, FillMode fillmode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a closed cardinal spline defined by an array of <see cref="T:System.Drawing.Point" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and height of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that define the spline.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawClosedCurve(Pen pen, Point[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a closed cardinal spline defined by an array of <see cref="T:System.Drawing.Point" /> structures using a specified tension.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and height of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that define the spline.</param>
	/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
	/// <param name="fillmode">Member of the <see cref="T:System.Drawing.Drawing2D.FillMode" /> enumeration that determines how the curve is filled. This parameter is required but ignored.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawClosedCurve(Pen pen, Point[] points, float tension, FillMode fillmode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a cardinal spline through a specified array of <see cref="T:System.Drawing.PointF" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that define the spline.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawCurve(Pen pen, PointF[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a cardinal spline through a specified array of <see cref="T:System.Drawing.PointF" /> structures. The drawing begins offset from the beginning of the array.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that define the spline.</param>
	/// <param name="offset">Offset from the first element in the array of the <paramref name="points" /> parameter to the starting point in the curve.</param>
	/// <param name="numberOfSegments">Number of segments after the starting point to include in the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawCurve(Pen pen, PointF[] points, int offset, int numberOfSegments)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a cardinal spline through a specified array of <see cref="T:System.Drawing.PointF" /> structures using a specified tension. The drawing begins offset from the beginning of the array.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that define the spline.</param>
	/// <param name="offset">Offset from the first element in the array of the <paramref name="points" /> parameter to the starting point in the curve.</param>
	/// <param name="numberOfSegments">Number of segments after the starting point to include in the curve.</param>
	/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawCurve(Pen pen, PointF[] points, int offset, int numberOfSegments, float tension)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a cardinal spline through a specified array of <see cref="T:System.Drawing.PointF" /> structures using a specified tension.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that represent the points that define the curve.</param>
	/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawCurve(Pen pen, PointF[] points, float tension)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a cardinal spline through a specified array of <see cref="T:System.Drawing.Point" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and height of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that define the spline.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawCurve(Pen pen, Point[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a cardinal spline through a specified array of <see cref="T:System.Drawing.Point" /> structures using a specified tension.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that define the spline.</param>
	/// <param name="offset">Offset from the first element in the array of the <paramref name="points" /> parameter to the starting point in the curve.</param>
	/// <param name="numberOfSegments">Number of segments after the starting point to include in the curve.</param>
	/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawCurve(Pen pen, Point[] points, int offset, int numberOfSegments, float tension)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a cardinal spline through a specified array of <see cref="T:System.Drawing.Point" /> structures using a specified tension.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the curve.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that define the spline.</param>
	/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawCurve(Pen pen, Point[] points, float tension)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws an ellipse specified by a bounding <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the ellipse.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that defines the boundaries of the ellipse.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawEllipse(Pen pen, Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws an ellipse defined by a bounding <see cref="T:System.Drawing.RectangleF" />.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the ellipse.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that defines the boundaries of the ellipse.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawEllipse(Pen pen, RectangleF rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws an ellipse defined by a bounding rectangle specified by coordinates for the upper-left corner of the rectangle, a height, and a width.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the ellipse.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse.</param>
	/// <param name="width">Width of the bounding rectangle that defines the ellipse.</param>
	/// <param name="height">Height of the bounding rectangle that defines the ellipse.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawEllipse(Pen pen, int x, int y, int width, int height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws an ellipse defined by a bounding rectangle specified by a pair of coordinates, a height, and a width.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the ellipse.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse.</param>
	/// <param name="width">Width of the bounding rectangle that defines the ellipse.</param>
	/// <param name="height">Height of the bounding rectangle that defines the ellipse.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawEllipse(Pen pen, float x, float y, float width, float height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the image represented by the specified <see cref="T:System.Drawing.Icon" /> within the area specified by a <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="icon">
	///   <see cref="T:System.Drawing.Icon" /> to draw.</param>
	/// <param name="targetRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the resulting image on the display surface. The image contained in the <paramref name="icon" /> parameter is scaled to the dimensions of this rectangular area.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="icon" /> is <see langword="null" />.</exception>
	public void DrawIcon(Icon icon, Rectangle targetRect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the image represented by the specified <see cref="T:System.Drawing.Icon" /> at the specified coordinates.</summary>
	/// <param name="icon">
	///   <see cref="T:System.Drawing.Icon" /> to draw.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="icon" /> is <see langword="null" />.</exception>
	public void DrawIcon(Icon icon, int x, int y)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the image represented by the specified <see cref="T:System.Drawing.Icon" /> without scaling the image.</summary>
	/// <param name="icon">
	///   <see cref="T:System.Drawing.Icon" /> to draw.</param>
	/// <param name="targetRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the resulting image. The image is not scaled to fit this rectangle, but retains its original size. If the image is larger than the rectangle, it is clipped to fit inside it.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="icon" /> is <see langword="null" />.</exception>
	public void DrawIconUnstretched(Icon icon, Rectangle targetRect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified <see cref="T:System.Drawing.Image" />, using its original physical size, at the specified location.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="point">
	///   <see cref="T:System.Drawing.Point" /> structure that represents the location of the upper-left corner of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Point point)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified <see cref="T:System.Drawing.Image" />, using its original physical size, at the specified location.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="point">
	///   <see cref="T:System.Drawing.PointF" /> structure that represents the upper-left corner of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, PointF point)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified shape and size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, PointF[] destPoints)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate that specifies a method to call during the drawing of the image. This method is called frequently to check whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.PointF[],System.Drawing.RectangleF,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort)" /> method according to application-determined criteria.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr, DrawImageAbort callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate that specifies a method to call during the drawing of the image. This method is called frequently to check whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.PointF[],System.Drawing.RectangleF,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.Int32)" /> method according to application-determined criteria.</param>
	/// <param name="callbackData">Value specifying additional data for the <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate to use when checking whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.PointF[],System.Drawing.RectangleF,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.Int32)" /> method.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr, DrawImageAbort callback, int callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified shape and size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.Point" /> structures that define a parallelogram.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Point[] destPoints)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.Point" /> structures that define a parallelogram.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.Point" /> structures that define a parallelogram.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate that specifies a method to call during the drawing of the image. This method is called frequently to check whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Point[],System.Drawing.Rectangle,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort)" /> method according to application-determined criteria.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr, DrawImageAbort callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate that specifies a method to call during the drawing of the image. This method is called frequently to check whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Point[],System.Drawing.Rectangle,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.Int32)" /> method according to application-determined criteria.</param>
	/// <param name="callbackData">Value specifying additional data for the <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate to use when checking whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Point[],System.Drawing.Rectangle,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.Int32)" /> method.</param>
	public void DrawImage(Image image, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr, DrawImageAbort callback, int callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle destRect, Rectangle srcRect, GraphicsUnit srcUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
	/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used to determine the source rectangle.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
	/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used to determine the source rectangle.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
	/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used to determine the source rectangle.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for <paramref name="image" />.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate that specifies a method to call during the drawing of the image. This method is called frequently to check whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Rectangle,System.Int32,System.Int32,System.Int32,System.Int32,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort)" /> method according to application-determined criteria.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttr, DrawImageAbort callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
	/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used to determine the source rectangle.</param>
	/// <param name="imageAttrs">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate that specifies a method to call during the drawing of the image. This method is called frequently to check whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Rectangle,System.Int32,System.Int32,System.Int32,System.Int32,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.IntPtr)" /> method according to application-determined criteria.</param>
	/// <param name="callbackData">Value specifying additional data for the <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate to use when checking whether to stop execution of the <see langword="DrawImage" /> method.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttrs, DrawImageAbort callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
	/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used to determine the source rectangle.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle destRect, float srcX, float srcY, float srcWidth, float srcHeight, GraphicsUnit srcUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
	/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used to determine the source rectangle.</param>
	/// <param name="imageAttrs">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle destRect, float srcX, float srcY, float srcWidth, float srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttrs)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
	/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used to determine the source rectangle.</param>
	/// <param name="imageAttrs">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate that specifies a method to call during the drawing of the image. This method is called frequently to check whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Rectangle,System.Single,System.Single,System.Single,System.Single,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort)" /> method according to application-determined criteria.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle destRect, float srcX, float srcY, float srcWidth, float srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttrs, DrawImageAbort callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image to draw.</param>
	/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
	/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used to determine the source rectangle.</param>
	/// <param name="imageAttrs">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies recoloring and gamma information for the <paramref name="image" /> object.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate that specifies a method to call during the drawing of the image. This method is called frequently to check whether to stop execution of the <see cref="M:System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Rectangle,System.Single,System.Single,System.Single,System.Single,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.IntPtr)" /> method according to application-determined criteria.</param>
	/// <param name="callbackData">Value specifying additional data for the <see cref="T:System.Drawing.Graphics.DrawImageAbort" /> delegate to use when checking whether to stop execution of the <see langword="DrawImage" /> method.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, Rectangle destRect, float srcX, float srcY, float srcWidth, float srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttrs, DrawImageAbort callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location and size of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, RectangleF rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified portion of the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location and size of the drawn image. The image is scaled to fit the rectangle.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, RectangleF destRect, RectangleF srcRect, GraphicsUnit srcUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified image, using its original physical size, at the location specified by a coordinate pair.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, int x, int y)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a portion of an image at a specified location.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the <paramref name="image" /> object to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, int x, int y, Rectangle srcRect, GraphicsUnit srcUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="width">Width of the drawn image.</param>
	/// <param name="height">Height of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, int x, int y, int width, int height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified <see cref="T:System.Drawing.Image" />, using its original physical size, at the specified location.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, float x, float y)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a portion of an image at a specified location.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the units of measure used by the <paramref name="srcRect" /> parameter.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, float x, float y, RectangleF srcRect, GraphicsUnit srcUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified <see cref="T:System.Drawing.Image" /> at the specified location and with the specified size.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="width">Width of the drawn image.</param>
	/// <param name="height">Height of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImage(Image image, float x, float y, float width, float height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a specified image using its original physical size at a specified location.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="point">
	///   <see cref="T:System.Drawing.Point" /> structure that specifies the upper-left corner of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImageUnscaled(Image image, Point point)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a specified image using its original physical size at a specified location.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> that specifies the upper-left corner of the drawn image. The X and Y properties of the rectangle specify the upper-left corner. The Width and Height properties are ignored.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImageUnscaled(Image image, Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified image using its original physical size at the location specified by a coordinate pair.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImageUnscaled(Image image, int x, int y)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a specified image using its original physical size at a specified location.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
	/// <param name="width">Not used.</param>
	/// <param name="height">Not used.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImageUnscaled(Image image, int x, int y, int width, int height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified image without scaling and clips it, if necessary, to fit in the specified rectangle.</summary>
	/// <param name="image">The <see cref="T:System.Drawing.Image" /> to draw.</param>
	/// <param name="rect">The <see cref="T:System.Drawing.Rectangle" /> in which to draw the image.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	public void DrawImageUnscaledAndClipped(Image image, Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a line connecting two <see cref="T:System.Drawing.Point" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the line.</param>
	/// <param name="pt1">
	///   <see cref="T:System.Drawing.Point" /> structure that represents the first point to connect.</param>
	/// <param name="pt2">
	///   <see cref="T:System.Drawing.Point" /> structure that represents the second point to connect.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawLine(Pen pen, Point pt1, Point pt2)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a line connecting two <see cref="T:System.Drawing.PointF" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the line.</param>
	/// <param name="pt1">
	///   <see cref="T:System.Drawing.PointF" /> structure that represents the first point to connect.</param>
	/// <param name="pt2">
	///   <see cref="T:System.Drawing.PointF" /> structure that represents the second point to connect.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawLine(Pen pen, PointF pt1, PointF pt2)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a line connecting the two points specified by the coordinate pairs.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the line.</param>
	/// <param name="x1">The x-coordinate of the first point.</param>
	/// <param name="y1">The y-coordinate of the first point.</param>
	/// <param name="x2">The x-coordinate of the second point.</param>
	/// <param name="y2">The y-coordinate of the second point.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawLine(Pen pen, int x1, int y1, int x2, int y2)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a line connecting the two points specified by the coordinate pairs.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the line.</param>
	/// <param name="x1">The x-coordinate of the first point.</param>
	/// <param name="y1">The y-coordinate of the first point.</param>
	/// <param name="x2">The x-coordinate of the second point.</param>
	/// <param name="y2">The y-coordinate of the second point.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawLine(Pen pen, float x1, float y1, float x2, float y2)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a series of line segments that connect an array of <see cref="T:System.Drawing.PointF" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the line segments.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that represent the points to connect.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawLines(Pen pen, PointF[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a series of line segments that connect an array of <see cref="T:System.Drawing.Point" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the line segments.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that represent the points to connect.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawLines(Pen pen, Point[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a <see cref="T:System.Drawing.Drawing2D.GraphicsPath" />.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the path.</param>
	/// <param name="path">
	///   <see cref="T:System.Drawing.Drawing2D.GraphicsPath" /> to draw.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="path" /> is <see langword="null" />.</exception>
	public void DrawPath(Pen pen, GraphicsPath path)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a pie shape defined by an ellipse specified by a <see cref="T:System.Drawing.Rectangle" /> structure and two radial lines.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the pie shape.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that represents the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="startAngle">Angle measured in degrees clockwise from the x-axis to the first side of the pie shape.</param>
	/// <param name="sweepAngle">Angle measured in degrees clockwise from the <paramref name="startAngle" /> parameter to the second side of the pie shape.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawPie(Pen pen, Rectangle rect, float startAngle, float sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a pie shape defined by an ellipse specified by a <see cref="T:System.Drawing.RectangleF" /> structure and two radial lines.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the pie shape.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that represents the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="startAngle">Angle measured in degrees clockwise from the x-axis to the first side of the pie shape.</param>
	/// <param name="sweepAngle">Angle measured in degrees clockwise from the <paramref name="startAngle" /> parameter to the second side of the pie shape.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawPie(Pen pen, RectangleF rect, float startAngle, float sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a pie shape defined by an ellipse specified by a coordinate pair, a width, a height, and two radial lines.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the pie shape.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="width">Width of the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="height">Height of the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="startAngle">Angle measured in degrees clockwise from the x-axis to the first side of the pie shape.</param>
	/// <param name="sweepAngle">Angle measured in degrees clockwise from the <paramref name="startAngle" /> parameter to the second side of the pie shape.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawPie(Pen pen, int x, int y, int width, int height, int startAngle, int sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a pie shape defined by an ellipse specified by a coordinate pair, a width, a height, and two radial lines.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the pie shape.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="width">Width of the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="height">Height of the bounding rectangle that defines the ellipse from which the pie shape comes.</param>
	/// <param name="startAngle">Angle measured in degrees clockwise from the x-axis to the first side of the pie shape.</param>
	/// <param name="sweepAngle">Angle measured in degrees clockwise from the <paramref name="startAngle" /> parameter to the second side of the pie shape.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawPie(Pen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a polygon defined by an array of <see cref="T:System.Drawing.PointF" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the polygon.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that represent the vertices of the polygon.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void DrawPolygon(Pen pen, PointF[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a polygon defined by an array of <see cref="T:System.Drawing.Point" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the polygon.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that represent the vertices of the polygon.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawPolygon(Pen pen, Point[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a rectangle specified by a <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="pen">A <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the rectangle.</param>
	/// <param name="rect">A <see cref="T:System.Drawing.Rectangle" /> structure that represents the rectangle to draw.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawRectangle(Pen pen, Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a rectangle specified by a coordinate pair, a width, and a height.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the rectangle.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to draw.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to draw.</param>
	/// <param name="width">Width of the rectangle to draw.</param>
	/// <param name="height">Height of the rectangle to draw.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawRectangle(Pen pen, int x, int y, int width, int height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a rectangle specified by a coordinate pair, a width, and a height.</summary>
	/// <param name="pen">A <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the rectangle.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to draw.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to draw.</param>
	/// <param name="width">The width of the rectangle to draw.</param>
	/// <param name="height">The height of the rectangle to draw.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.</exception>
	public void DrawRectangle(Pen pen, float x, float y, float width, float height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a series of rectangles specified by <see cref="T:System.Drawing.RectangleF" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the outlines of the rectangles.</param>
	/// <param name="rects">Array of <see cref="T:System.Drawing.RectangleF" /> structures that represent the rectangles to draw.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="rects" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="rects" /> is a zero-length array.</exception>
	public void DrawRectangles(Pen pen, RectangleF[] rects)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws a series of rectangles specified by <see cref="T:System.Drawing.Rectangle" /> structures.</summary>
	/// <param name="pen">
	///   <see cref="T:System.Drawing.Pen" /> that determines the color, width, and style of the outlines of the rectangles.</param>
	/// <param name="rects">Array of <see cref="T:System.Drawing.Rectangle" /> structures that represent the rectangles to draw.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="pen" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="rects" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="rects" /> is a zero-length array.</exception>
	public void DrawRectangles(Pen pen, Rectangle[] rects)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified text string at the specified location with the specified <see cref="T:System.Drawing.Brush" /> and <see cref="T:System.Drawing.Font" /> objects.</summary>
	/// <param name="s">String to draw.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the color and texture of the drawn text.</param>
	/// <param name="point">
	///   <see cref="T:System.Drawing.PointF" /> structure that specifies the upper-left corner of the drawn text.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="s" /> is <see langword="null" />.</exception>
	public void DrawString(string s, Font font, Brush brush, PointF point)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified text string at the specified location with the specified <see cref="T:System.Drawing.Brush" /> and <see cref="T:System.Drawing.Font" /> objects using the formatting attributes of the specified <see cref="T:System.Drawing.StringFormat" />.</summary>
	/// <param name="s">String to draw.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the color and texture of the drawn text.</param>
	/// <param name="point">
	///   <see cref="T:System.Drawing.PointF" /> structure that specifies the upper-left corner of the drawn text.</param>
	/// <param name="format">
	///   <see cref="T:System.Drawing.StringFormat" /> that specifies formatting attributes, such as line spacing and alignment, that are applied to the drawn text.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="s" /> is <see langword="null" />.</exception>
	public void DrawString(string s, Font font, Brush brush, PointF point, StringFormat format)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified text string in the specified rectangle with the specified <see cref="T:System.Drawing.Brush" /> and <see cref="T:System.Drawing.Font" /> objects.</summary>
	/// <param name="s">String to draw.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the color and texture of the drawn text.</param>
	/// <param name="layoutRectangle">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location of the drawn text.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="s" /> is <see langword="null" />.</exception>
	public void DrawString(string s, Font font, Brush brush, RectangleF layoutRectangle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified text string in the specified rectangle with the specified <see cref="T:System.Drawing.Brush" /> and <see cref="T:System.Drawing.Font" /> objects using the formatting attributes of the specified <see cref="T:System.Drawing.StringFormat" />.</summary>
	/// <param name="s">String to draw.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the color and texture of the drawn text.</param>
	/// <param name="layoutRectangle">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location of the drawn text.</param>
	/// <param name="format">
	///   <see cref="T:System.Drawing.StringFormat" /> that specifies formatting attributes, such as line spacing and alignment, that are applied to the drawn text.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="s" /> is <see langword="null" />.</exception>
	public void DrawString(string s, Font font, Brush brush, RectangleF layoutRectangle, StringFormat format)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified text string at the specified location with the specified <see cref="T:System.Drawing.Brush" /> and <see cref="T:System.Drawing.Font" /> objects.</summary>
	/// <param name="s">String to draw.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the color and texture of the drawn text.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn text.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn text.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="s" /> is <see langword="null" />.</exception>
	public void DrawString(string s, Font font, Brush brush, float x, float y)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Draws the specified text string at the specified location with the specified <see cref="T:System.Drawing.Brush" /> and <see cref="T:System.Drawing.Font" /> objects using the formatting attributes of the specified <see cref="T:System.Drawing.StringFormat" />.</summary>
	/// <param name="s">String to draw.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the color and texture of the drawn text.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the drawn text.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the drawn text.</param>
	/// <param name="format">
	///   <see cref="T:System.Drawing.StringFormat" /> that specifies formatting attributes, such as line spacing and alignment, that are applied to the drawn text.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="s" /> is <see langword="null" />.</exception>
	public void DrawString(string s, Font font, Brush brush, float x, float y, StringFormat format)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Closes the current graphics container and restores the state of this <see cref="T:System.Drawing.Graphics" /> to the state saved by a call to the <see cref="M:System.Drawing.Graphics.BeginContainer" /> method.</summary>
	/// <param name="container">
	///   <see cref="T:System.Drawing.Drawing2D.GraphicsContainer" /> that represents the container this method restores.</param>
	public void EndContainer(GraphicsContainer container)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.Point" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, Point destPoint, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.Point" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, Point destPoint, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.Point" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, Point destPoint, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.Point" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, Point destPoint, Rectangle srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.Point" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, Point destPoint, Rectangle srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.Point" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="unit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, Point destPoint, Rectangle srcRect, GraphicsUnit unit, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.PointF" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, PointF destPoint, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.PointF" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, PointF destPoint, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.PointF" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, PointF destPoint, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.PointF" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, PointF destPoint, RectangleF srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.PointF" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, PointF destPoint, RectangleF srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display at a specified point using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoint">
	///   <see cref="T:System.Drawing.PointF" /> structure that specifies the location of the upper-left corner of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="unit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, PointF destPoint, RectangleF srcRect, GraphicsUnit unit, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structures that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.PointF" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="unit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, RectangleF srcRect, GraphicsUnit unit, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.Point" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, Point[] destPoints, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.Point" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, Point[] destPoints, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.Point" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, Point[] destPoints, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.Point" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.Point" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records in a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified parallelogram using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destPoints">Array of three <see cref="T:System.Drawing.Point" /> structures that define a parallelogram that determines the size and location of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="unit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, Point[] destPoints, Rectangle srcRect, GraphicsUnit unit, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, Rectangle destRect, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, Rectangle destRect, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, Rectangle destRect, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, Rectangle destRect, Rectangle srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, Rectangle destRect, Rectangle srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="unit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, Rectangle destRect, Rectangle srcRect, GraphicsUnit unit, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, RectangleF destRect, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, RectangleF destRect, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of the specified <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, RectangleF destRect, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	public void EnumerateMetafile(Metafile metafile, RectangleF destRect, RectangleF srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="srcUnit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	public void EnumerateMetafile(Metafile metafile, RectangleF destRect, RectangleF srcRect, GraphicsUnit srcUnit, EnumerateMetafileProc callback, IntPtr callbackData)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sends the records of a selected rectangle from a <see cref="T:System.Drawing.Imaging.Metafile" />, one at a time, to a callback method for display in a specified rectangle using specified image attributes.</summary>
	/// <param name="metafile">
	///   <see cref="T:System.Drawing.Imaging.Metafile" /> to enumerate.</param>
	/// <param name="destRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the location and size of the drawn metafile.</param>
	/// <param name="srcRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the portion of the metafile, relative to its upper-left corner, to draw.</param>
	/// <param name="unit">Member of the <see cref="T:System.Drawing.GraphicsUnit" /> enumeration that specifies the unit of measure used to determine the portion of the metafile that the rectangle specified by the <paramref name="srcRect" /> parameter contains.</param>
	/// <param name="callback">
	///   <see cref="T:System.Drawing.Graphics.EnumerateMetafileProc" /> delegate that specifies the method to which the metafile records are sent.</param>
	/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass <see cref="F:System.IntPtr.Zero" /> for this parameter.</param>
	/// <param name="imageAttr">
	///   <see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information for the drawn image.</param>
	public void EnumerateMetafile(Metafile metafile, RectangleF destRect, RectangleF srcRect, GraphicsUnit unit, EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Updates the clip region of this <see cref="T:System.Drawing.Graphics" /> to exclude the area specified by a <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that specifies the rectangle to exclude from the clip region.</param>
	public void ExcludeClip(Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Updates the clip region of this <see cref="T:System.Drawing.Graphics" /> to exclude the area specified by a <see cref="T:System.Drawing.Region" />.</summary>
	/// <param name="region">
	///   <see cref="T:System.Drawing.Region" /> that specifies the region to exclude from the clip region.</param>
	public void ExcludeClip(Region region)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a closed cardinal spline curve defined by an array of <see cref="T:System.Drawing.PointF" /> structures.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that define the spline.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillClosedCurve(Brush brush, PointF[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a closed cardinal spline curve defined by an array of <see cref="T:System.Drawing.PointF" /> structures using the specified fill mode.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that define the spline.</param>
	/// <param name="fillmode">Member of the <see cref="T:System.Drawing.Drawing2D.FillMode" /> enumeration that determines how the curve is filled.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillClosedCurve(Brush brush, PointF[] points, FillMode fillmode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a closed cardinal spline curve defined by an array of <see cref="T:System.Drawing.PointF" /> structures using the specified fill mode and tension.</summary>
	/// <param name="brush">A <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that define the spline.</param>
	/// <param name="fillmode">Member of the <see cref="T:System.Drawing.Drawing2D.FillMode" /> enumeration that determines how the curve is filled.</param>
	/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillClosedCurve(Brush brush, PointF[] points, FillMode fillmode, float tension)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a closed cardinal spline curve defined by an array of <see cref="T:System.Drawing.Point" /> structures.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that define the spline.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillClosedCurve(Brush brush, Point[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a closed cardinal spline curve defined by an array of <see cref="T:System.Drawing.Point" /> structures using the specified fill mode.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that define the spline.</param>
	/// <param name="fillmode">Member of the <see cref="T:System.Drawing.Drawing2D.FillMode" /> enumeration that determines how the curve is filled.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillClosedCurve(Brush brush, Point[] points, FillMode fillmode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a closed cardinal spline curve defined by an array of <see cref="T:System.Drawing.Point" /> structures using the specified fill mode and tension.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that define the spline.</param>
	/// <param name="fillmode">Member of the <see cref="T:System.Drawing.Drawing2D.FillMode" /> enumeration that determines how the curve is filled.</param>
	/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillClosedCurve(Brush brush, Point[] points, FillMode fillmode, float tension)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of an ellipse defined by a bounding rectangle specified by a <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that represents the bounding rectangle that defines the ellipse.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillEllipse(Brush brush, Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of an ellipse defined by a bounding rectangle specified by a <see cref="T:System.Drawing.RectangleF" /> structure.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that represents the bounding rectangle that defines the ellipse.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillEllipse(Brush brush, RectangleF rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of an ellipse defined by a bounding rectangle specified by a pair of coordinates, a width, and a height.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse.</param>
	/// <param name="width">Width of the bounding rectangle that defines the ellipse.</param>
	/// <param name="height">Height of the bounding rectangle that defines the ellipse.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillEllipse(Brush brush, int x, int y, int width, int height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of an ellipse defined by a bounding rectangle specified by a pair of coordinates, a width, and a height.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse.</param>
	/// <param name="width">Width of the bounding rectangle that defines the ellipse.</param>
	/// <param name="height">Height of the bounding rectangle that defines the ellipse.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillEllipse(Brush brush, float x, float y, float width, float height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a <see cref="T:System.Drawing.Drawing2D.GraphicsPath" />.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="path">
	///   <see cref="T:System.Drawing.Drawing2D.GraphicsPath" /> that represents the path to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="path" /> is <see langword="null" />.</exception>
	public void FillPath(Brush brush, GraphicsPath path)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a pie section defined by an ellipse specified by a <see cref="T:System.Drawing.RectangleF" /> structure and two radial lines.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that represents the bounding rectangle that defines the ellipse from which the pie section comes.</param>
	/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the first side of the pie section.</param>
	/// <param name="sweepAngle">Angle in degrees measured clockwise from the <paramref name="startAngle" /> parameter to the second side of the pie section.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillPie(Brush brush, Rectangle rect, float startAngle, float sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a pie section defined by an ellipse specified by a pair of coordinates, a width, a height, and two radial lines.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse from which the pie section comes.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse from which the pie section comes.</param>
	/// <param name="width">Width of the bounding rectangle that defines the ellipse from which the pie section comes.</param>
	/// <param name="height">Height of the bounding rectangle that defines the ellipse from which the pie section comes.</param>
	/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the first side of the pie section.</param>
	/// <param name="sweepAngle">Angle in degrees measured clockwise from the <paramref name="startAngle" /> parameter to the second side of the pie section.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillPie(Brush brush, int x, int y, int width, int height, int startAngle, int sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a pie section defined by an ellipse specified by a pair of coordinates, a width, a height, and two radial lines.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse from which the pie section comes.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that defines the ellipse from which the pie section comes.</param>
	/// <param name="width">Width of the bounding rectangle that defines the ellipse from which the pie section comes.</param>
	/// <param name="height">Height of the bounding rectangle that defines the ellipse from which the pie section comes.</param>
	/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the first side of the pie section.</param>
	/// <param name="sweepAngle">Angle in degrees measured clockwise from the <paramref name="startAngle" /> parameter to the second side of the pie section.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillPie(Brush brush, float x, float y, float width, float height, float startAngle, float sweepAngle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a polygon defined by an array of points specified by <see cref="T:System.Drawing.PointF" /> structures.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that represent the vertices of the polygon to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillPolygon(Brush brush, PointF[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a polygon defined by an array of points specified by <see cref="T:System.Drawing.PointF" /> structures using the specified fill mode.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.PointF" /> structures that represent the vertices of the polygon to fill.</param>
	/// <param name="fillMode">Member of the <see cref="T:System.Drawing.Drawing2D.FillMode" /> enumeration that determines the style of the fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillPolygon(Brush brush, PointF[] points, FillMode fillMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a polygon defined by an array of points specified by <see cref="T:System.Drawing.Point" /> structures.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that represent the vertices of the polygon to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillPolygon(Brush brush, Point[] points)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a polygon defined by an array of points specified by <see cref="T:System.Drawing.Point" /> structures using the specified fill mode.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="points">Array of <see cref="T:System.Drawing.Point" /> structures that represent the vertices of the polygon to fill.</param>
	/// <param name="fillMode">Member of the <see cref="T:System.Drawing.Drawing2D.FillMode" /> enumeration that determines the style of the fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="points" /> is <see langword="null" />.</exception>
	public void FillPolygon(Brush brush, Point[] points, FillMode fillMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a rectangle specified by a <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that represents the rectangle to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillRectangle(Brush brush, Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a rectangle specified by a <see cref="T:System.Drawing.RectangleF" /> structure.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that represents the rectangle to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillRectangle(Brush brush, RectangleF rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a rectangle specified by a pair of coordinates, a width, and a height.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to fill.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to fill.</param>
	/// <param name="width">Width of the rectangle to fill.</param>
	/// <param name="height">Height of the rectangle to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillRectangle(Brush brush, int x, int y, int width, int height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a rectangle specified by a pair of coordinates, a width, and a height.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to fill.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to fill.</param>
	/// <param name="width">Width of the rectangle to fill.</param>
	/// <param name="height">Height of the rectangle to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.</exception>
	public void FillRectangle(Brush brush, float x, float y, float width, float height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interiors of a series of rectangles specified by <see cref="T:System.Drawing.RectangleF" /> structures.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="rects">Array of <see cref="T:System.Drawing.RectangleF" /> structures that represent the rectangles to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="rects" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="Rects" /> is a zero-length array.</exception>
	public void FillRectangles(Brush brush, RectangleF[] rects)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interiors of a series of rectangles specified by <see cref="T:System.Drawing.Rectangle" /> structures.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="rects">Array of <see cref="T:System.Drawing.Rectangle" /> structures that represent the rectangles to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="rects" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="rects" /> is a zero-length array.</exception>
	public void FillRectangles(Brush brush, Rectangle[] rects)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Fills the interior of a <see cref="T:System.Drawing.Region" />.</summary>
	/// <param name="brush">
	///   <see cref="T:System.Drawing.Brush" /> that determines the characteristics of the fill.</param>
	/// <param name="region">
	///   <see cref="T:System.Drawing.Region" /> that represents the area to fill.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="brush" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="region" /> is <see langword="null" />.</exception>
	public void FillRegion(Brush brush, Region region)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Forces execution of all pending graphics operations and returns immediately without waiting for the operations to finish.</summary>
	public void Flush()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Forces execution of all pending graphics operations with the method waiting or not waiting, as specified, to return before the operations finish.</summary>
	/// <param name="intention">Member of the <see cref="T:System.Drawing.Drawing2D.FlushIntention" /> enumeration that specifies whether the method returns immediately or waits for any existing operations to finish.</param>
	public void Flush(FlushIntention intention)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a new <see cref="T:System.Drawing.Graphics" /> from the specified handle to a device context.</summary>
	/// <param name="hdc">Handle to a device context.</param>
	/// <returns>This method returns a new <see cref="T:System.Drawing.Graphics" /> for the specified device context.</returns>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static Graphics FromHdc(IntPtr hdc)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a new <see cref="T:System.Drawing.Graphics" /> from the specified handle to a device context and handle to a device.</summary>
	/// <param name="hdc">Handle to a device context.</param>
	/// <param name="hdevice">Handle to a device.</param>
	/// <returns>This method returns a new <see cref="T:System.Drawing.Graphics" /> for the specified device context and device.</returns>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static Graphics FromHdc(IntPtr hdc, IntPtr hdevice)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns a <see cref="T:System.Drawing.Graphics" /> for the specified device context.</summary>
	/// <param name="hdc">Handle to a device context.</param>
	/// <returns>A <see cref="T:System.Drawing.Graphics" /> for the specified device context.</returns>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public static Graphics FromHdcInternal(IntPtr hdc)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a new <see cref="T:System.Drawing.Graphics" /> from the specified handle to a window.</summary>
	/// <param name="hwnd">Handle to a window.</param>
	/// <returns>This method returns a new <see cref="T:System.Drawing.Graphics" /> for the specified window handle.</returns>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static Graphics FromHwnd(IntPtr hwnd)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a new <see cref="T:System.Drawing.Graphics" /> for the specified windows handle.</summary>
	/// <param name="hwnd">Handle to a window.</param>
	/// <returns>A <see cref="T:System.Drawing.Graphics" /> for the specified window handle.</returns>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public static Graphics FromHwndInternal(IntPtr hwnd)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a new <see cref="T:System.Drawing.Graphics" /> from the specified <see cref="T:System.Drawing.Image" />.</summary>
	/// <param name="image">
	///   <see cref="T:System.Drawing.Image" /> from which to create the new <see cref="T:System.Drawing.Graphics" />.</param>
	/// <returns>This method returns a new <see cref="T:System.Drawing.Graphics" /> for the specified <see cref="T:System.Drawing.Image" />.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="image" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.Exception">
	///   <paramref name="image" /> has an indexed pixel format or its format is undefined.</exception>
	public static Graphics FromImage(Image image)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the cumulative graphics context.</summary>
	/// <returns>An <see cref="T:System.Object" /> representing the cumulative graphics context.</returns>
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StrongNameIdentityPermission(SecurityAction.LinkDemand, Name = "System.Windows.Forms", PublicKey = "0x00000000000000000400000000000000")]
	public object GetContextInfo()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets a handle to the current Windows halftone palette.</summary>
	/// <returns>Internal pointer that specifies the handle to the palette.</returns>
	public static IntPtr GetHalftonePalette()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(IntPtr);
	}

	/// <summary>Gets the handle to the device context associated with this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <returns>Handle to the device context associated with this <see cref="T:System.Drawing.Graphics" />.</returns>
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public IntPtr GetHdc()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(IntPtr);
	}

	/// <summary>Gets the nearest color to the specified <see cref="T:System.Drawing.Color" /> structure.</summary>
	/// <param name="color">
	///   <see cref="T:System.Drawing.Color" /> structure for which to find a match.</param>
	/// <returns>A <see cref="T:System.Drawing.Color" /> structure that represents the nearest color to the one specified with the <paramref name="color" /> parameter.</returns>
	public Color GetNearestColor(Color color)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(Color);
	}

	/// <summary>Updates the clip region of this <see cref="T:System.Drawing.Graphics" /> to the intersection of the current clip region and the specified <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure to intersect with the current clip region.</param>
	public void IntersectClip(Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Updates the clip region of this <see cref="T:System.Drawing.Graphics" /> to the intersection of the current clip region and the specified <see cref="T:System.Drawing.RectangleF" /> structure.</summary>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure to intersect with the current clip region.</param>
	public void IntersectClip(RectangleF rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Updates the clip region of this <see cref="T:System.Drawing.Graphics" /> to the intersection of the current clip region and the specified <see cref="T:System.Drawing.Region" />.</summary>
	/// <param name="region">
	///   <see cref="T:System.Drawing.Region" /> to intersect with the current region.</param>
	public void IntersectClip(Region region)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Indicates whether the specified <see cref="T:System.Drawing.Point" /> structure is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="point">
	///   <see cref="T:System.Drawing.Point" /> structure to test for visibility.</param>
	/// <returns>
	///   <see langword="true" /> if the point specified by the <paramref name="point" /> parameter is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />; otherwise, <see langword="false" />.</returns>
	public bool IsVisible(Point point)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the specified <see cref="T:System.Drawing.PointF" /> structure is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="point">
	///   <see cref="T:System.Drawing.PointF" /> structure to test for visibility.</param>
	/// <returns>
	///   <see langword="true" /> if the point specified by the <paramref name="point" /> parameter is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />; otherwise, <see langword="false" />.</returns>
	public bool IsVisible(PointF point)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the rectangle specified by a <see cref="T:System.Drawing.Rectangle" /> structure is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure to test for visibility.</param>
	/// <returns>
	///   <see langword="true" /> if the rectangle specified by the <paramref name="rect" /> parameter is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />; otherwise, <see langword="false" />.</returns>
	public bool IsVisible(Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the rectangle specified by a <see cref="T:System.Drawing.RectangleF" /> structure is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure to test for visibility.</param>
	/// <returns>
	///   <see langword="true" /> if the rectangle specified by the <paramref name="rect" /> parameter is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />; otherwise, <see langword="false" />.</returns>
	public bool IsVisible(RectangleF rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the point specified by a pair of coordinates is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="x">The x-coordinate of the point to test for visibility.</param>
	/// <param name="y">The y-coordinate of the point to test for visibility.</param>
	/// <returns>
	///   <see langword="true" /> if the point defined by the <paramref name="x" /> and <paramref name="y" /> parameters is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />; otherwise, <see langword="false" />.</returns>
	public bool IsVisible(int x, int y)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the rectangle specified by a pair of coordinates, a width, and a height is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to test for visibility.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to test for visibility.</param>
	/// <param name="width">Width of the rectangle to test for visibility.</param>
	/// <param name="height">Height of the rectangle to test for visibility.</param>
	/// <returns>
	///   <see langword="true" /> if the rectangle defined by the <paramref name="x" />, <paramref name="y" />, <paramref name="width" />, and <paramref name="height" /> parameters is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />; otherwise, <see langword="false" />.</returns>
	public bool IsVisible(int x, int y, int width, int height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the point specified by a pair of coordinates is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="x">The x-coordinate of the point to test for visibility.</param>
	/// <param name="y">The y-coordinate of the point to test for visibility.</param>
	/// <returns>
	///   <see langword="true" /> if the point defined by the <paramref name="x" /> and <paramref name="y" /> parameters is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />; otherwise, <see langword="false" />.</returns>
	public bool IsVisible(float x, float y)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the rectangle specified by a pair of coordinates, a width, and a height is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to test for visibility.</param>
	/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to test for visibility.</param>
	/// <param name="width">Width of the rectangle to test for visibility.</param>
	/// <param name="height">Height of the rectangle to test for visibility.</param>
	/// <returns>
	///   <see langword="true" /> if the rectangle defined by the <paramref name="x" />, <paramref name="y" />, <paramref name="width" />, and <paramref name="height" /> parameters is contained within the visible clip region of this <see cref="T:System.Drawing.Graphics" />; otherwise, <see langword="false" />.</returns>
	public bool IsVisible(float x, float y, float width, float height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Gets an array of <see cref="T:System.Drawing.Region" /> objects, each of which bounds a range of character positions within the specified string.</summary>
	/// <param name="text">String to measure.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <param name="layoutRect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that specifies the layout rectangle for the string.</param>
	/// <param name="stringFormat">
	///   <see cref="T:System.Drawing.StringFormat" /> that represents formatting information, such as line spacing, for the string.</param>
	/// <returns>This method returns an array of <see cref="T:System.Drawing.Region" /> objects, each of which bounds a range of character positions within the specified string.</returns>
	public Region[] MeasureCharacterRanges(string text, Font font, RectangleF layoutRect, StringFormat stringFormat)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Measures the specified string when drawn with the specified <see cref="T:System.Drawing.Font" />.</summary>
	/// <param name="text">String to measure.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <returns>This method returns a <see cref="T:System.Drawing.SizeF" /> structure that represents the size, in the units specified by the <see cref="P:System.Drawing.Graphics.PageUnit" /> property, of the string specified by the <paramref name="text" /> parameter as drawn with the <paramref name="font" /> parameter.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="font" /> is <see langword="null" />.</exception>
	public SizeF MeasureString(string text, Font font)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(SizeF);
	}

	/// <summary>Measures the specified string when drawn with the specified <see cref="T:System.Drawing.Font" /> and formatted with the specified <see cref="T:System.Drawing.StringFormat" />.</summary>
	/// <param name="text">String to measure.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> defines the text format of the string.</param>
	/// <param name="origin">
	///   <see cref="T:System.Drawing.PointF" /> structure that represents the upper-left corner of the string.</param>
	/// <param name="stringFormat">
	///   <see cref="T:System.Drawing.StringFormat" /> that represents formatting information, such as line spacing, for the string.</param>
	/// <returns>This method returns a <see cref="T:System.Drawing.SizeF" /> structure that represents the size, in the units specified by the <see cref="P:System.Drawing.Graphics.PageUnit" /> property, of the string specified by the <paramref name="text" /> parameter as drawn with the <paramref name="font" /> parameter and the <paramref name="stringFormat" /> parameter.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="font" /> is <see langword="null" />.</exception>
	public SizeF MeasureString(string text, Font font, PointF origin, StringFormat stringFormat)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(SizeF);
	}

	/// <summary>Measures the specified string when drawn with the specified <see cref="T:System.Drawing.Font" /> within the specified layout area.</summary>
	/// <param name="text">String to measure.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> defines the text format of the string.</param>
	/// <param name="layoutArea">
	///   <see cref="T:System.Drawing.SizeF" /> structure that specifies the maximum layout area for the text.</param>
	/// <returns>This method returns a <see cref="T:System.Drawing.SizeF" /> structure that represents the size, in the units specified by the <see cref="P:System.Drawing.Graphics.PageUnit" /> property, of the string specified by the <paramref name="text" /> parameter as drawn with the <paramref name="font" /> parameter.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="font" /> is <see langword="null" />.</exception>
	public SizeF MeasureString(string text, Font font, SizeF layoutArea)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(SizeF);
	}

	/// <summary>Measures the specified string when drawn with the specified <see cref="T:System.Drawing.Font" /> and formatted with the specified <see cref="T:System.Drawing.StringFormat" />.</summary>
	/// <param name="text">String to measure.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> defines the text format of the string.</param>
	/// <param name="layoutArea">
	///   <see cref="T:System.Drawing.SizeF" /> structure that specifies the maximum layout area for the text.</param>
	/// <param name="stringFormat">
	///   <see cref="T:System.Drawing.StringFormat" /> that represents formatting information, such as line spacing, for the string.</param>
	/// <returns>This method returns a <see cref="T:System.Drawing.SizeF" /> structure that represents the size, in the units specified by the <see cref="P:System.Drawing.Graphics.PageUnit" /> property, of the string specified in the <paramref name="text" /> parameter as drawn with the <paramref name="font" /> parameter and the <paramref name="stringFormat" /> parameter.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="font" /> is <see langword="null" />.</exception>
	public SizeF MeasureString(string text, Font font, SizeF layoutArea, StringFormat stringFormat)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(SizeF);
	}

	/// <summary>Measures the specified string when drawn with the specified <see cref="T:System.Drawing.Font" /> and formatted with the specified <see cref="T:System.Drawing.StringFormat" />.</summary>
	/// <param name="text">String to measure.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <param name="layoutArea">
	///   <see cref="T:System.Drawing.SizeF" /> structure that specifies the maximum layout area for the text.</param>
	/// <param name="stringFormat">
	///   <see cref="T:System.Drawing.StringFormat" /> that represents formatting information, such as line spacing, for the string.</param>
	/// <param name="charactersFitted">Number of characters in the string.</param>
	/// <param name="linesFilled">Number of text lines in the string.</param>
	/// <returns>This method returns a <see cref="T:System.Drawing.SizeF" /> structure that represents the size of the string, in the units specified by the <see cref="P:System.Drawing.Graphics.PageUnit" /> property, of the <paramref name="text" /> parameter as drawn with the <paramref name="font" /> parameter and the <paramref name="stringFormat" /> parameter.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="font" /> is <see langword="null" />.</exception>
	public SizeF MeasureString(string text, Font font, SizeF layoutArea, StringFormat stringFormat, out int charactersFitted, out int linesFilled)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(SizeF);
	}

	/// <summary>Measures the specified string when drawn with the specified <see cref="T:System.Drawing.Font" />.</summary>
	/// <param name="text">String to measure.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the format of the string.</param>
	/// <param name="width">Maximum width of the string in pixels.</param>
	/// <returns>This method returns a <see cref="T:System.Drawing.SizeF" /> structure that represents the size, in the units specified by the <see cref="P:System.Drawing.Graphics.PageUnit" /> property, of the string specified in the <paramref name="text" /> parameter as drawn with the <paramref name="font" /> parameter.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="font" /> is <see langword="null" />.</exception>
	public SizeF MeasureString(string text, Font font, int width)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(SizeF);
	}

	/// <summary>Measures the specified string when drawn with the specified <see cref="T:System.Drawing.Font" /> and formatted with the specified <see cref="T:System.Drawing.StringFormat" />.</summary>
	/// <param name="text">String to measure.</param>
	/// <param name="font">
	///   <see cref="T:System.Drawing.Font" /> that defines the text format of the string.</param>
	/// <param name="width">Maximum width of the string.</param>
	/// <param name="format">
	///   <see cref="T:System.Drawing.StringFormat" /> that represents formatting information, such as line spacing, for the string.</param>
	/// <returns>This method returns a <see cref="T:System.Drawing.SizeF" /> structure that represents the size, in the units specified by the <see cref="P:System.Drawing.Graphics.PageUnit" /> property, of the string specified in the <paramref name="text" /> parameter as drawn with the <paramref name="font" /> parameter and the <paramref name="stringFormat" /> parameter.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="font" /> is <see langword="null" />.</exception>
	public SizeF MeasureString(string text, Font font, int width, StringFormat format)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(SizeF);
	}

	/// <summary>Multiplies the world transformation of this <see cref="T:System.Drawing.Graphics" /> and specified the <see cref="T:System.Drawing.Drawing2D.Matrix" />.</summary>
	/// <param name="matrix">4x4 <see cref="T:System.Drawing.Drawing2D.Matrix" /> that multiplies the world transformation.</param>
	public void MultiplyTransform(Matrix matrix)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Multiplies the world transformation of this <see cref="T:System.Drawing.Graphics" /> and specified the <see cref="T:System.Drawing.Drawing2D.Matrix" /> in the specified order.</summary>
	/// <param name="matrix">4x4 <see cref="T:System.Drawing.Drawing2D.Matrix" /> that multiplies the world transformation.</param>
	/// <param name="order">Member of the <see cref="T:System.Drawing.Drawing2D.MatrixOrder" /> enumeration that determines the order of the multiplication.</param>
	public void MultiplyTransform(Matrix matrix, MatrixOrder order)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Releases a device context handle obtained by a previous call to the <see cref="M:System.Drawing.Graphics.GetHdc" /> method of this <see cref="T:System.Drawing.Graphics" />.</summary>
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public void ReleaseHdc()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Releases a device context handle obtained by a previous call to the <see cref="M:System.Drawing.Graphics.GetHdc" /> method of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="hdc">Handle to a device context obtained by a previous call to the <see cref="M:System.Drawing.Graphics.GetHdc" /> method of this <see cref="T:System.Drawing.Graphics" />.</param>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public void ReleaseHdc(IntPtr hdc)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Releases a handle to a device context.</summary>
	/// <param name="hdc">Handle to a device context.</param>
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public void ReleaseHdcInternal(IntPtr hdc)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Resets the clip region of this <see cref="T:System.Drawing.Graphics" /> to an infinite region.</summary>
	public void ResetClip()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Resets the world transformation matrix of this <see cref="T:System.Drawing.Graphics" /> to the identity matrix.</summary>
	public void ResetTransform()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Restores the state of this <see cref="T:System.Drawing.Graphics" /> to the state represented by a <see cref="T:System.Drawing.Drawing2D.GraphicsState" />.</summary>
	/// <param name="gstate">
	///   <see cref="T:System.Drawing.Drawing2D.GraphicsState" /> that represents the state to which to restore this <see cref="T:System.Drawing.Graphics" />.</param>
	public void Restore(GraphicsState gstate)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Applies the specified rotation to the transformation matrix of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="angle">Angle of rotation in degrees.</param>
	public void RotateTransform(float angle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Applies the specified rotation to the transformation matrix of this <see cref="T:System.Drawing.Graphics" /> in the specified order.</summary>
	/// <param name="angle">Angle of rotation in degrees.</param>
	/// <param name="order">Member of the <see cref="T:System.Drawing.Drawing2D.MatrixOrder" /> enumeration that specifies whether the rotation is appended or prepended to the matrix transformation.</param>
	public void RotateTransform(float angle, MatrixOrder order)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Saves the current state of this <see cref="T:System.Drawing.Graphics" /> and identifies the saved state with a <see cref="T:System.Drawing.Drawing2D.GraphicsState" />.</summary>
	/// <returns>This method returns a <see cref="T:System.Drawing.Drawing2D.GraphicsState" /> that represents the saved state of this <see cref="T:System.Drawing.Graphics" />.</returns>
	public GraphicsState Save()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Applies the specified scaling operation to the transformation matrix of this <see cref="T:System.Drawing.Graphics" /> by prepending it to the object's transformation matrix.</summary>
	/// <param name="sx">Scale factor in the x direction.</param>
	/// <param name="sy">Scale factor in the y direction.</param>
	public void ScaleTransform(float sx, float sy)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Applies the specified scaling operation to the transformation matrix of this <see cref="T:System.Drawing.Graphics" /> in the specified order.</summary>
	/// <param name="sx">Scale factor in the x direction.</param>
	/// <param name="sy">Scale factor in the y direction.</param>
	/// <param name="order">Member of the <see cref="T:System.Drawing.Drawing2D.MatrixOrder" /> enumeration that specifies whether the scaling operation is prepended or appended to the transformation matrix.</param>
	public void ScaleTransform(float sx, float sy, MatrixOrder order)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the clipping region of this <see cref="T:System.Drawing.Graphics" /> to the specified <see cref="T:System.Drawing.Drawing2D.GraphicsPath" />.</summary>
	/// <param name="path">
	///   <see cref="T:System.Drawing.Drawing2D.GraphicsPath" /> that represents the new clip region.</param>
	public void SetClip(GraphicsPath path)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the clipping region of this <see cref="T:System.Drawing.Graphics" /> to the result of the specified operation combining the current clip region and the specified <see cref="T:System.Drawing.Drawing2D.GraphicsPath" />.</summary>
	/// <param name="path">
	///   <see cref="T:System.Drawing.Drawing2D.GraphicsPath" /> to combine.</param>
	/// <param name="combineMode">Member of the <see cref="T:System.Drawing.Drawing2D.CombineMode" /> enumeration that specifies the combining operation to use.</param>
	public void SetClip(GraphicsPath path, CombineMode combineMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the clipping region of this <see cref="T:System.Drawing.Graphics" /> to the <see langword="Clip" /> property of the specified <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="g">
	///   <see cref="T:System.Drawing.Graphics" /> from which to take the new clip region.</param>
	public void SetClip(Graphics g)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the clipping region of this <see cref="T:System.Drawing.Graphics" /> to the result of the specified combining operation of the current clip region and the <see cref="P:System.Drawing.Graphics.Clip" /> property of the specified <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="g">
	///   <see cref="T:System.Drawing.Graphics" /> that specifies the clip region to combine.</param>
	/// <param name="combineMode">Member of the <see cref="T:System.Drawing.Drawing2D.CombineMode" /> enumeration that specifies the combining operation to use.</param>
	public void SetClip(Graphics g, CombineMode combineMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the clipping region of this <see cref="T:System.Drawing.Graphics" /> to the rectangle specified by a <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure that represents the new clip region.</param>
	public void SetClip(Rectangle rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the clipping region of this <see cref="T:System.Drawing.Graphics" /> to the result of the specified operation combining the current clip region and the rectangle specified by a <see cref="T:System.Drawing.Rectangle" /> structure.</summary>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.Rectangle" /> structure to combine.</param>
	/// <param name="combineMode">Member of the <see cref="T:System.Drawing.Drawing2D.CombineMode" /> enumeration that specifies the combining operation to use.</param>
	public void SetClip(Rectangle rect, CombineMode combineMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the clipping region of this <see cref="T:System.Drawing.Graphics" /> to the rectangle specified by a <see cref="T:System.Drawing.RectangleF" /> structure.</summary>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure that represents the new clip region.</param>
	public void SetClip(RectangleF rect)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the clipping region of this <see cref="T:System.Drawing.Graphics" /> to the result of the specified operation combining the current clip region and the rectangle specified by a <see cref="T:System.Drawing.RectangleF" /> structure.</summary>
	/// <param name="rect">
	///   <see cref="T:System.Drawing.RectangleF" /> structure to combine.</param>
	/// <param name="combineMode">Member of the <see cref="T:System.Drawing.Drawing2D.CombineMode" /> enumeration that specifies the combining operation to use.</param>
	public void SetClip(RectangleF rect, CombineMode combineMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the clipping region of this <see cref="T:System.Drawing.Graphics" /> to the result of the specified operation combining the current clip region and the specified <see cref="T:System.Drawing.Region" />.</summary>
	/// <param name="region">
	///   <see cref="T:System.Drawing.Region" /> to combine.</param>
	/// <param name="combineMode">Member from the <see cref="T:System.Drawing.Drawing2D.CombineMode" /> enumeration that specifies the combining operation to use.</param>
	public void SetClip(Region region, CombineMode combineMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Transforms an array of points from one coordinate space to another using the current world and page transformations of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="destSpace">Member of the <see cref="T:System.Drawing.Drawing2D.CoordinateSpace" /> enumeration that specifies the destination coordinate space.</param>
	/// <param name="srcSpace">Member of the <see cref="T:System.Drawing.Drawing2D.CoordinateSpace" /> enumeration that specifies the source coordinate space.</param>
	/// <param name="pts">Array of <see cref="T:System.Drawing.PointF" /> structures that represent the points to transform.</param>
	public void TransformPoints(CoordinateSpace destSpace, CoordinateSpace srcSpace, PointF[] pts)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Transforms an array of points from one coordinate space to another using the current world and page transformations of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="destSpace">Member of the <see cref="T:System.Drawing.Drawing2D.CoordinateSpace" /> enumeration that specifies the destination coordinate space.</param>
	/// <param name="srcSpace">Member of the <see cref="T:System.Drawing.Drawing2D.CoordinateSpace" /> enumeration that specifies the source coordinate space.</param>
	/// <param name="pts">Array of <see cref="T:System.Drawing.Point" /> structures that represents the points to transformation.</param>
	public void TransformPoints(CoordinateSpace destSpace, CoordinateSpace srcSpace, Point[] pts)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Translates the clipping region of this <see cref="T:System.Drawing.Graphics" /> by specified amounts in the horizontal and vertical directions.</summary>
	/// <param name="dx">The x-coordinate of the translation.</param>
	/// <param name="dy">The y-coordinate of the translation.</param>
	public void TranslateClip(int dx, int dy)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Translates the clipping region of this <see cref="T:System.Drawing.Graphics" /> by specified amounts in the horizontal and vertical directions.</summary>
	/// <param name="dx">The x-coordinate of the translation.</param>
	/// <param name="dy">The y-coordinate of the translation.</param>
	public void TranslateClip(float dx, float dy)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Changes the origin of the coordinate system by prepending the specified translation to the transformation matrix of this <see cref="T:System.Drawing.Graphics" />.</summary>
	/// <param name="dx">The x-coordinate of the translation.</param>
	/// <param name="dy">The y-coordinate of the translation.</param>
	public void TranslateTransform(float dx, float dy)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Changes the origin of the coordinate system by applying the specified translation to the transformation matrix of this <see cref="T:System.Drawing.Graphics" /> in the specified order.</summary>
	/// <param name="dx">The x-coordinate of the translation.</param>
	/// <param name="dy">The y-coordinate of the translation.</param>
	/// <param name="order">Member of the <see cref="T:System.Drawing.Drawing2D.MatrixOrder" /> enumeration that specifies whether the translation is prepended or appended to the transformation matrix.</param>
	public void TranslateTransform(float dx, float dy, MatrixOrder order)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
