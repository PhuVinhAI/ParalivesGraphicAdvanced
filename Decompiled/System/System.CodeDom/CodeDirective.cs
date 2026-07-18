using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Serves as the base class for code directive classes.</summary>
[Serializable]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class CodeDirective : CodeObject
{
	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDirective" /> class.</summary>
	public CodeDirective()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
