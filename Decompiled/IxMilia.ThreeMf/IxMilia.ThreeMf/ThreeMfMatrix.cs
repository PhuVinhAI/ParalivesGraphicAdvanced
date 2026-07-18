using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace IxMilia.ThreeMf;

public struct ThreeMfMatrix
{
	internal const string TransformAttributeName = "transform";

	public double M00 { get; set; }

	public double M01 { get; set; }

	public double M02 { get; set; }

	public double M10 { get; set; }

	public double M11 { get; set; }

	public double M12 { get; set; }

	public double M20 { get; set; }

	public double M21 { get; set; }

	public double M22 { get; set; }

	public double M30 { get; set; }

	public double M31 { get; set; }

	public double M32 { get; set; }

	public bool IsIdentity
	{
		get
		{
			if (M00 == 1.0 && M01 == 0.0 && M02 == 0.0 && M10 == 0.0 && M11 == 1.0 && M12 == 0.0 && M20 == 0.0 && M21 == 0.0 && M22 == 1.0 && M30 == 0.0 && M31 == 0.0)
			{
				return M32 == 0.0;
			}
			return false;
		}
	}

	public static ThreeMfMatrix Identity => new ThreeMfMatrix(1.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0);

	public ThreeMfMatrix(double m00, double m01, double m02, double m10, double m11, double m12, double m20, double m21, double m22, double m30, double m31, double m32)
	{
		this = default(ThreeMfMatrix);
		M00 = m00;
		M01 = m01;
		M02 = m02;
		M10 = m10;
		M11 = m11;
		M12 = m12;
		M20 = m20;
		M21 = m21;
		M22 = m22;
		M30 = m30;
		M31 = m31;
		M32 = m32;
	}

	public ThreeMfVertex Transform(ThreeMfVertex v)
	{
		double x = v.X * M00 + v.Y * M10 + v.Z * M20 + M30;
		double y = v.Y * M01 + v.Y * M11 + v.Z * M21 + M31;
		double z = v.Z * M02 + v.Y * M12 + v.Z * M22 + M32;
		return new ThreeMfVertex(x, y, z);
	}

	internal XAttribute ToXAttribute()
	{
		if (IsIdentity)
		{
			return null;
		}
		double[] values = new double[12]
		{
			M00, M01, M02, M10, M11, M12, M20, M21, M22, M30,
			M31, M32
		};
		return new XAttribute("transform", string.Join(" ", values));
	}

	internal static ThreeMfMatrix ParseMatrix(XAttribute attribute)
	{
		if (attribute == null)
		{
			return Identity;
		}
		string[] array = attribute.Value.Split(' ');
		if (array.Length != 12)
		{
			throw new ThreeMfParseException("Expected 12 parts to parse transform matrix.");
		}
		List<double> list = array.Select((string p) => double.Parse(p, CultureInfo.InvariantCulture)).ToList();
		return new ThreeMfMatrix(list[0], list[1], list[2], list[3], list[4], list[5], list[6], list[7], list[8], list[9], list[10], list[11]);
	}

	public static bool operator ==(ThreeMfMatrix a, ThreeMfMatrix b)
	{
		if ((object)a == (object)b)
		{
			return true;
		}
		if (a.M00 == b.M00 && a.M01 == b.M01 && a.M02 == b.M02 && a.M10 == b.M10 && a.M11 == b.M11 && a.M12 == b.M12 && a.M20 == b.M20 && a.M21 == b.M21 && a.M22 == b.M22 && a.M30 == b.M30 && a.M31 == b.M31)
		{
			return a.M32 == b.M32;
		}
		return false;
	}

	public static bool operator !=(ThreeMfMatrix a, ThreeMfMatrix b)
	{
		return !(a == b);
	}

	public override int GetHashCode()
	{
		return M00.GetHashCode() ^ M01.GetHashCode() ^ M02.GetHashCode() ^ M10.GetHashCode() ^ M11.GetHashCode() ^ M12.GetHashCode() ^ M20.GetHashCode() ^ M21.GetHashCode() ^ M22.GetHashCode() ^ M30.GetHashCode() ^ M31.GetHashCode() ^ M32.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj is ThreeMfMatrix)
		{
			return this == (ThreeMfMatrix)obj;
		}
		return false;
	}
}
