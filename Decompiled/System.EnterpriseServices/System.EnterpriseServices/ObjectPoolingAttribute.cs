using System.Collections;
using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Enables and configures object pooling for a component. This class cannot be inherited.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
[ComVisible(false)]
public sealed class ObjectPoolingAttribute : Attribute
{
	/// <summary>Gets or sets the length of time to wait for an object to become available in the pool before throwing an exception. This value is in milliseconds.</summary>
	/// <returns>The time-out value in milliseconds.</returns>
	public int CreationTimeout
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value that indicates whether object pooling is enabled.</summary>
	/// <returns>
	///   <see langword="true" /> if object pooling is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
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

	/// <summary>Gets or sets the value for the maximum size of the pool.</summary>
	/// <returns>The maximum number of objects in the pool.</returns>
	public int MaxPoolSize
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the value for the minimum size of the pool.</summary>
	/// <returns>The minimum number of objects in the pool.</returns>
	public int MinPoolSize
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.ObjectPoolingAttribute" /> class and sets the <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.Enabled" />, <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.MaxPoolSize" />, <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.MinPoolSize" />, and <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.CreationTimeout" /> properties to their default values.</summary>
	public ObjectPoolingAttribute()
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.ObjectPoolingAttribute" /> class and sets the <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.Enabled" /> property.</summary>
	/// <param name="enable">
	///   <see langword="true" /> to enable object pooling; otherwise, <see langword="false" />.</param>
	public ObjectPoolingAttribute(bool enable)
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.ObjectPoolingAttribute" /> class and sets the <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.Enabled" />, <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.MaxPoolSize" />, and <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.MinPoolSize" /> properties.</summary>
	/// <param name="enable">
	///   <see langword="true" /> to enable object pooling; otherwise, <see langword="false" />.</param>
	/// <param name="minPoolSize">The minimum pool size.</param>
	/// <param name="maxPoolSize">The maximum pool size.</param>
	public ObjectPoolingAttribute(bool enable, int minPoolSize, int maxPoolSize)
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.ObjectPoolingAttribute" /> class and sets the <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.MaxPoolSize" /> and <see cref="P:System.EnterpriseServices.ObjectPoolingAttribute.MinPoolSize" /> properties.</summary>
	/// <param name="minPoolSize">The minimum pool size.</param>
	/// <param name="maxPoolSize">The maximum pool size.</param>
	public ObjectPoolingAttribute(int minPoolSize, int maxPoolSize)
	{
	}

	/// <summary>Called internally by the .NET Framework infrastructure while installing and configuring assemblies in the COM+ catalog.</summary>
	/// <param name="info">A hash table that contains internal objects referenced by internal keys.</param>
	/// <returns>
	///   <see langword="true" /> if the method has made changes.</returns>
	public bool AfterSaveChanges(Hashtable info)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Called internally by the .NET Framework infrastructure while applying the <see cref="T:System.EnterpriseServices.ObjectPoolingAttribute" /> class attribute to a serviced component.</summary>
	/// <param name="info">A hash table that contains an internal object to which object pooling properties are applied, referenced by an internal key.</param>
	/// <returns>
	///   <see langword="true" /> if the method has made changes; otherwise, <see langword="false" />.</returns>
	public bool Apply(Hashtable info)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Called internally by the .NET Framework infrastructure while installing and configuring assemblies in the COM+ catalog.</summary>
	/// <param name="s">A string generated by the .NET Framework infrastructure that is checked for a special value that indicates a serviced component.</param>
	/// <returns>
	///   <see langword="true" /> if the attribute is applied to a serviced component class.</returns>
	public bool IsValidTarget(string s)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}
}
