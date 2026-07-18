using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Enables queuing support for the marked interface. This class cannot be inherited.</summary>
[ComVisible(false)]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, Inherited = true, AllowMultiple = true)]
public sealed class InterfaceQueuingAttribute : Attribute
{
	/// <summary>Gets or sets a value indicating whether queuing support is enabled.</summary>
	/// <returns>
	///   <see langword="true" /> if queuing support is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	public bool Enabled
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the name of the interface on which queuing is enabled.</summary>
	/// <returns>The name of the interface on which queuing is enabled.</returns>
	public string Interface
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

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.InterfaceQueuingAttribute" /> class setting the <see cref="P:System.EnterpriseServices.InterfaceQueuingAttribute.Enabled" /> and <see cref="P:System.EnterpriseServices.InterfaceQueuingAttribute.Interface" /> properties to their default values.</summary>
	public InterfaceQueuingAttribute()
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.InterfaceQueuingAttribute" /> class, optionally disabling queuing support.</summary>
	/// <param name="enabled">
	///   <see langword="true" /> to enable queuing support; otherwise, <see langword="false" />.</param>
	public InterfaceQueuingAttribute(bool enabled)
	{
	}
}
