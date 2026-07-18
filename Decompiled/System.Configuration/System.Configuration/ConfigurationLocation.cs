using Unity;

namespace System.Configuration;

/// <summary>Represents a <see langword="location" /> element within a configuration file.</summary>
public class ConfigurationLocation
{
	/// <summary>Gets the relative path to the resource whose configuration settings are represented by this <see cref="T:System.Configuration.ConfigurationLocation" /> object.</summary>
	/// <returns>The relative path to the resource whose configuration settings are represented by this <see cref="T:System.Configuration.ConfigurationLocation" />.</returns>
	public string Path
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal ConfigurationLocation()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates an instance of a Configuration object.</summary>
	/// <returns>A Configuration object.</returns>
	public Configuration OpenConfiguration()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
