using System.ComponentModel;
using Unity;

namespace System.Runtime.Serialization;

/// <summary>Extends the <see cref="T:System.Runtime.Serialization.DataContractSerializer" /> class by providing methods for setting and getting an <see cref="T:System.Runtime.Serialization.ISerializationSurrogateProvider" />.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class DataContractSerializerExtensions
{
	/// <summary>Returns the surrogate serialization provider for this serializer.</summary>
	/// <param name="serializer">The serializer which is being surrogated.</param>
	/// <returns>The surrogate serializer.</returns>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static ISerializationSurrogateProvider GetSerializationSurrogateProvider(this DataContractSerializer serializer)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Specifies a surrogate serialization provider for this <see cref="T:System.Runtime.Serialization.DataContractSerializer" />.</summary>
	/// <param name="serializer">The serializer which is being surrogated.</param>
	/// <param name="provider">The surrogate serialization provider.</param>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void SetSerializationSurrogateProvider(this DataContractSerializer serializer, ISerializationSurrogateProvider provider)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
