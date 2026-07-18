using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Drawing;

/// <summary>Defines a particular format for text, including font face, size, and style attributes. This class cannot be inherited.</summary>
[Serializable]
[Editor("System.Drawing.Design.FontEditor, System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
[TypeConverter(typeof(FontConverter))]
[ComVisible(true)]
public sealed class Font : MarshalByRefObject, ICloneable, IDisposable, ISerializable
{
	/// <summary>Gets a value that indicates whether this <see cref="T:System.Drawing.Font" /> is bold.</summary>
	/// <returns>
	///   <see langword="true" /> if this <see cref="T:System.Drawing.Font" /> is bold; otherwise, <see langword="false" />.</returns>
	public bool Bold
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the <see cref="T:System.Drawing.FontFamily" /> associated with this <see cref="T:System.Drawing.Font" />.</summary>
	/// <returns>The <see cref="T:System.Drawing.FontFamily" /> associated with this <see cref="T:System.Drawing.Font" />.</returns>
	public FontFamily FontFamily
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a byte value that specifies the GDI character set that this <see cref="T:System.Drawing.Font" /> uses.</summary>
	/// <returns>A byte value that specifies the GDI character set that this <see cref="T:System.Drawing.Font" /> uses. The default is 1.</returns>
	public byte GdiCharSet
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(byte);
		}
	}

	/// <summary>Gets a Boolean value that indicates whether this <see cref="T:System.Drawing.Font" /> is derived from a GDI vertical font.</summary>
	/// <returns>
	///   <see langword="true" /> if this <see cref="T:System.Drawing.Font" /> is derived from a GDI vertical font; otherwise, <see langword="false" />.</returns>
	public bool GdiVerticalFont
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the line spacing of this font.</summary>
	/// <returns>The line spacing, in pixels, of this font.</returns>
	public int Height
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets a value indicating whether the font is a member of <see cref="T:System.Drawing.SystemFonts" />.</summary>
	/// <returns>
	///   <see langword="true" /> if the font is a member of <see cref="T:System.Drawing.SystemFonts" />; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	public bool IsSystemFont
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value that indicates whether this font has the italic style applied.</summary>
	/// <returns>
	///   <see langword="true" /> to indicate this font has the italic style applied; otherwise, <see langword="false" />.</returns>
	public bool Italic
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the face name of this <see cref="T:System.Drawing.Font" />.</summary>
	/// <returns>A string representation of the face name of this <see cref="T:System.Drawing.Font" />.</returns>
	public string Name
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the name of the font originally specified.</summary>
	/// <returns>The string representing the name of the font originally specified.</returns>
	public string OriginalFontName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the em-size of this <see cref="T:System.Drawing.Font" /> measured in the units specified by the <see cref="P:System.Drawing.Font.Unit" /> property.</summary>
	/// <returns>The em-size of this <see cref="T:System.Drawing.Font" />.</returns>
	public float Size
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(float);
		}
	}

	/// <summary>Gets the em-size, in points, of this <see cref="T:System.Drawing.Font" />.</summary>
	/// <returns>The em-size, in points, of this <see cref="T:System.Drawing.Font" />.</returns>
	public float SizeInPoints
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(float);
		}
	}

	/// <summary>Gets a value that indicates whether this <see cref="T:System.Drawing.Font" /> specifies a horizontal line through the font.</summary>
	/// <returns>
	///   <see langword="true" /> if this <see cref="T:System.Drawing.Font" /> has a horizontal line through it; otherwise, <see langword="false" />.</returns>
	public bool Strikeout
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets style information for this <see cref="T:System.Drawing.Font" />.</summary>
	/// <returns>A <see cref="T:System.Drawing.FontStyle" /> enumeration that contains style information for this <see cref="T:System.Drawing.Font" />.</returns>
	public FontStyle Style
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(FontStyle);
		}
	}

	/// <summary>Gets the name of the system font if the <see cref="P:System.Drawing.Font.IsSystemFont" /> property returns <see langword="true" />.</summary>
	/// <returns>The name of the system font, if <see cref="P:System.Drawing.Font.IsSystemFont" /> returns <see langword="true" />; otherwise, an empty string ("").</returns>
	public string SystemFontName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value that indicates whether this <see cref="T:System.Drawing.Font" /> is underlined.</summary>
	/// <returns>
	///   <see langword="true" /> if this <see cref="T:System.Drawing.Font" /> is underlined; otherwise, <see langword="false" />.</returns>
	public bool Underline
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the unit of measure for this <see cref="T:System.Drawing.Font" />.</summary>
	/// <returns>A <see cref="T:System.Drawing.GraphicsUnit" /> that represents the unit of measure for this <see cref="T:System.Drawing.Font" />.</returns>
	public GraphicsUnit Unit
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(GraphicsUnit);
		}
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> that uses the specified existing <see cref="T:System.Drawing.Font" /> and <see cref="T:System.Drawing.FontStyle" /> enumeration.</summary>
	/// <param name="prototype">The existing <see cref="T:System.Drawing.Font" /> from which to create the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="newStyle">The <see cref="T:System.Drawing.FontStyle" /> to apply to the new <see cref="T:System.Drawing.Font" />. Multiple values of the <see cref="T:System.Drawing.FontStyle" /> enumeration can be combined with the <see langword="OR" /> operator.</param>
	public Font(Font prototype, FontStyle newStyle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size.</summary>
	/// <param name="family">The <see cref="T:System.Drawing.FontFamily" /> of the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size, in points, of the new font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	public Font(FontFamily family, float emSize)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size and style.</summary>
	/// <param name="family">The <see cref="T:System.Drawing.FontFamily" /> of the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size, in points, of the new font.</param>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> of the new font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="family" /> is <see langword="null" />.</exception>
	public Font(FontFamily family, float emSize, FontStyle style)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size, style, and unit.</summary>
	/// <param name="family">The <see cref="T:System.Drawing.FontFamily" /> of the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size of the new font in the units specified by the <paramref name="unit" /> parameter.</param>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> of the new font.</param>
	/// <param name="unit">The <see cref="T:System.Drawing.GraphicsUnit" /> of the new font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="family" /> is <see langword="null" />.</exception>
	public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size, style, unit, and character set.</summary>
	/// <param name="family">The <see cref="T:System.Drawing.FontFamily" /> of the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size of the new font in the units specified by the <paramref name="unit" /> parameter.</param>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> of the new font.</param>
	/// <param name="unit">The <see cref="T:System.Drawing.GraphicsUnit" /> of the new font.</param>
	/// <param name="gdiCharSet">A <see cref="T:System.Byte" /> that specifies a  
	///  GDI character set to use for the new font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="family" /> is <see langword="null" />.</exception>
	public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size, style, unit, and character set.</summary>
	/// <param name="family">The <see cref="T:System.Drawing.FontFamily" /> of the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size of the new font in the units specified by the <paramref name="unit" /> parameter.</param>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> of the new font.</param>
	/// <param name="unit">The <see cref="T:System.Drawing.GraphicsUnit" /> of the new font.</param>
	/// <param name="gdiCharSet">A <see cref="T:System.Byte" /> that specifies a  
	///  GDI character set to use for this font.</param>
	/// <param name="gdiVerticalFont">A Boolean value indicating whether the new font is derived from a GDI vertical font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="family" /> is <see langword="null" /></exception>
	public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet, bool gdiVerticalFont)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size and unit. Sets the style to <see cref="F:System.Drawing.FontStyle.Regular" />.</summary>
	/// <param name="family">The <see cref="T:System.Drawing.FontFamily" /> of the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size of the new font in the units specified by the <paramref name="unit" /> parameter.</param>
	/// <param name="unit">The <see cref="T:System.Drawing.GraphicsUnit" /> of the new font.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="family" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	public Font(FontFamily family, float emSize, GraphicsUnit unit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size.</summary>
	/// <param name="familyName">A string representation of the <see cref="T:System.Drawing.FontFamily" /> for the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size, in points, of the new font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity or is not a valid number.</exception>
	public Font(string familyName, float emSize)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size and style.</summary>
	/// <param name="familyName">A string representation of the <see cref="T:System.Drawing.FontFamily" /> for the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size, in points, of the new font.</param>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> of the new font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	public Font(string familyName, float emSize, FontStyle style)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size, style, and unit.</summary>
	/// <param name="familyName">A string representation of the <see cref="T:System.Drawing.FontFamily" /> for the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size of the new font in the units specified by the <paramref name="unit" /> parameter.</param>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> of the new font.</param>
	/// <param name="unit">The <see cref="T:System.Drawing.GraphicsUnit" /> of the new font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity or is not a valid number.</exception>
	public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size, style, unit, and character set.</summary>
	/// <param name="familyName">A string representation of the <see cref="T:System.Drawing.FontFamily" /> for the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size of the new font in the units specified by the <paramref name="unit" /> parameter.</param>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> of the new font.</param>
	/// <param name="unit">The <see cref="T:System.Drawing.GraphicsUnit" /> of the new font.</param>
	/// <param name="gdiCharSet">A <see cref="T:System.Byte" /> that specifies a GDI character set to use for this font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using the specified size, style, unit, and character set.</summary>
	/// <param name="familyName">A string representation of the <see cref="T:System.Drawing.FontFamily" /> for the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size of the new font in the units specified by the <paramref name="unit" /> parameter.</param>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> of the new font.</param>
	/// <param name="unit">The <see cref="T:System.Drawing.GraphicsUnit" /> of the new font.</param>
	/// <param name="gdiCharSet">A <see cref="T:System.Byte" /> that specifies a GDI character set to use for this font.</param>
	/// <param name="gdiVerticalFont">A Boolean value indicating whether the new <see cref="T:System.Drawing.Font" /> is derived from a GDI vertical font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet, bool gdiVerticalFont)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.Font" /> using a specified size and unit. The style is set to <see cref="F:System.Drawing.FontStyle.Regular" />.</summary>
	/// <param name="familyName">A string representation of the <see cref="T:System.Drawing.FontFamily" /> for the new <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="emSize">The em-size of the new font in the units specified by the <paramref name="unit" /> parameter.</param>
	/// <param name="unit">The <see cref="T:System.Drawing.GraphicsUnit" /> of the new font.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="emSize" /> is less than or equal to 0, evaluates to infinity, or is not a valid number.</exception>
	public Font(string familyName, float emSize, GraphicsUnit unit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates an exact copy of this <see cref="T:System.Drawing.Font" />.</summary>
	/// <returns>The <see cref="T:System.Drawing.Font" /> this method creates, cast as an <see cref="T:System.Object" />.</returns>
	public object Clone()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Releases all resources used by this <see cref="T:System.Drawing.Font" />.</summary>
	public void Dispose()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a <see cref="T:System.Drawing.Font" /> from the specified Windows handle to a device context.</summary>
	/// <param name="hdc">A handle to a device context.</param>
	/// <returns>The <see cref="T:System.Drawing.Font" /> this method creates.</returns>
	/// <exception cref="T:System.ArgumentException">The font for the specified device context is not a TrueType font.</exception>
	public static Font FromHdc(IntPtr hdc)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a <see cref="T:System.Drawing.Font" /> from the specified Windows handle.</summary>
	/// <param name="hfont">A Windows handle to a GDI font.</param>
	/// <returns>The <see cref="T:System.Drawing.Font" /> this method creates.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="hfont" /> points to an object that is not a TrueType font.</exception>
	public static Font FromHfont(IntPtr hfont)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a <see cref="T:System.Drawing.Font" /> from the specified GDI logical font (LOGFONT) structure.</summary>
	/// <param name="lf">An <see cref="T:System.Object" /> that represents the GDI <see langword="LOGFONT" /> structure from which to create the <see cref="T:System.Drawing.Font" />.</param>
	/// <returns>The <see cref="T:System.Drawing.Font" /> that this method creates.</returns>
	public static Font FromLogFont(object lf)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a <see cref="T:System.Drawing.Font" /> from the specified GDI logical font (LOGFONT) structure.</summary>
	/// <param name="lf">An <see cref="T:System.Object" /> that represents the GDI <see langword="LOGFONT" /> structure from which to create the <see cref="T:System.Drawing.Font" />.</param>
	/// <param name="hdc">A handle to a device context that contains additional information about the <paramref name="lf" /> structure.</param>
	/// <returns>The <see cref="T:System.Drawing.Font" /> that this method creates.</returns>
	/// <exception cref="T:System.ArgumentException">The font is not a TrueType font.</exception>
	public static Font FromLogFont(object lf, IntPtr hdc)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns the line spacing, in pixels, of this font.</summary>
	/// <returns>The line spacing, in pixels, of this font.</returns>
	public float GetHeight()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(float);
	}

	/// <summary>Returns the line spacing, in the current unit of a specified <see cref="T:System.Drawing.Graphics" />, of this font.</summary>
	/// <param name="graphics">A <see cref="T:System.Drawing.Graphics" /> that holds the vertical resolution, in dots per inch, of the display device as well as settings for page unit and page scale.</param>
	/// <returns>The line spacing, in pixels, of this font.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="graphics" /> is <see langword="null" />.</exception>
	public float GetHeight(Graphics graphics)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(float);
	}

	/// <summary>Returns the height, in pixels, of this <see cref="T:System.Drawing.Font" /> when drawn to a device with the specified vertical resolution.</summary>
	/// <param name="dpi">The vertical resolution, in dots per inch, used to calculate the height of the font.</param>
	/// <returns>The height, in pixels, of this <see cref="T:System.Drawing.Font" />.</returns>
	public float GetHeight(float dpi)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(float);
	}

	/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
	/// <param name="si">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
	/// <param name="context">The destination (see <see cref="T:System.Runtime.Serialization.StreamingContext" />) for this serialization.</param>
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns a handle to this <see cref="T:System.Drawing.Font" />.</summary>
	/// <returns>A Windows handle to this <see cref="T:System.Drawing.Font" />.</returns>
	/// <exception cref="T:System.ComponentModel.Win32Exception">The operation was unsuccessful.</exception>
	public IntPtr ToHfont()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(IntPtr);
	}

	/// <summary>Creates a GDI logical font (LOGFONT) structure from this <see cref="T:System.Drawing.Font" />.</summary>
	/// <param name="logFont">An <see cref="T:System.Object" /> to represent the <see langword="LOGFONT" /> structure that this method creates.</param>
	public void ToLogFont(object logFont)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a GDI logical font (LOGFONT) structure from this <see cref="T:System.Drawing.Font" />.</summary>
	/// <param name="logFont">An <see cref="T:System.Object" /> to represent the <see langword="LOGFONT" /> structure that this method creates.</param>
	/// <param name="graphics">A <see cref="T:System.Drawing.Graphics" /> that provides additional information for the <see langword="LOGFONT" /> structure.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="graphics" /> is <see langword="null" />.</exception>
	public void ToLogFont(object logFont, Graphics graphics)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
