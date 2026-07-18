using Unity;

namespace System.Drawing.Text;

/// <summary>Provides a collection of font families built from font files that are provided by the client application.</summary>
public sealed class PrivateFontCollection : FontCollection
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Text.PrivateFontCollection" /> class.</summary>
	public PrivateFontCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a font from the specified file to this <see cref="T:System.Drawing.Text.PrivateFontCollection" />.</summary>
	/// <param name="filename">A <see cref="T:System.String" /> that contains the file name of the font to add.</param>
	/// <exception cref="T:System.IO.FileNotFoundException">The specified font is not supported or the font file cannot be found.</exception>
	public void AddFontFile(string filename)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a font contained in system memory to this <see cref="T:System.Drawing.Text.PrivateFontCollection" />.</summary>
	/// <param name="memory">The memory address of the font to add.</param>
	/// <param name="length">The memory length of the font to add.</param>
	public void AddMemoryFont(IntPtr memory, int length)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
