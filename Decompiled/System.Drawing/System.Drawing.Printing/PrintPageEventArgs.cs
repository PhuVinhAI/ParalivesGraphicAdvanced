using Unity;

namespace System.Drawing.Printing;

/// <summary>Provides data for the <see cref="E:System.Drawing.Printing.PrintDocument.PrintPage" /> event.</summary>
public class PrintPageEventArgs : EventArgs
{
	/// <summary>Gets or sets a value indicating whether the print job should be canceled.</summary>
	/// <returns>
	///   <see langword="true" /> if the print job should be canceled; otherwise, <see langword="false" />.</returns>
	public bool Cancel
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the <see cref="T:System.Drawing.Graphics" /> used to paint the page.</summary>
	/// <returns>The <see cref="T:System.Drawing.Graphics" /> used to paint the page.</returns>
	public Graphics Graphics
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets a value indicating whether an additional page should be printed.</summary>
	/// <returns>
	///   <see langword="true" /> if an additional page should be printed; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	public bool HasMorePages
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the rectangular area that represents the portion of the page inside the margins.</summary>
	/// <returns>The rectangular area, measured in hundredths of an inch, that represents the portion of the page inside the margins.</returns>
	public Rectangle MarginBounds
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Rectangle);
		}
	}

	/// <summary>Gets the rectangular area that represents the total area of the page.</summary>
	/// <returns>The rectangular area that represents the total area of the page.</returns>
	public Rectangle PageBounds
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Rectangle);
		}
	}

	/// <summary>Gets the page settings for the current page.</summary>
	/// <returns>The page settings for the current page.</returns>
	public PageSettings PageSettings
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PrintPageEventArgs" /> class.</summary>
	/// <param name="graphics">The <see cref="T:System.Drawing.Graphics" /> used to paint the item.</param>
	/// <param name="marginBounds">The area between the margins.</param>
	/// <param name="pageBounds">The total area of the paper.</param>
	/// <param name="pageSettings">The <see cref="T:System.Drawing.Printing.PageSettings" /> for the page.</param>
	public PrintPageEventArgs(Graphics graphics, Rectangle marginBounds, Rectangle pageBounds, PageSettings pageSettings)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
