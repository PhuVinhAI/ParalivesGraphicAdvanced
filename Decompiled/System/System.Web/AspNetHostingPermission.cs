using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Web;

/// <summary>Controls access permissions in ASP.NET hosted environments. This class cannot be inherited.</summary>
[Serializable]
public sealed class AspNetHostingPermission : CodeAccessPermission, IUnrestrictedPermission
{
	/// <summary>Gets or sets the current hosting permission level for an ASP.NET application.</summary>
	/// <returns>One of the <see cref="T:System.Web.AspNetHostingPermissionLevel" /> enumeration values.</returns>
	public AspNetHostingPermissionLevel Level
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(AspNetHostingPermissionLevel);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Web.AspNetHostingPermission" /> class with the specified <see cref="T:System.Security.Permissions.PermissionState" /> enumeration value.</summary>
	/// <param name="state">A <see cref="T:System.Security.Permissions.PermissionState" /> enumeration value.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="state" /> is not set to one of the <see cref="T:System.Security.Permissions.PermissionState" /> enumeration values.</exception>
	public AspNetHostingPermission(PermissionState state)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Web.AspNetHostingPermission" /> class with the specified permission level.</summary>
	/// <param name="level">An <see cref="T:System.Web.AspNetHostingPermissionLevel" /> enumeration value.</param>
	public AspNetHostingPermission(AspNetHostingPermissionLevel level)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>When implemented by a derived class, creates and returns an identical copy of the current permission object.</summary>
	/// <returns>A copy of the current permission object.</returns>
	public override IPermission Copy()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Reconstructs a permission object with a specified state from an XML encoding.</summary>
	/// <param name="securityElement">The <see cref="T:System.Security.SecurityElement" /> containing the XML encoding to use to reconstruct the permission object.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="securityElement" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Security.SecurityElement.Tag" /> property of <paramref name="securityElement" /> is not equal to "IPermission".  
	/// -or-  
	///  The class <see cref="M:System.Security.SecurityElement.Attribute(System.String)" /> of <paramref name="securityElement" /> is <see langword="null" /> or an empty string ("").</exception>
	public override void FromXml(SecurityElement securityElement)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>When implemented by a derived class, creates and returns a permission that is the intersection of the current permission and the specified permission.</summary>
	/// <param name="target">A permission to combine with the current permission. It must be of the same type as the current permission.</param>
	/// <returns>An <see cref="T:System.Security.IPermission" /> that represents the intersection of the current permission and the specified permission; otherwise, <see langword="null" /> if the intersection is empty.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="target" /> is not an <see cref="T:System.Web.AspNetHostingPermission" />.</exception>
	public override IPermission Intersect(IPermission target)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns a value indicating whether the current permission is a subset of the specified permission.</summary>
	/// <param name="target">The <see cref="T:System.Security.IPermission" /> to combine with the current permission. It must be of the same type as the current <see cref="T:System.Security.IPermission" />.</param>
	/// <returns>
	///   <see langword="true" /> if the current <see cref="T:System.Security.IPermission" /> is a subset of the specified <see cref="T:System.Security.IPermission" />; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="target" /> is not an <see cref="T:System.Web.AspNetHostingPermission" />.</exception>
	public override bool IsSubsetOf(IPermission target)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Returns a value indicating whether unrestricted access to the resource that is protected by the current permission is allowed.</summary>
	/// <returns>
	///   <see langword="true" /> if unrestricted use of the resource protected by the permission is allowed; otherwise, <see langword="false" />.</returns>
	public bool IsUnrestricted()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Creates an XML encoding of the permission object and its current state.</summary>
	/// <returns>A <see cref="T:System.Security.SecurityElement" /> containing the XML encoding of the permission object, including any state information.</returns>
	public override SecurityElement ToXml()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
