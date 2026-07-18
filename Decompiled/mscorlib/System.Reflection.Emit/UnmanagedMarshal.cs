using System.Runtime.InteropServices;
using System.Security.Permissions;
using Unity;

namespace System.Reflection.Emit;

/// <summary>Represents the class that describes how to marshal a field from managed to unmanaged code. This class cannot be inherited.</summary>
[Serializable]
[Obsolete("An alternate API is available: Emit the MarshalAs custom attribute instead. http://go.microsoft.com/fwlink/?linkid=14202")]
[ComVisible(true)]
[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
public sealed class UnmanagedMarshal
{
	/// <summary>Gets an unmanaged base type. This property is read-only.</summary>
	/// <returns>An <see langword="UnmanagedType" /> object.</returns>
	/// <exception cref="T:System.ArgumentException">The unmanaged type is not an <see langword="LPArray" /> or a <see langword="SafeArray" />.</exception>
	public UnmanagedType BaseType
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return default(UnmanagedType);
		}
	}

	/// <summary>Gets a number element. This property is read-only.</summary>
	/// <returns>An integer indicating the element count.</returns>
	/// <exception cref="T:System.ArgumentException">The argument is not an unmanaged element count.</exception>
	public int ElementCount
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Indicates an unmanaged type. This property is read-only.</summary>
	/// <returns>An <see cref="T:System.Runtime.InteropServices.UnmanagedType" /> object.</returns>
	public UnmanagedType GetUnmanagedType
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return default(UnmanagedType);
		}
	}

	/// <summary>Gets a GUID. This property is read-only.</summary>
	/// <returns>A <see cref="T:System.Guid" /> object.</returns>
	/// <exception cref="T:System.ArgumentException">The argument is not a custom marshaler.</exception>
	public Guid IIDGuid
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	internal UnmanagedMarshal()
	{
		ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Specifies a fixed-length array (ByValArray) to marshal to unmanaged code.</summary>
	/// <param name="elemCount">The number of elements in the fixed-length array.</param>
	/// <returns>An <see cref="T:System.Reflection.Emit.UnmanagedMarshal" /> object.</returns>
	/// <exception cref="T:System.ArgumentException">The argument is not a simple native type.</exception>
	public static UnmanagedMarshal DefineByValArray(int elemCount)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Specifies a string in a fixed array buffer (ByValTStr) to marshal to unmanaged code.</summary>
	/// <param name="elemCount">The number of elements in the fixed array buffer.</param>
	/// <returns>An <see cref="T:System.Reflection.Emit.UnmanagedMarshal" /> object.</returns>
	/// <exception cref="T:System.ArgumentException">The argument is not a simple native type.</exception>
	public static UnmanagedMarshal DefineByValTStr(int elemCount)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Specifies an <see langword="LPArray" /> to marshal to unmanaged code. The length of an <see langword="LPArray" /> is determined at runtime by the size of the actual marshaled array.</summary>
	/// <param name="elemType">The unmanaged type to which to marshal the array.</param>
	/// <returns>An <see cref="T:System.Reflection.Emit.UnmanagedMarshal" /> object.</returns>
	/// <exception cref="T:System.ArgumentException">The argument is not a simple native type.</exception>
	public static UnmanagedMarshal DefineLPArray(UnmanagedType elemType)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Specifies a <see langword="SafeArray" /> to marshal to unmanaged code.</summary>
	/// <param name="elemType">The base type or the <see langword="UnmanagedType" /> of each element of the array.</param>
	/// <returns>An <see cref="T:System.Reflection.Emit.UnmanagedMarshal" /> object.</returns>
	/// <exception cref="T:System.ArgumentException">The argument is not a simple native type.</exception>
	public static UnmanagedMarshal DefineSafeArray(UnmanagedType elemType)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Specifies a given type that is to be marshaled to unmanaged code.</summary>
	/// <param name="unmanagedType">The unmanaged type to which the type is to be marshaled.</param>
	/// <returns>An <see cref="T:System.Reflection.Emit.UnmanagedMarshal" /> object.</returns>
	/// <exception cref="T:System.ArgumentException">The argument is not a simple native type.</exception>
	public static UnmanagedMarshal DefineUnmanagedMarshal(UnmanagedType unmanagedType)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
