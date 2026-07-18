using System;
using System.Diagnostics;

namespace Mono.Util;

[Conditional("FULL_AOT_RUNTIME")]
[AttributeUsage(AttributeTargets.Method)]
[Conditional("MONOTOUCH")]
[Conditional("UNITY")]
internal sealed class MonoPInvokeCallbackAttribute : Attribute
{
	public MonoPInvokeCallbackAttribute(Type t)
	{
	}
}
