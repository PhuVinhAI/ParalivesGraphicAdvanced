using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit;

/// <summary>Represents the <see langword="Token" /> returned by the metadata to represent an event.</summary>
[Serializable]
[ComVisible(true)]
public struct EventToken
{
	/// <summary>The default <see langword="EventToken" /> with <see cref="P:System.Reflection.Emit.EventToken.Token" /> value 0.</summary>
	public static readonly EventToken Empty;

	/// <summary>Retrieves the metadata token for this event.</summary>
	/// <returns>Read-only. Retrieves the metadata token for this event.</returns>
	public int Token
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Indicates whether the current instance is equal to the specified <see cref="T:System.Reflection.Emit.EventToken" />.</summary>
	/// <param name="obj">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to the current instance.</param>
	/// <returns>
	///   <see langword="true" /> if the value of <paramref name="obj" /> is equal to the value of the current instance; otherwise, <see langword="false" />.</returns>
	public bool Equals(EventToken obj)
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.EventToken" /> structures are equal.</summary>
	/// <param name="a">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to <paramref name="b" />.</param>
	/// <param name="b">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to <paramref name="a" />.</param>
	/// <returns>
	///   <see langword="true" /> if <paramref name="a" /> is equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
	public static bool operator ==(EventToken a, EventToken b)
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.EventToken" /> structures are not equal.</summary>
	/// <param name="a">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to <paramref name="b" />.</param>
	/// <param name="b">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to <paramref name="a" />.</param>
	/// <returns>
	///   <see langword="true" /> if <paramref name="a" /> is not equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
	public static bool operator !=(EventToken a, EventToken b)
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}
}
