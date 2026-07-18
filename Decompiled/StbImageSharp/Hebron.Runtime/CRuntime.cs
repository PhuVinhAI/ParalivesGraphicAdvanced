using System;
using System.Runtime.InteropServices;

namespace Hebron.Runtime;

public static class CRuntime
{
	private static readonly string numbers = "0123456789";

	public unsafe static void* malloc(ulong size)
	{
		return malloc((long)size);
	}

	public unsafe static void* malloc(long size)
	{
		IntPtr intPtr = Marshal.AllocHGlobal((int)size);
		MemoryStats.Allocated();
		return intPtr.ToPointer();
	}

	public unsafe static void free(void* a)
	{
		if (a != null)
		{
			Marshal.FreeHGlobal(new IntPtr(a));
			MemoryStats.Freed();
		}
	}

	public unsafe static void memcpy(void* a, void* b, long size)
	{
		byte* ptr = (byte*)a;
		byte* ptr2 = (byte*)b;
		for (long num = 0L; num < size; num++)
		{
			*(ptr++) = *(ptr2++);
		}
	}

	public unsafe static void memcpy(void* a, void* b, ulong size)
	{
		memcpy(a, b, (long)size);
	}

	public unsafe static void memmove(void* a, void* b, long size)
	{
		void* ptr = null;
		try
		{
			ptr = malloc(size);
			memcpy(ptr, b, size);
			memcpy(a, ptr, size);
		}
		finally
		{
			if (ptr != null)
			{
				free(ptr);
			}
		}
	}

	public unsafe static void memmove(void* a, void* b, ulong size)
	{
		memmove(a, b, (long)size);
	}

	public unsafe static int memcmp(void* a, void* b, long size)
	{
		int num = 0;
		byte* ptr = (byte*)a;
		byte* ptr2 = (byte*)b;
		for (long num2 = 0L; num2 < size; num2++)
		{
			if (*ptr != *ptr2)
			{
				num++;
			}
			ptr++;
			ptr2++;
		}
		return num;
	}

	public unsafe static int memcmp(void* a, void* b, ulong size)
	{
		return memcmp(a, b, (long)size);
	}

	public unsafe static int memcmp(byte* a, byte[] b, ulong size)
	{
		fixed (byte* ptr = b)
		{
			void* b2 = ptr;
			return memcmp(a, b2, (long)size);
		}
	}

	public unsafe static void memset(void* ptr, int value, long size)
	{
		byte* ptr2 = (byte*)ptr;
		byte b = (byte)value;
		for (long num = 0L; num < size; num++)
		{
			*(ptr2++) = b;
		}
	}

	public unsafe static void memset(void* ptr, int value, ulong size)
	{
		memset(ptr, value, (long)size);
	}

	public static uint _lrotl(uint x, int y)
	{
		return (x << y) | (x >> 32 - y);
	}

	public unsafe static void* realloc(void* a, long newSize)
	{
		if (a == null)
		{
			return malloc(newSize);
		}
		return Marshal.ReAllocHGlobal(new IntPtr(a), new IntPtr(newSize)).ToPointer();
	}

	public unsafe static void* realloc(void* a, ulong newSize)
	{
		return realloc(a, (long)newSize);
	}

	public static int abs(int v)
	{
		return Math.Abs(v);
	}

	public static double pow(double a, double b)
	{
		return Math.Pow(a, b);
	}

	public static void SetArray<T>(T[] data, T value)
	{
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = value;
		}
	}

	public static double ldexp(double number, int exponent)
	{
		return number * Math.Pow(2.0, exponent);
	}

	public unsafe static int strcmp(sbyte* src, string token)
	{
		int num = 0;
		for (int i = 0; i < token.Length; i++)
		{
			if (src[i] != token[i])
			{
				num++;
			}
		}
		return num;
	}

	public unsafe static int strncmp(sbyte* src, string token, ulong size)
	{
		int num = 0;
		for (int i = 0; i < Math.Min(token.Length, (int)size); i++)
		{
			if (src[i] != token[i])
			{
				num++;
			}
		}
		return num;
	}

	public unsafe static long strtol(sbyte* start, sbyte** end, int radix)
	{
		int num = 0;
		sbyte* ptr = start;
		while (numbers.IndexOf((char)(*ptr)) != -1)
		{
			ptr++;
			num++;
		}
		long num2 = 0L;
		ptr = start;
		while (num > 0)
		{
			long num3 = numbers.IndexOf((char)(*ptr));
			long num4 = (long)Math.Pow(10.0, num - 1);
			num2 += num3 * num4;
			ptr++;
			num--;
		}
		if (end != null)
		{
			*end = ptr;
		}
		return num2;
	}
}
