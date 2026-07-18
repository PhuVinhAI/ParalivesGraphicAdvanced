using System.ComponentModel;
using Unity;

namespace System.Configuration;

/// <summary>The base class for the configuration converter types.</summary>
public abstract class ConfigurationConverterBase : TypeConverter
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationConverterBase" /> class.</summary>
	protected ConfigurationConverterBase()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
