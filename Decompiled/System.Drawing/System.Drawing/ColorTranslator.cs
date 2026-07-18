using Unity;

namespace System.Drawing;

/// <summary>Translates colors to and from GDI+ <see cref="T:System.Drawing.Color" /> structures. This class cannot be inherited.</summary>
public sealed class ColorTranslator
{
	internal ColorTranslator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Translates an HTML color representation to a GDI+ <see cref="T:System.Drawing.Color" /> structure.</summary>
	/// <param name="htmlColor">The string representation of the Html color to translate.</param>
	/// <returns>The <see cref="T:System.Drawing.Color" /> structure that represents the translated HTML color or <see cref="F:System.Drawing.Color.Empty" /> if <paramref name="htmlColor" /> is <see langword="null" />.</returns>
	/// <exception cref="T:System.Exception">
	///   <paramref name="htmlColor" /> is not a valid HTML color name.</exception>
	public static Color FromHtml(string htmlColor)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(Color);
	}

	/// <summary>Translates an OLE color value to a GDI+ <see cref="T:System.Drawing.Color" /> structure.</summary>
	/// <param name="oleColor">The OLE color to translate.</param>
	/// <returns>The <see cref="T:System.Drawing.Color" /> structure that represents the translated OLE color.</returns>
	public static Color FromOle(int oleColor)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(Color);
	}

	/// <summary>Translates a Windows color value to a GDI+ <see cref="T:System.Drawing.Color" /> structure.</summary>
	/// <param name="win32Color">The Windows color to translate.</param>
	/// <returns>The <see cref="T:System.Drawing.Color" /> structure that represents the translated Windows color.</returns>
	public static Color FromWin32(int win32Color)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(Color);
	}

	/// <summary>Translates the specified <see cref="T:System.Drawing.Color" /> structure to an HTML string color representation.</summary>
	/// <param name="c">The <see cref="T:System.Drawing.Color" /> structure to translate.</param>
	/// <returns>The string that represents the HTML color.</returns>
	public static string ToHtml(Color c)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Translates the specified <see cref="T:System.Drawing.Color" /> structure to an OLE color.</summary>
	/// <param name="c">The <see cref="T:System.Drawing.Color" /> structure to translate.</param>
	/// <returns>The OLE color value.</returns>
	public static int ToOle(Color c)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Translates the specified <see cref="T:System.Drawing.Color" /> structure to a Windows color.</summary>
	/// <param name="c">The <see cref="T:System.Drawing.Color" /> structure to translate.</param>
	/// <returns>The Windows color value.</returns>
	public static int ToWin32(Color c)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}
}
