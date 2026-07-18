using System.Configuration;
using Unity;

namespace System.Runtime.Serialization.Configuration;

/// <summary>Handles the XML elements used to configure serialization by the <see cref="T:System.Runtime.Serialization.NetDataContractSerializer" />.</summary>
public sealed class NetDataContractSerializerSection : ConfigurationSection
{
	/// <summary>Gets a value that indicates whether unsafe type forwarding is enabled.</summary>
	/// <returns>
	///   <see langword="true" /> if unsafe type forwarding is enabled; otherwise, <see langword="false" />.</returns>
	public bool EnableUnsafeTypeForwarding
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.Configuration.NetDataContractSerializerSection" /> class.</summary>
	public NetDataContractSerializerSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
