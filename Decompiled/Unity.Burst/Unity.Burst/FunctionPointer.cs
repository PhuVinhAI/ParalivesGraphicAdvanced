using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;

namespace Unity.Burst;

public readonly struct FunctionPointer<T>(IntPtr ptr) : IFunctionPointer
{
	[NativeDisableUnsafePtrRestriction]
	private readonly IntPtr _ptr = ptr;

	public IntPtr Value => _ptr;

	public T Invoke => Marshal.GetDelegateForFunctionPointer<T>(_ptr);

	public bool IsCreated => _ptr != IntPtr.Zero;

	IFunctionPointer IFunctionPointer.FromIntPtr(IntPtr ptr)
	{
		return new FunctionPointer<T>(ptr);
	}
}
