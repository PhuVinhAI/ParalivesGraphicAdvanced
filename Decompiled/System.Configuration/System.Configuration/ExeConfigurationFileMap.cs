using Unity;

namespace System.Configuration;

/// <summary>Defines the configuration file mapping for an .exe application. This class cannot be inherited.</summary>
public sealed class ExeConfigurationFileMap : ConfigurationFileMap
{
	/// <summary>Gets or sets the name of the configuration file.</summary>
	/// <returns>The configuration file name.</returns>
	public string ExeConfigFilename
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

	/// <summary>Gets or sets the name of the configuration file for the local user.</summary>
	/// <returns>The configuration file name.</returns>
	public string LocalUserConfigFilename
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

	/// <summary>Gets or sets the name of the configuration file for the roaming user.</summary>
	/// <returns>The configuration file name.</returns>
	public string RoamingUserConfigFilename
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ExeConfigurationFileMap" /> class.</summary>
	public ExeConfigurationFileMap()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ExeConfigurationFileMap" /> class by using the specified machine configuration file name.</summary>
	/// <param name="machineConfigFileName">The name of the machine configuration file that includes the complete physical path (for example, <c>c:\Windows\Microsoft.NET\Framework\v2.0.50727\CONFIG\machine.config</c>).</param>
	public ExeConfigurationFileMap(string machineConfigFileName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a copy of the existing <see cref="T:System.Configuration.ExeConfigurationFileMap" /> object.</summary>
	/// <returns>An <see cref="T:System.Configuration.ExeConfigurationFileMap" /> object.</returns>
	public override object Clone()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
