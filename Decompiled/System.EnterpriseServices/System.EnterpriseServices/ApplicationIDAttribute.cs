using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Specifies the application ID (as a GUID) for this assembly. This class cannot be inherited.</summary>
[AttributeUsage(AttributeTargets.Assembly, Inherited = true)]
[ComVisible(false)]
public sealed class ApplicationIDAttribute : Attribute
{
	/// <summary>Gets the GUID of the COM+ application.</summary>
	/// <returns>The GUID representing the COM+ application.</returns>
	public Guid Value
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.ApplicationIDAttribute" /> class specifying the GUID representing the application ID for the COM+ application.</summary>
	/// <param name="guid">The GUID associated with the COM+ application.</param>
	public ApplicationIDAttribute(string guid)
	{
	}
}
