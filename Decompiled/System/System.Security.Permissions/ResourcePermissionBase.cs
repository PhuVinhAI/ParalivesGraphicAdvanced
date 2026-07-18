using Unity;

namespace System.Security.Permissions;

/// <summary>Allows control of code access security permissions.</summary>
[Serializable]
[SecurityPermission(SecurityAction.InheritanceDemand, ControlEvidence = true, ControlPolicy = true)]
public abstract class ResourcePermissionBase : CodeAccessPermission, IUnrestrictedPermission
{
	/// <summary>Specifies the character to be used to represent the any wildcard character.</summary>
	public const string Any = "*";

	/// <summary>Specifies the character to be used to represent a local reference.</summary>
	public const string Local = ".";

	/// <summary>Gets or sets an enumeration value that describes the types of access that you are giving the resource.</summary>
	/// <returns>An enumeration value that is derived from <see cref="T:System.Type" /> and describes the types of access that you are giving the resource.</returns>
	/// <exception cref="T:System.ArgumentNullException">The property value is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">The property value is not an enumeration value.</exception>
	protected Type PermissionAccessType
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

	/// <summary>Gets or sets an array of strings that identify the resource you are protecting.</summary>
	/// <returns>An array of strings that identify the resource you are trying to protect.</returns>
	/// <exception cref="T:System.ArgumentNullException">The property value is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">The length of the array is 0.</exception>
	protected string[] TagNames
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Security.Permissions.ResourcePermissionBase" /> class.</summary>
	protected ResourcePermissionBase()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Security.Permissions.ResourcePermissionBase" /> class with the specified level of access to resources at creation.</summary>
	/// <param name="state">One of the <see cref="T:System.Security.Permissions.PermissionState" /> values.</param>
	/// <exception cref="T:System.ArgumentException">The <paramref name="state" /> parameter is not a valid value of <see cref="T:System.Security.Permissions.PermissionState" />.</exception>
	protected ResourcePermissionBase(PermissionState state)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds a permission entry to the permission.</summary>
	/// <param name="entry">The <see cref="T:System.Security.Permissions.ResourcePermissionBaseEntry" /> to add.</param>
	/// <exception cref="T:System.ArgumentNullException">The specified <see cref="T:System.Security.Permissions.ResourcePermissionBaseEntry" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.InvalidOperationException">The number of elements in the <see cref="P:System.Security.Permissions.ResourcePermissionBaseEntry.PermissionAccessPath" /> property is not equal to the number of elements in the <see cref="P:System.Security.Permissions.ResourcePermissionBase.TagNames" /> property.  
	///  -or-  
	///  The <see cref="T:System.Security.Permissions.ResourcePermissionBaseEntry" /> is already included in the permission.</exception>
	protected void AddPermissionAccess(ResourcePermissionBaseEntry entry)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Clears the permission of the added permission entries.</summary>
	protected void Clear()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates and returns an identical copy of the current permission object.</summary>
	/// <returns>A copy of the current permission object.</returns>
	public override IPermission Copy()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Reconstructs a security object with a specified state from an XML encoding.</summary>
	/// <param name="securityElement">The XML encoding to use to reconstruct the security object.</param>
	/// <exception cref="T:System.ArgumentException">The <paramref name="securityElement" /> parameter is not a valid permission element.  
	///  -or-  
	///  The version number of the <paramref name="securityElement" /> parameter is not supported.</exception>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="securityElement" /> parameter is <see langword="null" />.</exception>
	public override void FromXml(SecurityElement securityElement)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns an array of the <see cref="T:System.Security.Permissions.ResourcePermissionBaseEntry" /> objects added to this permission.</summary>
	/// <returns>An array of <see cref="T:System.Security.Permissions.ResourcePermissionBaseEntry" /> objects that were added to this permission.</returns>
	protected ResourcePermissionBaseEntry[] GetPermissionEntries()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates and returns a permission object that is the intersection of the current permission object and a target permission object.</summary>
	/// <param name="target">A permission object of the same type as the current permission object.</param>
	/// <returns>A new permission object that represents the intersection of the current object and the specified target. This object is <see langword="null" /> if the intersection is empty.</returns>
	/// <exception cref="T:System.ArgumentException">The target permission object is not of the same type as the current permission object.</exception>
	public override IPermission Intersect(IPermission target)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Determines whether the current permission object is a subset of the specified permission.</summary>
	/// <param name="target">A permission object that is to be tested for the subset relationship.</param>
	/// <returns>
	///   <see langword="true" /> if the current permission object is a subset of the specified permission object; otherwise, <see langword="false" />.</returns>
	public override bool IsSubsetOf(IPermission target)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Gets a value indicating whether the permission is unrestricted.</summary>
	/// <returns>
	///   <see langword="true" /> if permission is unrestricted; otherwise, <see langword="false" />.</returns>
	public bool IsUnrestricted()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Removes a permission entry from the permission.</summary>
	/// <param name="entry">The <see cref="T:System.Security.Permissions.ResourcePermissionBaseEntry" /> to remove.</param>
	/// <exception cref="T:System.ArgumentNullException">The specified <see cref="T:System.Security.Permissions.ResourcePermissionBaseEntry" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.InvalidOperationException">The number of elements in the <see cref="P:System.Security.Permissions.ResourcePermissionBaseEntry.PermissionAccessPath" /> property is not equal to the number of elements in the <see cref="P:System.Security.Permissions.ResourcePermissionBase.TagNames" /> property.  
	///  -or-  
	///  The <see cref="T:System.Security.Permissions.ResourcePermissionBaseEntry" /> is not in the permission.</exception>
	protected void RemovePermissionAccess(ResourcePermissionBaseEntry entry)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates and returns an XML encoding of the security object and its current state.</summary>
	/// <returns>An XML encoding of the security object, including any state information.</returns>
	public override SecurityElement ToXml()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
