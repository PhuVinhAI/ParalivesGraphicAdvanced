using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Specifies whether components in the assembly run in the creator's process or in a system process.</summary>
[AttributeUsage(AttributeTargets.Assembly, Inherited = true)]
[ComVisible(false)]
public sealed class ApplicationActivationAttribute : Attribute
{
	/// <summary>This property is not supported in the current version.</summary>
	/// <returns>This property is not supported in the current version.</returns>
	public string SoapMailbox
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

	/// <summary>Gets or sets a value representing a virtual root on the Web for the COM+ application.</summary>
	/// <returns>The virtual root on the Web for the COM+ application.</returns>
	public string SoapVRoot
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

	/// <summary>Gets the specified <see cref="T:System.EnterpriseServices.ActivationOption" /> value.</summary>
	/// <returns>One of the <see cref="T:System.EnterpriseServices.ActivationOption" /> values, either <see langword="Library" /> or <see langword="Server" />.</returns>
	public ActivationOption Value
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ActivationOption);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.ApplicationActivationAttribute" /> class, setting the specified <see cref="T:System.EnterpriseServices.ActivationOption" /> value.</summary>
	/// <param name="opt">One of the <see cref="T:System.EnterpriseServices.ActivationOption" /> values.</param>
	public ApplicationActivationAttribute(ActivationOption opt)
	{
	}
}
