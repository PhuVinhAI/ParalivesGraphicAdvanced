using System.Collections;
using Unity;

namespace System.Configuration;

/// <summary>Provides contextual information that the provider can use when persisting settings.</summary>
[Serializable]
public class SettingsContext : Hashtable
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SettingsContext" /> class.</summary>
	public SettingsContext()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
