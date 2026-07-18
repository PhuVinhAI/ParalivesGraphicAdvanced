using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Accesses a shared property. This class cannot be inherited.</summary>
[ComVisible(false)]
public sealed class SharedProperty
{
	/// <summary>Gets or sets the value of the shared property.</summary>
	/// <returns>The value of the shared property.</returns>
	public object Value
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

	internal SharedProperty()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
