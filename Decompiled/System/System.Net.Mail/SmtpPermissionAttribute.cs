using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Net.Mail;

/// <summary>Controls access to Simple Mail Transport Protocol (SMTP) servers.</summary>
[Serializable]
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class SmtpPermissionAttribute : CodeAccessSecurityAttribute
{
	/// <summary>Gets or sets the level of access to SMTP servers controlled by the attribute.</summary>
	/// <returns>A <see cref="T:System.String" /> value. Valid values are "Connect" and "None".</returns>
	public string Access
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Mail.SmtpPermissionAttribute" /> class.</summary>
	/// <param name="action">One of the <see cref="T:System.Security.Permissions.SecurityAction" /> values that specifies the permission behavior.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="action" /> is not a valid <see cref="T:System.Security.Permissions.SecurityAction" />.</exception>
	public SmtpPermissionAttribute(SecurityAction action)
	{
	}

	/// <summary>Creates a permission object that can be stored with the <see cref="T:System.Security.Permissions.SecurityAction" /> in an assembly's metadata.</summary>
	/// <returns>An <see cref="T:System.Net.Mail.SmtpPermission" /> instance.</returns>
	public override IPermission CreatePermission()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
