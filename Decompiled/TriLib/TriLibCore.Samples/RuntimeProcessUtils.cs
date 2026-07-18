using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TriLibCore.Samples;

public class RuntimeProcessUtils
{
	[StructLayout(LayoutKind.Sequential, Size = 72)]
	private struct PROCESS_MEMORY_COUNTERS
	{
		public uint cb;

		public uint PageFaultCount;

		public ulong PeakWorkingSetSize;

		public ulong WorkingSetSize;

		public ulong QuotaPeakPagedPoolUsage;

		public ulong QuotaPagedPoolUsage;

		public ulong QuotaPeakNonPagedPoolUsage;

		public ulong QuotaNonPagedPoolUsage;

		public ulong PagefileUsage;

		public ulong PeakPagefileUsage;
	}

	[DllImport("psapi.dll", SetLastError = true)]
	private static extern bool GetProcessMemoryInfo(IntPtr hProcess, out PROCESS_MEMORY_COUNTERS counters, int size);

	public static long GetProcessMemory()
	{
		if (GetProcessMemoryInfo(Process.GetCurrentProcess().Handle, out var counters, Marshal.SizeOf<PROCESS_MEMORY_COUNTERS>()))
		{
			return (long)counters.WorkingSetSize;
		}
		return 0L;
	}
}
