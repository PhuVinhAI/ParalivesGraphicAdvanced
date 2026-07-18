using System.Configuration;
using Unity;

namespace System.Security.Authentication.ExtendedProtection.Configuration;

/// <summary>The <see cref="T:System.Security.Authentication.ExtendedProtection.Configuration.ExtendedProtectionPolicyElement" /> class represents a configuration element for an <see cref="T:System.Security.Authentication.ExtendedProtection.ExtendedProtectionPolicy" />.</summary>
public sealed class ExtendedProtectionPolicyElement : ConfigurationElement
{
	/// <summary>Gets or sets the custom Service Provider Name (SPN) list used to match against a client's SPN for this configuration policy element.</summary>
	/// <returns>A collection that includes the custom SPN list used to match against a client's SPN.</returns>
	public ServiceNameElementCollection CustomServiceNames
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the policy enforcement value for this configuration policy element.</summary>
	/// <returns>One of the enumeration values that indicates when the extended protection policy should be enforced.</returns>
	public PolicyEnforcement PolicyEnforcement
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PolicyEnforcement);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the kind of protection enforced by the extended protection policy for this configuration policy element.</summary>
	/// <returns>A <see cref="T:System.Security.Authentication.ExtendedProtection.ProtectionScenario" /> value that indicates the kind of protection enforced by the policy.</returns>
	public ProtectionScenario ProtectionScenario
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ProtectionScenario);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Security.Authentication.ExtendedProtection.Configuration.ExtendedProtectionPolicyElement" /> class.</summary>
	public ExtendedProtectionPolicyElement()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>The <see cref="M:System.Security.Authentication.ExtendedProtection.Configuration.ExtendedProtectionPolicyElement.BuildPolicy" /> method builds a new <see cref="T:System.Security.Authentication.ExtendedProtection.ExtendedProtectionPolicy" /> instance based on the properties set on the <see cref="T:System.Security.Authentication.ExtendedProtection.Configuration.ExtendedProtectionPolicyElement" /> class.</summary>
	/// <returns>A new <see cref="T:System.Security.Authentication.ExtendedProtection.ExtendedProtectionPolicy" /> instance that represents the extended protection policy created.</returns>
	public ExtendedProtectionPolicy BuildPolicy()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
