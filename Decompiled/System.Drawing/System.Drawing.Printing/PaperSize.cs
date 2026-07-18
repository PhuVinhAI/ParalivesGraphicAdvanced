using Unity;

namespace System.Drawing.Printing;

/// <summary>Specifies the size of a piece of paper.</summary>
[Serializable]
public class PaperSize
{
	/// <summary>Gets or sets the height of the paper, in hundredths of an inch.</summary>
	/// <returns>The height of the paper, in hundredths of an inch.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Drawing.Printing.PaperSize.Kind" /> property is not set to <see cref="F:System.Drawing.Printing.PaperKind.Custom" />.</exception>
	public int Height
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

	/// <summary>Gets the type of paper.</summary>
	/// <returns>One of the <see cref="T:System.Drawing.Printing.PaperKind" /> values.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Drawing.Printing.PaperSize.Kind" /> property is not set to <see cref="F:System.Drawing.Printing.PaperKind.Custom" />.</exception>
	public PaperKind Kind
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PaperKind);
		}
	}

	/// <summary>Gets or sets the name of the type of paper.</summary>
	/// <returns>The name of the type of paper.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Drawing.Printing.PaperSize.Kind" /> property is not set to <see cref="F:System.Drawing.Printing.PaperKind.Custom" />.</exception>
	public string PaperName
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

	/// <summary>Gets or sets an integer representing one of the <see cref="T:System.Drawing.Printing.PaperSize" /> values or a custom value.</summary>
	/// <returns>An integer representing one of the <see cref="T:System.Drawing.Printing.PaperSize" /> values, or a custom value.</returns>
	public int RawKind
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

	/// <summary>Gets or sets the width of the paper, in hundredths of an inch.</summary>
	/// <returns>The width of the paper, in hundredths of an inch.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Drawing.Printing.PaperSize.Kind" /> property is not set to <see cref="F:System.Drawing.Printing.PaperKind.Custom" />.</exception>
	public int Width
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PaperSize" /> class.</summary>
	public PaperSize()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PaperSize" /> class.</summary>
	/// <param name="name">The name of the paper.</param>
	/// <param name="width">The width of the paper, in hundredths of an inch.</param>
	/// <param name="height">The height of the paper, in hundredths of an inch.</param>
	public PaperSize(string name, int width, int height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
