using Unity;

namespace System.Configuration;

/// <summary>Defines the configuration file mapping for the machine configuration file.</summary>
public class ConfigurationFileMap : ICloneable
{
	/// <summary>Gets or sets the name of the machine configuration file name.</summary>
	/// <returns>The machine configuration file name.</returns>
	public string MachineConfigFilename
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationFileMap" /> class.</summary>
	public ConfigurationFileMap()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationFileMap" /> class based on the supplied parameter.</summary>
	/// <param name="machineConfigFilename">The name of the machine configuration file.</param>
	public ConfigurationFileMap(string machineConfigFilename)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a copy of the existing <see cref="T:System.Configuration.ConfigurationFileMap" /> object.</summary>
	/// <returns>A <see cref="T:System.Configuration.ConfigurationFileMap" /> object.</returns>
	public virtual object Clone()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
