using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Installs and configures assemblies in the COM+ catalog. This class cannot be inherited.</summary>
[Guid("89a86e7b-c229-4008-9baa-2f5c8411d7e0")]
public sealed class RegistrationHelper : MarshalByRefObject, IRegistrationHelper
{
	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.RegistrationHelper" /> class.</summary>
	public RegistrationHelper()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Installs the named assembly in a COM+ application.</summary>
	/// <param name="assembly">The file name of the assembly to install.</param>
	/// <param name="application">The name of the COM+ application to install into. This parameter can be <see langword="null" />. If the parameter is <see langword="null" /> and the assembly contains a <see cref="T:System.EnterpriseServices.ApplicationNameAttribute" />, then the attribute is used. Otherwise, the name of the application is generated based on the name of the assembly, then is returned.</param>
	/// <param name="partition">The name of the partition. This parameter can be <see langword="null" />.</param>
	/// <param name="tlb">The name of the output Type Library Exporter (Tlbexp.exe) file, or a string that contains <see langword="null" /> if the registration helper is expected to generate the name. The actual name used is placed in the parameter on call completion.</param>
	/// <param name="installFlags">A bitwise combination of the <see cref="T:System.EnterpriseServices.InstallationFlags" /> values.</param>
	/// <exception cref="T:System.EnterpriseServices.RegistrationException">The input assembly does not have a strong name.</exception>
	public void InstallAssembly(string assembly, ref string application, string partition, ref string tlb, InstallationFlags installFlags)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Installs the named assembly in a COM+ application.</summary>
	/// <param name="assembly">The file name of the assembly to install.</param>
	/// <param name="application">The name of the COM+ application to install into. This parameter can be <see langword="null" />. If the parameter is <see langword="null" /> and the assembly contains a <see cref="T:System.EnterpriseServices.ApplicationNameAttribute" />, then the attribute is used. Otherwise, the name of the application is generated based on the name of the assembly, then is returned.</param>
	/// <param name="tlb">The name of the output Type Library Exporter (Tlbexp.exe) file, or a string that contains <see langword="null" /> if the registration helper is expected to generate the name. The actual name used is placed in the parameter on call completion.</param>
	/// <param name="installFlags">A bitwise combination of the <see cref="T:System.EnterpriseServices.InstallationFlags" /> values.</param>
	/// <exception cref="T:System.EnterpriseServices.RegistrationException">The input assembly does not have a strong name.</exception>
	public void InstallAssembly(string assembly, ref string application, ref string tlb, InstallationFlags installFlags)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Installs the named assembly in a COM+ application.</summary>
	/// <param name="regConfig">A <see cref="T:System.EnterpriseServices.RegistrationConfig" /> identifying the assembly to install.</param>
	public void InstallAssemblyFromConfig([MarshalAs(UnmanagedType.IUnknown)] ref RegistrationConfig regConfig)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Uninstalls the assembly from the given application.</summary>
	/// <param name="assembly">The file name of the assembly to uninstall.</param>
	/// <param name="application">If this name is not <see langword="null" />, it is the name of the application that contains the components in the assembly.</param>
	/// <exception cref="T:System.EnterpriseServices.RegistrationException">The input assembly does not have a strong name.</exception>
	public void UninstallAssembly(string assembly, string application)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Uninstalls the assembly from the given application.</summary>
	/// <param name="assembly">The file name of the assembly to uninstall.</param>
	/// <param name="application">If this name is not <see langword="null" />, it is the name of the application that contains the components in the assembly.</param>
	/// <param name="partition">The name of the partition. This parameter can be <see langword="null" />.</param>
	/// <exception cref="T:System.EnterpriseServices.RegistrationException">The input assembly does not have a strong name.</exception>
	public void UninstallAssembly(string assembly, string application, string partition)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Uninstalls the assembly from the given application.</summary>
	/// <param name="regConfig">A <see cref="T:System.EnterpriseServices.RegistrationConfig" /> identifying the assembly to uninstall.</param>
	public void UninstallAssemblyFromConfig([MarshalAs(UnmanagedType.IUnknown)] ref RegistrationConfig regConfig)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
