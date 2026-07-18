using Unity;

namespace System.Drawing.Printing;

/// <summary>Provides data for the <see cref="E:System.Drawing.Printing.PrintDocument.QueryPageSettings" /> event.</summary>
public class QueryPageSettingsEventArgs : PrintEventArgs
{
	/// <summary>Gets or sets the page settings for the page to be printed.</summary>
	/// <returns>The page settings for the page to be printed.</returns>
	public PageSettings PageSettings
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.QueryPageSettingsEventArgs" /> class.</summary>
	/// <param name="pageSettings">The page settings for the page to be printed.</param>
	public QueryPageSettingsEventArgs(PageSettings pageSettings)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
