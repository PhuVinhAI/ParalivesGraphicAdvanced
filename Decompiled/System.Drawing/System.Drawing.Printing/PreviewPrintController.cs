using Unity;

namespace System.Drawing.Printing;

/// <summary>Specifies a print controller that displays a document on a screen as a series of images.</summary>
public class PreviewPrintController : PrintController
{
	/// <summary>Gets a value indicating whether this controller is used for print preview.</summary>
	/// <returns>
	///   <see langword="true" /> in all cases.</returns>
	public override bool IsPreview
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets or sets a value indicating whether to use anti-aliasing when displaying the print preview.</summary>
	/// <returns>
	///   <see langword="true" /> if the print preview uses anti-aliasing; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	public virtual bool UseAntiAlias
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PreviewPrintController" /> class.</summary>
	public PreviewPrintController()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Captures the pages of a document as a series of images.</summary>
	/// <returns>An array of type <see cref="T:System.Drawing.Printing.PreviewPageInfo" /> that contains the pages of a <see cref="T:System.Drawing.Printing.PrintDocument" /> as a series of images.</returns>
	public PreviewPageInfo[] GetPreviewPageInfo()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Completes the control sequence that determines when and how to preview a page in a print document.</summary>
	/// <param name="document">A <see cref="T:System.Drawing.Printing.PrintDocument" /> that represents the document being previewed.</param>
	/// <param name="e">A <see cref="T:System.Drawing.Printing.PrintPageEventArgs" /> that contains data about how to preview a page in the print document.</param>
	public override void OnEndPage(PrintDocument document, PrintPageEventArgs e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Completes the control sequence that determines when and how to preview a print document.</summary>
	/// <param name="document">A <see cref="T:System.Drawing.Printing.PrintDocument" /> that represents the document being previewed.</param>
	/// <param name="e">A <see cref="T:System.Drawing.Printing.PrintEventArgs" /> that contains data about how to preview the print document.</param>
	public override void OnEndPrint(PrintDocument document, PrintEventArgs e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Begins the control sequence that determines when and how to preview a page in a print document.</summary>
	/// <param name="document">A <see cref="T:System.Drawing.Printing.PrintDocument" /> that represents the document being previewed.</param>
	/// <param name="e">A <see cref="T:System.Drawing.Printing.PrintPageEventArgs" /> that contains data about how to preview a page in the print document. Initially, the <see cref="P:System.Drawing.Printing.PrintPageEventArgs.Graphics" /> property of this parameter will be <see langword="null" />. The value returned from this method will be used to set this property.</param>
	/// <returns>A <see cref="T:System.Drawing.Graphics" /> that represents a page from a <see cref="T:System.Drawing.Printing.PrintDocument" />.</returns>
	public override Graphics OnStartPage(PrintDocument document, PrintPageEventArgs e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Begins the control sequence that determines when and how to preview a print document.</summary>
	/// <param name="document">A <see cref="T:System.Drawing.Printing.PrintDocument" /> that represents the document being previewed.</param>
	/// <param name="e">A <see cref="T:System.Drawing.Printing.PrintEventArgs" /> that contains data about how to print the document.</param>
	/// <exception cref="T:System.Drawing.Printing.InvalidPrinterException">The printer named in the <see cref="P:System.Drawing.Printing.PrinterSettings.PrinterName" /> property does not exist.</exception>
	public override void OnStartPrint(PrintDocument document, PrintEventArgs e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
