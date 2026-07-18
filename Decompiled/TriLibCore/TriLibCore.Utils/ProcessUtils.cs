using System;
using System.Diagnostics;

namespace TriLibCore.Utils;

public static class ProcessUtils
{
	private static readonly string[] SizeSuffixes = new string[9] { "bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };

	public static void GetProcessData(out double elapsedTime, out long usedMemory)
	{
		Process currentProcess = Process.GetCurrentProcess();
		currentProcess.Refresh();
		elapsedTime = currentProcess.TotalProcessorTime.TotalMilliseconds;
		usedMemory = GC.GetTotalMemory(forceFullCollection: false);
	}

	public static string SizeSuffix(long value, int decimalPlaces = 1)
	{
		if (decimalPlaces < 0)
		{
			throw new ArgumentOutOfRangeException("decimalPlaces");
		}
		if (value < 0)
		{
			return "-" + SizeSuffix(-value, decimalPlaces);
		}
		if (value == 0L)
		{
			return string.Format("{0:n" + decimalPlaces + "} bytes", 0);
		}
		int num = (int)Math.Log(value, 1024.0);
		decimal num2 = (decimal)value / (decimal)(1L << num * 10);
		if (Math.Round(num2, decimalPlaces) >= 1000m)
		{
			num++;
			num2 /= 1024m;
		}
		return string.Format("{0:n" + decimalPlaces + "} {1}", num2, SizeSuffixes[num]);
	}
}
