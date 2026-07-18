using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout(LayoutKind.Sequential)]
[ExcludeFromObjectFactory]
[NativeClass(null)]
[RequiredByNativeCode]
internal class FailedToLoadScriptObject : Object
{
	private FailedToLoadScriptObject()
	{
	}
}
