using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling;

[NativeHeader("Runtime/Profiler/ScriptBindings/Sampler.bindings.h")]
[UsedByNativeCode]
[NativeHeader("Runtime/Profiler/Marker.h")]
public sealed class CustomSampler : Sampler
{
	internal static CustomSampler s_InvalidCustomSampler = new CustomSampler();

	internal CustomSampler()
	{
	}

	internal CustomSampler(IntPtr ptr)
	{
		m_Ptr = ptr;
	}

	public static CustomSampler Create(string name, bool collectGpuData = false)
	{
		IntPtr intPtr = CreateInternal(name, collectGpuData);
		if (intPtr == IntPtr.Zero)
		{
			return s_InvalidCustomSampler;
		}
		return new CustomSampler(intPtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	[NativeMethod(Name = "ProfilerBindings::CreateCustomSamplerInternal", IsFreeFunction = true, ThrowsException = true, IsThreadSafe = true)]
	private static extern IntPtr CreateInternal([NotNull("ArgumentNullException")] string name, bool collectGpuData);

	[Conditional("ENABLE_PROFILER")]
	public void Begin()
	{
		Begin_Internal(m_Ptr);
	}

	[Conditional("ENABLE_PROFILER")]
	public void Begin(Object targetObject)
	{
		BeginWithObject_Internal(m_Ptr, targetObject);
	}

	[Conditional("ENABLE_PROFILER")]
	public void End()
	{
		End_Internal(m_Ptr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	[NativeMethod(Name = "ProfilerBindings::CustomSampler_Begin", IsFreeFunction = true, IsThreadSafe = true)]
	private static extern void Begin_Internal(IntPtr ptr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	[NativeMethod(Name = "ProfilerBindings::CustomSampler_BeginWithObject", IsFreeFunction = true, IsThreadSafe = true)]
	private static extern void BeginWithObject_Internal(IntPtr ptr, Object targetObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	[NativeMethod(Name = "ProfilerBindings::CustomSampler_End", IsFreeFunction = true, IsThreadSafe = true)]
	private static extern void End_Internal(IntPtr ptr);
}
