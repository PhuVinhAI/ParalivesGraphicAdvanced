using System;
using System.Xml.Linq;

namespace IxMilia.ThreeMf;

public struct ThreeMfBoundingBox
{
	internal const string BoundingBoxAttributeName = "box";

	public double U { get; set; }

	public double V { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public bool IsDefault
	{
		get
		{
			if (U == 0.0 && V == 0.0 && Width == 1.0)
			{
				return Height == 1.0;
			}
			return false;
		}
	}

	public static ThreeMfBoundingBox Default => new ThreeMfBoundingBox(0.0, 0.0, 1.0, 1.0);

	public ThreeMfBoundingBox(double u, double v, double width, double height)
	{
		U = u;
		V = v;
		Width = width;
		Height = height;
	}

	internal XAttribute ToXAttribute()
	{
		if (IsDefault)
		{
			return null;
		}
		return new XAttribute("box", $"{U} {V} {Width} {Height}");
	}

	internal static ThreeMfBoundingBox ParseBoundingBox(string value)
	{
		if (value == null)
		{
			return Default;
		}
		string[] array = value.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 4)
		{
			throw new ThreeMfParseException("Bounding box requires 4 values.");
		}
		if (!double.TryParse(array[0], out var result) || !double.TryParse(array[1], out var result2) || !double.TryParse(array[2], out var result3) || !double.TryParse(array[3], out var result4))
		{
			throw new ThreeMfParseException("Invalid value in bounding box.");
		}
		return new ThreeMfBoundingBox(result, result2, result3, result4);
	}
}
