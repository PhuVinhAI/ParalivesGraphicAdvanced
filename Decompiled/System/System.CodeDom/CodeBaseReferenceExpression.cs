using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a reference to the base class.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeBaseReferenceExpression : CodeExpression
{
	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeBaseReferenceExpression" /> class.</summary>
	public CodeBaseReferenceExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
