using System.Data.Common;
using System.Security.Permissions;
using Unity;

namespace System.Data.Odbc;

/// <summary>Enables the .NET Framework Data Provider for ODBC to help make sure that a user has a security level sufficient to access an ODBC data source. This class cannot be inherited.</summary>
[Serializable]
public sealed class OdbcPermission : DBDataPermission
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcPermission" /> class.</summary>
	[Obsolete("OdbcPermission() has been deprecated.  Use the OdbcPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
	public OdbcPermission()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcPermission" /> class with one of the <see cref="T:System.Security.Permissions.PermissionState" /> values.</summary>
	/// <param name="state">One of the <see cref="T:System.Security.Permissions.PermissionState" /> values.</param>
	public OdbcPermission(PermissionState state)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcPermission" /> class.</summary>
	/// <param name="state">One of the <see langword="System.Security.Permissions.PermissionState" /> values.</param>
	/// <param name="allowBlankPassword">Indicates whether a blank password is allowed.</param>
	[Obsolete("OdbcPermission(PermissionState state, Boolean allowBlankPassword) has been deprecated.  Use the OdbcPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
	public OdbcPermission(PermissionState state, bool allowBlankPassword)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
