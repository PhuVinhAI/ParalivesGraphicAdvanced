using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit;

/// <summary>The <see langword="FieldToken" /> struct is an object representation of a token that represents a field.</summary>
[Serializable]
[ComVisible(true)]
public struct FieldToken
{
	/// <summary>The default FieldToken with <see cref="P:System.Reflection.Emit.FieldToken.Token" /> value 0.</summary>
	public static readonly FieldToken Empty;

	/// <summary>Retrieves the metadata token for this field.</summary>
	/// <returns>Read-only. Retrieves the metadata token of this field.</returns>
	public int Token
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Indicates whether the current instance is equal to the specified <see cref="T:System.Reflection.Emit.FieldToken" />.</summary>
	/// <param name="obj">The <see cref="T:System.Reflection.Emit.FieldToken" /> to compare to the current instance.</param>
	/// <returns>
	///   <see langword="true" /> if the value of <paramref name="obj" /> is equal to the value of the current instance; otherwise, <see langword="false" />.</returns>
	public bool Equals(FieldToken obj)
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.FieldToken" /> structures are equal.</summary>
	/// <param name="a">The <see cref="T:System.Reflection.Emit.FieldToken" /> to compare to <paramref name="b" />.</param>
	/// <param name="b">The <see cref="T:System.Reflection.Emit.FieldToken" /> to compare to <paramref name="a" />.</param>
	/// <returns>
	///   <see langword="true" /> if <paramref name="a" /> is equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
	public static bool operator ==(FieldToken a, FieldToken b)
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.FieldToken" /> structures are not equal.</summary>
	/// <param name="a">The <see cref="T:System.Reflection.Emit.FieldToken" /> to compare to <paramref name="b" />.</param>
	/// <param name="b">The <see cref="T:System.Reflection.Emit.FieldToken" /> to compare to <paramref name="a" />.</param>
	/// <returns>
	///   <see langword="true" /> if <paramref name="a" /> is not equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
	public static bool operator !=(FieldToken a, FieldToken b)
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}
}
