using System.ComponentModel;
using Unity;

namespace System.Drawing.Printing;

/// <summary>Provides data for the <see cref="E:System.Drawing.Printing.PrintDocument.BeginPrint" /> and <see cref="E:System.Drawing.Printing.PrintDocument.EndPrint" /> events.</summary>
public class PrintEventArgs : CancelEventArgs
{
	/// <summary>Returns <see cref="F:System.Drawing.Printing.PrintAction.PrintToFile" /> in all cases.</summary>
	/// <returns>
	///   <see cref="F:System.Drawing.Printing.PrintAction.PrintToFile" /> in all cases.</returns>
	public PrintAction PrintAction
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PrintAction);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PrintEventArgs" /> class.</summary>
	public PrintEventArgs()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
