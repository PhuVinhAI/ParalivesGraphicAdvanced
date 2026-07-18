using System.Collections;
using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Provides a common base class for most Code Document Object Model (CodeDOM) objects.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeObject
{
	/// <summary>Gets the user-definable data for the current object.</summary>
	/// <returns>An <see cref="T:System.Collections.IDictionary" /> containing user data for the current object.</returns>
	public IDictionary UserData
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeObject" /> class.</summary>
	public CodeObject()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
