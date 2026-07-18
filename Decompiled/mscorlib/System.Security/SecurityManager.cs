using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Policy;

namespace System.Security;

/// <summary>Provides the main access point for classes interacting with the security system. This class cannot be inherited.</summary>
[ComVisible(true)]
public static class SecurityManager
{
	/// <summary>Gets or sets a value indicating whether code must have <see cref="F:System.Security.Permissions.SecurityPermissionFlag.Execution" /> in order to execute.</summary>
	/// <returns>
	///   <see langword="true" /> if code must have <see cref="F:System.Security.Permissions.SecurityPermissionFlag.Execution" /> in order to execute; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.Security.SecurityException">The code that calls this method does not have <see cref="F:System.Security.Permissions.SecurityPermissionFlag.ControlPolicy" />.</exception>
	[Obsolete]
	public static bool CheckExecutionRights
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	/// <summary>Gets or sets a value indicating whether security is enabled.</summary>
	/// <returns>
	///   <see langword="true" /> if security is enabled; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.Security.SecurityException">The code that calls this method does not have <see cref="F:System.Security.Permissions.SecurityPermissionFlag.ControlPolicy" />.</exception>
	[Obsolete("The security manager cannot be turned off on MS runtime")]
	public static bool SecurityEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal static bool HasElevatedPermissions => true;

	internal static PolicyLevel ResolvingPolicyLevel
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal static bool CheckElevatedPermissions()
	{
		return true;
	}

	internal static void EnsureElevatedPermissions()
	{
	}

	/// <summary>Gets the granted zone identity and URL identity permission sets for the current assembly.</summary>
	/// <param name="zone">An output parameter that contains an <see cref="T:System.Collections.ArrayList" /> of granted <see cref="P:System.Security.Permissions.ZoneIdentityPermissionAttribute.Zone" /> objects.</param>
	/// <param name="origin">An output parameter that contains an <see cref="T:System.Collections.ArrayList" /> of granted <see cref="T:System.Security.Permissions.UrlIdentityPermission" /> objects.</param>
	/// <exception cref="T:System.Security.SecurityException">The request for <see cref="T:System.Security.Permissions.StrongNameIdentityPermission" /> failed.</exception>
	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0x00000000000000000400000000000000")]
	public static void GetZoneAndOrigin(out ArrayList zone, out ArrayList origin)
	{
		zone = new ArrayList();
		origin = new ArrayList();
	}

	/// <summary>Determines whether a permission is granted to the caller.</summary>
	/// <param name="perm">The permission to test against the grant of the caller.</param>
	/// <returns>
	///   <see langword="true" /> if the permissions granted to the caller include the permission <paramref name="perm" />; otherwise, <see langword="false" />.</returns>
	[Obsolete]
	public static bool IsGranted(IPermission perm)
	{
		return true;
	}

	/// <summary>Loads a <see cref="T:System.Security.Policy.PolicyLevel" /> from the specified file.</summary>
	/// <param name="path">The physical file path to a file containing the security policy information.</param>
	/// <param name="type">One of the enumeration values that specifies the type of the policy level to be loaded.</param>
	/// <returns>The loaded policy level.</returns>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="path" /> parameter is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">The file indicated by the <paramref name="path" /> parameter does not exist.</exception>
	/// <exception cref="T:System.Security.SecurityException">The code that calls this method does not have <see cref="F:System.Security.Permissions.SecurityPermissionFlag.ControlPolicy" />.  
	///  -or-  
	///  The code that calls this method does not have <see cref="F:System.Security.Permissions.FileIOPermissionAccess.Read" />.  
	///  -or-  
	///  The code that calls this method does not have <see cref="F:System.Security.Permissions.FileIOPermissionAccess.Write" />.  
	///  -or-  
	///  The code that calls this method does not have <see cref="F:System.Security.Permissions.FileIOPermissionAccess.PathDiscovery" />.</exception>
	/// <exception cref="T:System.NotSupportedException">This method uses code access security (CAS) policy, which is obsolete in the .NET Framework 4. To enable CAS policy for compatibility with earlier versions of the .NET Framework, use the &lt;legacyCasPolicy&gt; element.</exception>
	[Obsolete]
	[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
	public static PolicyLevel LoadPolicyLevelFromFile(string path, PolicyLevelType type)
	{
		throw new NotSupportedException();
	}

	/// <summary>Loads a <see cref="T:System.Security.Policy.PolicyLevel" /> from the specified string.</summary>
	/// <param name="str">The XML representation of a security policy level in the same form in which it appears in a configuration file.</param>
	/// <param name="type">One of the enumeration values that specifies the type of the policy level to be loaded.</param>
	/// <returns>The loaded policy level.</returns>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="str" /> parameter is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">The <paramref name="str" /> parameter is not valid.</exception>
	/// <exception cref="T:System.Security.SecurityException">The code that calls this method does not have <see cref="F:System.Security.Permissions.SecurityPermissionFlag.ControlPolicy" />.</exception>
	[Obsolete]
	[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
	public static PolicyLevel LoadPolicyLevelFromString(string str, PolicyLevelType type)
	{
		throw new NotSupportedException();
	}

	/// <summary>Provides an enumerator to access the security policy hierarchy by levels, such as computer policy and user policy.</summary>
	/// <returns>An enumerator for <see cref="T:System.Security.Policy.PolicyLevel" /> objects that compose the security policy hierarchy.</returns>
	/// <exception cref="T:System.NotSupportedException">This method uses code access security (CAS) policy, which is obsolete in the .NET Framework 4. To enable CAS policy for compatibility with earlier versions of the .NET Framework, use the &lt;legacyCasPolicy&gt; element.</exception>
	/// <exception cref="T:System.Security.SecurityException">The code that calls this method does not have <see cref="F:System.Security.Permissions.SecurityPermissionFlag.ControlPolicy" />.</exception>
	[Obsolete]
	[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
	public static IEnumerator PolicyHierarchy()
	{
		throw new NotSupportedException();
	}

	/// <summary>Determines what permissions to grant to code based on the specified evidence.</summary>
	/// <param name="evidence">The evidence set used to evaluate policy.</param>
	/// <returns>The set of permissions that can be granted by the security system.</returns>
	/// <exception cref="T:System.NotSupportedException">This method uses code access security (CAS) policy, which is obsolete in the .NET Framework 4. To enable CAS policy for compatibility with earlier versions of the .NET Framework, use the &lt;legacyCasPolicy&gt; element.</exception>
	[Obsolete]
	public static PermissionSet ResolvePolicy(Evidence evidence)
	{
		throw new NotSupportedException();
	}

	/// <summary>Determines what permissions to grant to code based on the specified evidence.</summary>
	/// <param name="evidences">An array of evidence objects used to evaluate policy.</param>
	/// <returns>The set of permissions that is appropriate for all of the provided evidence.</returns>
	/// <exception cref="T:System.NotSupportedException">This method uses code access security (CAS) policy, which is obsolete in the .NET Framework 4. To enable CAS policy for compatibility with earlier versions of the .NET Framework, use the &lt;legacyCasPolicy&gt; element.</exception>
	[Obsolete]
	public static PermissionSet ResolvePolicy(Evidence[] evidences)
	{
		throw new NotSupportedException();
	}

	/// <summary>Determines which permissions to grant to code based on the specified evidence, excluding the policy for the <see cref="T:System.AppDomain" /> level.</summary>
	/// <param name="evidence">The evidence set used to evaluate policy.</param>
	/// <returns>The set of permissions that can be granted by the security system.</returns>
	/// <exception cref="T:System.NotSupportedException">This method uses code access security (CAS) policy, which is obsolete in the .NET Framework 4. To enable CAS policy for compatibility with earlier versions of the .NET Framework, use the &lt;legacyCasPolicy&gt; element.</exception>
	[Obsolete]
	public static PermissionSet ResolveSystemPolicy(Evidence evidence)
	{
		throw new NotSupportedException();
	}

	/// <summary>Determines what permissions to grant to code based on the specified evidence and requests.</summary>
	/// <param name="evidence">The evidence set used to evaluate policy.</param>
	/// <param name="reqdPset">The required permissions the code needs to run.</param>
	/// <param name="optPset">The optional permissions that will be used if granted, but aren't required for the code to run.</param>
	/// <param name="denyPset">The denied permissions that must never be granted to the code even if policy otherwise permits it.</param>
	/// <param name="denied">An output parameter that contains the set of permissions not granted.</param>
	/// <returns>The set of permissions that would be granted by the security system.</returns>
	/// <exception cref="T:System.NotSupportedException">This method uses code access security (CAS) policy, which is obsolete in the .NET Framework 4. To enable CAS policy for compatibility with earlier versions of the .NET Framework, use the &lt;legacyCasPolicy&gt; element.</exception>
	/// <exception cref="T:System.Security.Policy.PolicyException">Policy fails to grant the minimum required permissions specified by the <paramref name="reqdPset" /> parameter.</exception>
	[Obsolete]
	public static PermissionSet ResolvePolicy(Evidence evidence, PermissionSet reqdPset, PermissionSet optPset, PermissionSet denyPset, out PermissionSet denied)
	{
		throw new NotSupportedException();
	}

	/// <summary>Gets a collection of code groups matching the specified evidence.</summary>
	/// <param name="evidence">The evidence set against which the policy is evaluated.</param>
	/// <returns>An enumeration of the set of code groups matching the evidence.</returns>
	/// <exception cref="T:System.NotSupportedException">This method uses code access security (CAS) policy, which is obsolete in the .NET Framework 4. To enable CAS policy for compatibility with earlier versions of the .NET Framework, use the &lt;legacyCasPolicy&gt; element.</exception>
	[Obsolete]
	public static IEnumerator ResolvePolicyGroups(Evidence evidence)
	{
		throw new NotSupportedException();
	}

	/// <summary>Saves the modified security policy state.</summary>
	/// <exception cref="T:System.NotSupportedException">This method uses code access security (CAS) policy, which is obsolete in the .NET Framework 4. To enable CAS policy for compatibility with earlier versions of the .NET Framework, use the &lt;legacyCasPolicy&gt; element.</exception>
	/// <exception cref="T:System.Security.SecurityException">The code that calls this method does not have <see cref="F:System.Security.Permissions.SecurityPermissionFlag.ControlPolicy" />.</exception>
	[Obsolete]
	[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
	public static void SavePolicy()
	{
		throw new NotSupportedException();
	}

	/// <summary>Saves a modified security policy level loaded with <see cref="M:System.Security.SecurityManager.LoadPolicyLevelFromFile(System.String,System.Security.PolicyLevelType)" />.</summary>
	/// <param name="level">The policy level object to be saved.</param>
	/// <exception cref="T:System.Security.SecurityException">The code that calls this method does not have <see cref="F:System.Security.Permissions.SecurityPermissionFlag.ControlPolicy" />.</exception>
	/// <exception cref="T:System.NotSupportedException">This method uses code access security (CAS) policy, which is obsolete in the .NET Framework 4. To enable CAS policy for compatibility with earlier versions of the .NET Framework, use the &lt;legacyCasPolicy&gt; element.</exception>
	[Obsolete]
	[SecurityPermission(SecurityAction.Demand, ControlPolicy = true)]
	public static void SavePolicyLevel(PolicyLevel level)
	{
		throw new NotSupportedException();
	}

	internal static bool ResolvePolicyLevel(ref PermissionSet ps, PolicyLevel pl, Evidence evidence)
	{
		throw new NotSupportedException();
	}

	internal static void ResolveIdentityPermissions(PermissionSet ps, Evidence evidence)
	{
		throw new NotSupportedException();
	}

	internal static IPermission CheckPermissionSet(Assembly a, PermissionSet ps, bool noncas)
	{
		return null;
	}

	internal static IPermission CheckPermissionSet(AppDomain ad, PermissionSet ps)
	{
		return null;
	}

	internal static PermissionSet Decode(IntPtr permissions, int length)
	{
		throw new NotSupportedException();
	}

	internal static PermissionSet Decode(byte[] encodedPermissions)
	{
		throw new NotSupportedException();
	}

	/// <summary>Gets a permission set that is safe to grant to an application that has the provided evidence.</summary>
	/// <param name="evidence">The host evidence to match to a permission set.</param>
	/// <returns>A permission set that can be used as a grant set for the application that has the provided evidence.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="evidence" /> is <see langword="null" />.</exception>
	public static PermissionSet GetStandardSandbox(Evidence evidence)
	{
		if (evidence == null)
		{
			throw new ArgumentNullException("evidence");
		}
		throw new NotImplementedException();
	}

	/// <summary>Determines whether the current thread requires a security context capture if its security state has to be re-created at a later point in time.</summary>
	/// <returns>
	///   <see langword="false" /> if the stack contains no partially trusted application domains, no partially trusted assemblies, and no currently active <see cref="M:System.Security.CodeAccessPermission.PermitOnly" /> or <see cref="M:System.Security.CodeAccessPermission.Deny" /> modifiers; <see langword="true" /> if the common language runtime cannot guarantee that the stack contains none of these.</returns>
	public static bool CurrentThreadRequiresSecurityContextCapture()
	{
		throw new NotImplementedException();
	}
}
