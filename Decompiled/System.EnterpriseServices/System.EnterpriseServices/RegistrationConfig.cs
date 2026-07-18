using System.Runtime.InteropServices;
using Unity;

namespace System.EnterpriseServices;

/// <summary>Provides configuration information for installing assemblies into the COM+ catalog.</summary>
[Serializable]
[Guid("36dcda30-dc3b-4d93-be42-90b2d74c64e7")]
public class RegistrationConfig
{
	/// <summary>Gets or sets the name of the COM+ application in which the assembly is to be installed.</summary>
	/// <returns>The name of the COM+ application in which the assembly is to be installed.</returns>
	public string Application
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

	/// <summary>Gets or sets the name of the root directory of the application.</summary>
	/// <returns>The name of the root directory of the application.</returns>
	public string ApplicationRootDirectory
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

	/// <summary>Gets or sets the file name of the assembly to install.</summary>
	/// <returns>The file name of the assembly to install.</returns>
	public string AssemblyFile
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

	/// <summary>Gets or sets a flag that indicates how to install the assembly.</summary>
	/// <returns>One of the <see cref="T:System.EnterpriseServices.InstallationFlags" /> values.</returns>
	public InstallationFlags InstallationFlags
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(InstallationFlags);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the name of the COM+ partition.</summary>
	/// <returns>The name of the COM+ partition.</returns>
	public string Partition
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

	/// <summary>Gets or sets the name of the output Type Library Exporter (Tlbexp.exe) file.</summary>
	/// <returns>The name of the output Type Library Exporter (Tlbexp.exe) file.</returns>
	public string TypeLibrary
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

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.RegistrationConfig" /> class.</summary>
	public RegistrationConfig()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
