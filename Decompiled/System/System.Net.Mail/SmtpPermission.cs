using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Net.Mail;

/// <summary>Controls access to Simple Mail Transport Protocol (SMTP) servers.</summary>
[Serializable]
public sealed class SmtpPermission : CodeAccessPermission, IUnrestrictedPermission
{
	/// <summary>Gets the level of access to SMTP servers controlled by the permission.</summary>
	/// <returns>One of the <see cref="T:System.Net.Mail.SmtpAccess" /> values.</returns>
	public SmtpAccess Access
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(SmtpAccess);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Mail.SmtpPermission" /> class with the specified state.</summary>
	/// <param name="unrestricted">
	///   <see langword="true" /> if the new permission is unrestricted; otherwise, <see langword="false" />.</param>
	public SmtpPermission(bool unrestricted)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Mail.SmtpPermission" /> class using the specified access level.</summary>
	/// <param name="access">One of the <see cref="T:System.Net.Mail.SmtpAccess" /> values.</param>
	public SmtpPermission(SmtpAccess access)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Mail.SmtpPermission" /> class using the specified permission state value.</summary>
	/// <param name="state">One of the <see cref="T:System.Security.Permissions.PermissionState" /> values.</param>
	public SmtpPermission(PermissionState state)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds the specified access level value to the permission.</summary>
	/// <param name="access">One of the <see cref="T:System.Net.Mail.SmtpAccess" /> values.</param>
	public void AddPermission(SmtpAccess access)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates and returns an identical copy of the current permission.</summary>
	/// <returns>An <see cref="T:System.Net.Mail.SmtpPermission" /> that is identical to the current permission.</returns>
	public override IPermission Copy()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Sets the state of the permission using the specified XML encoding.</summary>
	/// <param name="securityElement">The XML encoding to use to set the state of the current permission.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="securityElement" /> does not describe an <see cref="T:System.Net.Mail.SmtpPermission" /> object.  
	/// -or-  
	/// <paramref name="securityElement" /> does not contain the required state information to reconstruct the permission.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="securityElement" /> is <see langword="null" />.</exception>
	public override void FromXml(SecurityElement securityElement)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates and returns a permission that is the intersection of the current permission and the specified permission.</summary>
	/// <param name="target">An <see cref="T:System.Security.IPermission" /> to intersect with the current permission. It must be of the same type as the current permission.</param>
	/// <returns>An <see cref="T:System.Net.Mail.SmtpPermission" /> that represents the intersection of the current permission and the specified permission. Returns <see langword="null" /> if the intersection is empty or <paramref name="target" /> is <see langword="null" />.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="target" /> is not an <see cref="T:System.Net.Mail.SmtpPermission" />.</exception>
	public override IPermission Intersect(IPermission target)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns a value indicating whether the current permission is a subset of the specified permission.</summary>
	/// <param name="target">An <see cref="T:System.Security.IPermission" /> that is to be tested for the subset relationship. This permission must be of the same type as the current permission.</param>
	/// <returns>
	///   <see langword="true" /> if the current permission is a subset of the specified permission; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="target" /> is not an <see cref="T:System.Net.Mail.SmtpPermission" />.</exception>
	public override bool IsSubsetOf(IPermission target)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Returns a value indicating whether the current permission is unrestricted.</summary>
	/// <returns>
	///   <see langword="true" /> if the current permission is unrestricted; otherwise, <see langword="false" />.</returns>
	public bool IsUnrestricted()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Creates an XML encoding of the state of the permission.</summary>
	/// <returns>A <see cref="T:System.Security.SecurityElement" /> that contains an XML encoding of the current permission.</returns>
	public override SecurityElement ToXml()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
