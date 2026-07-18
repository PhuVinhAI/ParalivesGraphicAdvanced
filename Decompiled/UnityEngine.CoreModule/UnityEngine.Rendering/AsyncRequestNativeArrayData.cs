using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/AsyncGPUReadbackManaged.h")]
[UsedByNativeCode]
internal struct AsyncRequestNativeArrayData
{
	public unsafe void* nativeArrayBuffer;

	public long lengthInBytes;

	public unsafe static AsyncRequestNativeArrayData CreateAndCheckAccess<T>(NativeArray<T> array) where T : struct
	{
		return new AsyncRequestNativeArrayData
		{
			nativeArrayBuffer = array.GetUnsafePtr(),
			lengthInBytes = (long)array.Length * (long)UnsafeUtility.SizeOf<T>()
		};
	}

	public unsafe static AsyncRequestNativeArrayData CreateAndCheckAccess<T>(NativeSlice<T> array) where T : struct
	{
		return new AsyncRequestNativeArrayData
		{
			nativeArrayBuffer = array.GetUnsafePtr(),
			lengthInBytes = (long)array.Length * (long)UnsafeUtility.SizeOf<T>()
		};
	}
}
