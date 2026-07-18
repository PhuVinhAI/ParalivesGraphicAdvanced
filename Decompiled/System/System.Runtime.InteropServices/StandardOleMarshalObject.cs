using Unity;

namespace System.Runtime.InteropServices;

/// <summary>Replaces the standard common language runtime (CLR) free-threaded marshaler with the standard OLE STA marshaler.</summary>
[ComVisible(true)]
public class StandardOleMarshalObject : MarshalByRefObject
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.StandardOleMarshalObject" /> class.</summary>
	protected StandardOleMarshalObject()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
