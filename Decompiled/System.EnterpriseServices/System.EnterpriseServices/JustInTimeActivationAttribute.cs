using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Turns just-in-time (JIT) activation on or off. This class cannot be inherited.</summary>
[ComVisible(false)]
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public sealed class JustInTimeActivationAttribute : Attribute
{
	/// <summary>Gets the value of the <see cref="T:System.EnterpriseServices.JustInTimeActivationAttribute" /> setting.</summary>
	/// <returns>
	///   <see langword="true" /> if JIT activation is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	public bool Value
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.JustInTimeActivationAttribute" /> class. The default constructor enables just-in-time (JIT) activation.</summary>
	public JustInTimeActivationAttribute()
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.JustInTimeActivationAttribute" /> class, optionally allowing the disabling of just-in-time (JIT) activation by passing <see langword="false" /> as the parameter.</summary>
	/// <param name="val">
	///   <see langword="true" /> to enable JIT activation; otherwise, <see langword="false" />.</param>
	public JustInTimeActivationAttribute(bool val)
	{
	}
}
