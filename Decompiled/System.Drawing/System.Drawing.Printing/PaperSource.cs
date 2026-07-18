using Unity;

namespace System.Drawing.Printing;

/// <summary>Specifies the paper tray from which the printer gets paper.</summary>
[Serializable]
public class PaperSource
{
	/// <summary>Gets the paper source.</summary>
	/// <returns>One of the <see cref="T:System.Drawing.Printing.PaperSourceKind" /> values.</returns>
	public PaperSourceKind Kind
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PaperSourceKind);
		}
	}

	/// <summary>Gets or sets the integer representing one of the <see cref="T:System.Drawing.Printing.PaperSourceKind" /> values or a custom value.</summary>
	/// <returns>The integer value representing one of the <see cref="T:System.Drawing.Printing.PaperSourceKind" /> values or a custom value.</returns>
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

	/// <summary>Gets or sets the name of the paper source.</summary>
	/// <returns>The name of the paper source.</returns>
	public string SourceName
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PaperSource" /> class.</summary>
	public PaperSource()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
