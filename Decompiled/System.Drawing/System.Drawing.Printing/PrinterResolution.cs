using Unity;

namespace System.Drawing.Printing;

/// <summary>Represents the resolution supported by a printer.</summary>
[Serializable]
public class PrinterResolution
{
	/// <summary>Gets or sets the printer resolution.</summary>
	/// <returns>One of the <see cref="T:System.Drawing.Printing.PrinterResolutionKind" /> values.</returns>
	/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The value assigned is not a member of the <see cref="T:System.Drawing.Printing.PrinterResolutionKind" /> enumeration.</exception>
	public PrinterResolutionKind Kind
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PrinterResolutionKind);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the horizontal printer resolution, in dots per inch.</summary>
	/// <returns>The horizontal printer resolution, in dots per inch, if <see cref="P:System.Drawing.Printing.PrinterResolution.Kind" /> is set to <see cref="F:System.Drawing.Printing.PrinterResolutionKind.Custom" />; otherwise, a <see langword="dmPrintQuality" /> value.</returns>
	public int X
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

	/// <summary>Gets the vertical printer resolution, in dots per inch.</summary>
	/// <returns>The vertical printer resolution, in dots per inch.</returns>
	public int Y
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PrinterResolution" /> class.</summary>
	public PrinterResolution()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
