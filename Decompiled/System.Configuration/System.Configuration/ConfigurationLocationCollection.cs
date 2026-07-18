using System.Collections;
using Unity;

namespace System.Configuration;

/// <summary>Contains a collection of <see cref="T:System.Configuration.ConfigurationLocationCollection" /> objects.</summary>
public class ConfigurationLocationCollection : ReadOnlyCollectionBase
{
	/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationLocationCollection" /> object at the specified index.</summary>
	/// <param name="index">The index location of the <see cref="T:System.Configuration.ConfigurationLocationCollection" /> to return.</param>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationLocationCollection" /> at the specified index.</returns>
	public ConfigurationLocation this[int index]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal ConfigurationLocationCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
