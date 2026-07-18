using System.Xml.Linq;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public struct ThreeMfVertex
{
	private const string XAttributeName = "x";

	private const string YAttributeName = "y";

	private const string ZAttributeName = "z";

	internal static XName VertexName = XName.Get("vertex", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	public double X { get; set; }

	public double Y { get; set; }

	public double Z { get; set; }

	public ThreeMfVertex(double x, double y, double z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	internal XElement ToXElement()
	{
		return new XElement(VertexName, new XAttribute("x", X), new XAttribute("y", Y), new XAttribute("z", Z));
	}

	public override string ToString()
	{
		return $"({X}, {Y}, {Z})";
	}

	public static bool operator ==(ThreeMfVertex a, ThreeMfVertex b)
	{
		if ((object)a == (object)b)
		{
			return true;
		}
		if (a.X == b.X && a.Y == b.Y)
		{
			return a.Z == b.Z;
		}
		return false;
	}

	public static bool operator !=(ThreeMfVertex a, ThreeMfVertex b)
	{
		return !(a == b);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj is ThreeMfVertex)
		{
			return this == (ThreeMfVertex)obj;
		}
		return false;
	}

	internal static ThreeMfVertex ParseVertex(XElement element)
	{
		double x = element.AttributeDoubleValueOrThrow("x");
		double y = element.AttributeDoubleValueOrThrow("y");
		double z = element.AttributeDoubleValueOrThrow("z");
		return new ThreeMfVertex(x, y, z);
	}
}
