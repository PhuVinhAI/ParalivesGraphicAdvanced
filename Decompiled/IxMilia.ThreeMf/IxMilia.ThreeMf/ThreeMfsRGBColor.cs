using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace IxMilia.ThreeMf;

public struct ThreeMfsRGBColor
{
	private static Regex ColorPattern = new Regex("^#([0-9A-F]{2}){3,4}$", RegexOptions.IgnoreCase);

	public byte R { get; set; }

	public byte G { get; set; }

	public byte B { get; set; }

	public byte A { get; set; }

	public ThreeMfsRGBColor(byte r, byte g, byte b)
		: this(r, g, b, byte.MaxValue)
	{
	}

	public ThreeMfsRGBColor(byte r, byte g, byte b, byte a)
	{
		R = r;
		G = g;
		B = b;
		A = a;
	}

	public static bool operator ==(ThreeMfsRGBColor a, ThreeMfsRGBColor b)
	{
		if ((object)a == (object)b)
		{
			return true;
		}
		if (a.R == b.R && a.G == b.G && a.B == b.B)
		{
			return a.A == b.A;
		}
		return false;
	}

	public static bool operator !=(ThreeMfsRGBColor a, ThreeMfsRGBColor b)
	{
		return !(a == b);
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is ThreeMfsRGBColor)
		{
			return this == (ThreeMfsRGBColor)obj;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return R.GetHashCode() ^ G.GetHashCode() ^ B.GetHashCode() ^ A.GetHashCode();
	}

	public override string ToString()
	{
		return $"#{R:X2}{G:X2}{B:X2}{A:X2}";
	}

	public static ThreeMfsRGBColor Parse(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (!ColorPattern.IsMatch(value))
		{
			throw new ThreeMfParseException("Invalid color string.");
		}
		uint num = uint.Parse(value.Substring(1), NumberStyles.HexNumber);
		if (value.Length == 7)
		{
			num <<= 8;
			num |= 0xFF;
		}
		uint num2 = (num & 0xFF000000u) >> 24;
		uint num3 = (num & 0xFF0000) >> 16;
		uint num4 = (num & 0xFF00) >> 8;
		uint num5 = num & 0xFF;
		return new ThreeMfsRGBColor((byte)num2, (byte)num3, (byte)num4, (byte)num5);
	}
}
