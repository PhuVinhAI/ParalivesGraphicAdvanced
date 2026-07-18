using System;
using System.Runtime.Serialization;

namespace UnityEngine.AddressableAssets;

public class InvalidKeyException : Exception
{
	public object Key { get; private set; }

	public Type Type { get; private set; }

	public override string Message => base.Message + $", Key={Key}, Type={Type}";

	public InvalidKeyException(object key)
		: this(key, typeof(object))
	{
	}

	public InvalidKeyException(object key, Type type)
	{
		Key = key;
		Type = type;
	}

	public InvalidKeyException()
	{
	}

	public InvalidKeyException(string message)
		: base(message)
	{
	}

	public InvalidKeyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidKeyException(SerializationInfo message, StreamingContext context)
		: base(message, context)
	{
	}
}
