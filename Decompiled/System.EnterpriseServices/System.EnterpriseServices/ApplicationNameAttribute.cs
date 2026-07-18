using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Specifies the name of the COM+ application to be used for the install of the components in the assembly. This class cannot be inherited.</summary>
[ComVisible(false)]
[AttributeUsage(AttributeTargets.Assembly, Inherited = true)]
public sealed class ApplicationNameAttribute : Attribute
{
	/// <summary>Gets a value indicating the name of the COM+ application that contains the components in the assembly.</summary>
	/// <returns>The name of the COM+ application.</returns>
	public string Value
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.ApplicationNameAttribute" /> class, specifying the name of the COM+ application to be used for the install of the components.</summary>
	/// <param name="name">The name of the COM+ application.</param>
	public ApplicationNameAttribute(string name)
	{
	}
}
