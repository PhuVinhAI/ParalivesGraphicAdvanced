using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a static constructor for a class.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeTypeConstructor : CodeMemberMethod
{
	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeConstructor" /> class.</summary>
	public CodeTypeConstructor()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
