using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Bindings;

namespace Unity.IO.LowLevel.Unsafe;

[NativeHeader("Runtime/File/AsyncReadManagerManagedApi.h")]
public static class AsyncReadManager
{
	[ThreadAndSerializationSafe]
	[FreeFunction("AsyncReadManagerManaged::Read", IsThreadSafe = true)]
	private unsafe static ReadHandle ReadInternal(string filename, void* cmds, uint cmdCount, string assetName, ulong typeID, AssetLoadingSubsystem subsystem)
	{
		ReadInternal_Injected(filename, cmds, cmdCount, assetName, typeID, subsystem, out var ret);
		return ret;
	}

	public unsafe static ReadHandle Read(string filename, ReadCommand* readCmds, uint readCmdCount, string assetName = "", ulong typeID = 0uL, AssetLoadingSubsystem subsystem = AssetLoadingSubsystem.Scripts)
	{
		return ReadInternal(filename, readCmds, readCmdCount, assetName, typeID, subsystem);
	}

	[ThreadAndSerializationSafe]
	[FreeFunction("AsyncReadManagerManaged::GetFileInfo", IsThreadSafe = true)]
	private unsafe static ReadHandle GetFileInfoInternal(string filename, void* cmd)
	{
		GetFileInfoInternal_Injected(filename, cmd, out var ret);
		return ret;
	}

	public unsafe static ReadHandle GetFileInfo(string filename, FileInfoResult* result)
	{
		return GetFileInfoInternal(filename, result);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void ReadInternal_Injected(string filename, void* cmds, uint cmdCount, string assetName, ulong typeID, AssetLoadingSubsystem subsystem, out ReadHandle ret);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void GetFileInfoInternal_Injected(string filename, void* cmd, out ReadHandle ret);
}
