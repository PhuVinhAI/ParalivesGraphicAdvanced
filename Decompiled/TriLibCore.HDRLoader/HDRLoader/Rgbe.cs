using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Unity.Collections;
using UnityEngine;

namespace HDRLoader;

internal class Rgbe
{
	internal class Header
	{
		private readonly int _valid;

		public float Exposure { get; }

		public float Gamma { get; }

		public int Height { get; }

		public string ProgramType { get; }

		public int Width { get; }

		public bool IsExposureValid => (_valid & 4) != 0;

		public bool IsGammaValid => (_valid & 2) != 0;

		public bool IsProgramTypeValid => (_valid & 1) != 0;

		public Header(int valid, string programType, float gamma, float exposure, int width, int height)
		{
			_valid = valid;
			ProgramType = programType;
			Gamma = gamma;
			Exposure = exposure;
			Width = width;
			Height = height;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (IsProgramTypeValid)
			{
				stringBuilder.Append(" Program type: ");
				stringBuilder.Append(ProgramType);
			}
			stringBuilder.Append(" Gamma");
			if (IsGammaValid)
			{
				stringBuilder.Append(" [valid]");
			}
			stringBuilder.Append(": ");
			stringBuilder.Append(Gamma);
			stringBuilder.Append(" Exposure");
			if (IsExposureValid)
			{
				stringBuilder.Append(" [valid]");
			}
			stringBuilder.Append(": ");
			stringBuilder.Append(Exposure);
			stringBuilder.Append(" Width: ");
			stringBuilder.Append(Width);
			stringBuilder.Append(" Height: ");
			stringBuilder.Append(Height);
			return stringBuilder.ToString();
		}
	}

	private const string ExposureString = "EXPOSURE=";

	private const string GammaString = "GAMMA=";

	private const int ValidExposure = 4;

	private const int ValidGamma = 2;

	private const int ValidProgramtype = 1;

	private const string WidthHeightPattern = "-Y (\\d+) \\+X (\\d+)";

	public static Header ReadHeader(BinaryReader @in)
	{
		int num = 0;
		string programType = null;
		float gamma = 1f;
		float exposure = 1f;
		int width = 0;
		int height = 0;
		string text = @in.ReadLine();
		if (text == null)
		{
			throw new IOException("Unexpected EOF reading magic token");
		}
		if (text[0] == '#' && text[1] == '?')
		{
			num |= 1;
			programType = text.Substring(2);
			text = @in.ReadLine();
			if (text == null)
			{
				throw new IOException("Unexpected EOF reading line after magic token");
			}
		}
		bool flag = false;
		bool flag2 = false;
		while (!flag2)
		{
			if (text.Equals("FORMAT=32-bit_rle_rgbe"))
			{
				flag = true;
			}
			else if (text.StartsWith("GAMMA="))
			{
				num |= 2;
				gamma = Convert.ToSingle(text.Substring("GAMMA=".Length), CultureInfo.InvariantCulture);
			}
			else if (text.StartsWith("EXPOSURE="))
			{
				num |= 4;
				exposure = Convert.ToSingle(text.Substring("EXPOSURE=".Length), CultureInfo.InvariantCulture);
			}
			else
			{
				Match match = Regex.Match(text, "-Y (\\d+) \\+X (\\d+)", RegexOptions.IgnoreCase);
				if (match.Success)
				{
					width = Convert.ToInt32(match.Groups[2].Value);
					height = Convert.ToInt32(match.Groups[1].Value);
					flag2 = true;
				}
			}
			if (!flag2)
			{
				text = @in.ReadLine();
				if (text == null)
				{
					throw new IOException("Unexpected EOF reading header");
				}
			}
		}
		if (!flag)
		{
			throw new IOException("No FORMAT specifier found");
		}
		return new Header(num, programType, gamma, exposure, width, height);
	}

	private static void ReadPixelsRaw(BinaryReader @in, byte[] data, int offset, int numpixels)
	{
		int value = 4 * numpixels;
		@in.ReadFully(data, offset, value);
	}

	public static void ReadPixelsRawRle(BinaryReader @in, byte[] data, int offset, int scanline_width, int num_scanlines)
	{
		byte[] array = new byte[4];
		byte[] array2 = null;
		byte[] array3 = new byte[2];
		if (scanline_width < 8 || scanline_width > 32767)
		{
			ReadPixelsRaw(@in, data, offset, scanline_width * num_scanlines);
		}
		while (num_scanlines > 0)
		{
			@in.ReadFully(array);
			if (array[0] != 2 || array[1] != 2 || (array[2] & 0x80) != 0)
			{
				data[offset++] = array[0];
				data[offset++] = array[1];
				data[offset++] = array[2];
				data[offset++] = array[3];
				ReadPixelsRaw(@in, array, offset, scanline_width * num_scanlines - 1);
			}
			if ((((array[2] & 0xFF) << 8) | (array[3] & 0xFF)) != scanline_width)
			{
				throw new IOException("Wrong scanline width " + (((array[2] & 0xFF) << 8) | (array[3] & 0xFF)) + ", expected " + scanline_width);
			}
			if (array2 == null)
			{
				array2 = new byte[4 * scanline_width];
			}
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				int num2 = (i + 1) * scanline_width;
				while (num < num2)
				{
					@in.ReadFully(array3);
					int num3;
					if ((array3[0] & 0xFF) > 128)
					{
						num3 = (array3[0] & 0xFF) - 128;
						if (num3 == 0 || num3 > num2 - num)
						{
							throw new IOException("Bad scanline data");
						}
						while (num3-- > 0)
						{
							array2[num++] = array3[1];
						}
						continue;
					}
					num3 = array3[0] & 0xFF;
					if (num3 == 0 || num3 > num2 - num)
					{
						throw new IOException("Bad scanline data");
					}
					array2[num++] = array3[1];
					if (--num3 > 0)
					{
						@in.ReadFully(array2, num, num3);
						num += num3;
					}
				}
			}
			for (int j = 0; j < scanline_width; j++)
			{
				data[offset++] = array2[j];
				data[offset++] = array2[j + scanline_width];
				data[offset++] = array2[j + 2 * scanline_width];
				data[offset++] = array2[j + 3 * scanline_width];
			}
			num_scanlines--;
		}
	}

	public void Rgbe2Float(NativeArray<float> rgba, byte[] rgbe, int rgbeIndex, int rgbaIndex)
	{
		if (rgbe[rgbeIndex + 3] != 0)
		{
			float num = Mathf.Pow(2f, (rgbe[rgbeIndex + 3] & 0xFF) - 136);
			float r = (float)(rgbe[rgbeIndex] & 0xFF) * num;
			float g = (float)(rgbe[rgbeIndex + 1] & 0xFF) * num;
			float b = (float)(rgbe[rgbeIndex + 2] & 0xFF) * num;
			float a = 1f;
			Color gamma = new Color(r, g, b, a).gamma;
			rgba[rgbaIndex] = gamma.r;
			rgba[rgbaIndex + 1] = gamma.g;
			rgba[rgbaIndex + 2] = gamma.b;
			rgba[rgbaIndex + 3] = gamma.a;
		}
		else
		{
			rgba[rgbaIndex] = 0f;
			rgba[rgbaIndex + 1] = 0f;
			rgba[rgbaIndex + 2] = 0f;
			rgba[rgbaIndex + 3] = 1f;
		}
	}
}
