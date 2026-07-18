using System.Xml.Linq;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfTexture2DCoordinate : IThreeMfPropertyItem
{
	private const string UAttributeName = "u";

	private const string VAttributeName = "v";

	internal static XName Texture2DCoordinateName = XName.Get("tex2coord", "http://schemas.microsoft.com/3dmanufacturing/material/2015/02");

	public double U { get; set; }

	public double V { get; set; }

	public ThreeMfTexture2DCoordinate(double u, double v)
	{
		U = u;
		V = v;
	}

	internal XElement ToXElement()
	{
		return new XElement(Texture2DCoordinateName, new XAttribute("u", U), new XAttribute("v", V));
	}

	internal static ThreeMfTexture2DCoordinate ParseCoordinate(XElement element)
	{
		double u = element.AttributeDoubleValueOrThrow("u");
		double v = element.AttributeDoubleValueOrThrow("v");
		return new ThreeMfTexture2DCoordinate(u, v);
	}
}
