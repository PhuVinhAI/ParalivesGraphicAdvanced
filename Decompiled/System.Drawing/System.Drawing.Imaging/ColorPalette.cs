using Unity;

namespace System.Drawing.Imaging;

/// <summary>Defines an array of colors that make up a color palette. The colors are 32-bit ARGB colors. Not inheritable.</summary>
public sealed class ColorPalette
{
	/// <summary>Gets an array of <see cref="T:System.Drawing.Color" /> structures.</summary>
	/// <returns>The array of <see cref="T:System.Drawing.Color" /> structure that make up this <see cref="T:System.Drawing.Imaging.ColorPalette" />.</returns>
	public Color[] Entries
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value that specifies how to interpret the color information in the array of colors.</summary>
	/// <returns>The following flag values are valid:  
	///  0x00000001 The color values in the array contain alpha information.  
	///  0x00000002 The colors in the array are grayscale values.  
	///  0x00000004 The colors in the array are halftone values.</returns>
	public int Flags
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	internal ColorPalette()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
