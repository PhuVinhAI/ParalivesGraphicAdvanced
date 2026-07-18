using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents the entry point method of an executable.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeEntryPointMethod : CodeMemberMethod
{
	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeEntryPointMethod" /> class.</summary>
	public CodeEntryPointMethod()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
