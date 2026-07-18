using System.Drawing.Text;
using Unity;

namespace System.Drawing;

/// <summary>Defines a group of type faces having a similar basic design and certain variations in styles. This class cannot be inherited.</summary>
public sealed class FontFamily : MarshalByRefObject, IDisposable
{
	/// <summary>Returns an array that contains all the <see cref="T:System.Drawing.FontFamily" /> objects associated with the current graphics context.</summary>
	/// <returns>An array of <see cref="T:System.Drawing.FontFamily" /> objects associated with the current graphics context.</returns>
	public static FontFamily[] Families
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a generic monospace <see cref="T:System.Drawing.FontFamily" />.</summary>
	/// <returns>A <see cref="T:System.Drawing.FontFamily" /> that represents a generic monospace font.</returns>
	public static FontFamily GenericMonospace
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a generic sans serif <see cref="T:System.Drawing.FontFamily" /> object.</summary>
	/// <returns>A <see cref="T:System.Drawing.FontFamily" /> object that represents a generic sans serif font.</returns>
	public static FontFamily GenericSansSerif
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a generic serif <see cref="T:System.Drawing.FontFamily" />.</summary>
	/// <returns>A <see cref="T:System.Drawing.FontFamily" /> that represents a generic serif font.</returns>
	public static FontFamily GenericSerif
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the name of this <see cref="T:System.Drawing.FontFamily" />.</summary>
	/// <returns>A <see cref="T:System.String" /> that represents the name of this <see cref="T:System.Drawing.FontFamily" />.</returns>
	public string Name
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.FontFamily" /> from the specified generic font family.</summary>
	/// <param name="genericFamily">The <see cref="T:System.Drawing.Text.GenericFontFamilies" /> from which to create the new <see cref="T:System.Drawing.FontFamily" />.</param>
	public FontFamily(GenericFontFamilies genericFamily)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.FontFamily" /> with the specified name.</summary>
	/// <param name="name">The name of the new <see cref="T:System.Drawing.FontFamily" />.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="name" /> is an empty string ("").  
	/// -or-  
	/// <paramref name="name" /> specifies a font that is not installed on the computer running the application.  
	/// -or-  
	/// <paramref name="name" /> specifies a font that is not a TrueType font.</exception>
	public FontFamily(string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.FontFamily" /> in the specified <see cref="T:System.Drawing.Text.FontCollection" /> with the specified name.</summary>
	/// <param name="name">A <see cref="T:System.String" /> that represents the name of the new <see cref="T:System.Drawing.FontFamily" />.</param>
	/// <param name="fontCollection">The <see cref="T:System.Drawing.Text.FontCollection" /> that contains this <see cref="T:System.Drawing.FontFamily" />.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="name" /> is an empty string ("").  
	/// -or-  
	/// <paramref name="name" /> specifies a font that is not installed on the computer running the application.  
	/// -or-  
	/// <paramref name="name" /> specifies a font that is not a TrueType font.</exception>
	public FontFamily(string name, FontCollection fontCollection)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Releases all resources used by this <see cref="T:System.Drawing.FontFamily" />.</summary>
	public void Dispose()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns the cell ascent, in design units, of the <see cref="T:System.Drawing.FontFamily" /> of the specified style.</summary>
	/// <param name="style">A <see cref="T:System.Drawing.FontStyle" /> that contains style information for the font.</param>
	/// <returns>The cell ascent for this <see cref="T:System.Drawing.FontFamily" /> that uses the specified <see cref="T:System.Drawing.FontStyle" />.</returns>
	public int GetCellAscent(FontStyle style)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Returns the cell descent, in design units, of the <see cref="T:System.Drawing.FontFamily" /> of the specified style.</summary>
	/// <param name="style">A <see cref="T:System.Drawing.FontStyle" /> that contains style information for the font.</param>
	/// <returns>The cell descent metric for this <see cref="T:System.Drawing.FontFamily" /> that uses the specified <see cref="T:System.Drawing.FontStyle" />.</returns>
	public int GetCellDescent(FontStyle style)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Gets the height, in font design units, of the em square for the specified style.</summary>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> for which to get the em height.</param>
	/// <returns>The height of the em square.</returns>
	public int GetEmHeight(FontStyle style)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Returns an array that contains all the <see cref="T:System.Drawing.FontFamily" /> objects available for the specified graphics context.</summary>
	/// <param name="graphics">The <see cref="T:System.Drawing.Graphics" /> object from which to return <see cref="T:System.Drawing.FontFamily" /> objects.</param>
	/// <returns>An array of <see cref="T:System.Drawing.FontFamily" /> objects available for the specified <see cref="T:System.Drawing.Graphics" /> object.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="graphics" /> is <see langword="null" />.</exception>
	[Obsolete("Do not use method GetFamilies, use property Families instead")]
	public static FontFamily[] GetFamilies(Graphics graphics)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns the line spacing, in design units, of the <see cref="T:System.Drawing.FontFamily" /> of the specified style. The line spacing is the vertical distance between the base lines of two consecutive lines of text.</summary>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> to apply.</param>
	/// <returns>The distance between two consecutive lines of text.</returns>
	public int GetLineSpacing(FontStyle style)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Returns the name, in the specified language, of this <see cref="T:System.Drawing.FontFamily" />.</summary>
	/// <param name="language">The language in which the name is returned.</param>
	/// <returns>A <see cref="T:System.String" /> that represents the name, in the specified language, of this <see cref="T:System.Drawing.FontFamily" />.</returns>
	public string GetName(int language)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Indicates whether the specified <see cref="T:System.Drawing.FontStyle" /> enumeration is available.</summary>
	/// <param name="style">The <see cref="T:System.Drawing.FontStyle" /> to test.</param>
	/// <returns>
	///   <see langword="true" /> if the specified <see cref="T:System.Drawing.FontStyle" /> is available; otherwise, <see langword="false" />.</returns>
	public bool IsStyleAvailable(FontStyle style)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}
}
