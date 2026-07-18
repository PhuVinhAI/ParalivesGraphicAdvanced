using System.Xml.Linq;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfColor : IThreeMfPropertyItem
{
	private const string ColorAttributeName = "color";

	internal static XName ColorName = XName.Get("color", "http://schemas.microsoft.com/3dmanufacturing/material/2015/02");

	public ThreeMfsRGBColor Color { get; set; }

	public ThreeMfColor(ThreeMfsRGBColor color)
	{
		Color = color;
	}

	internal XElement ToXElement()
	{
		return new XElement(ColorName, new XAttribute("color", Color.ToString()));
	}

	internal static ThreeMfColor ParseColor(XElement element)
	{
		return new ThreeMfColor(ThreeMfsRGBColor.Parse(element.AttributeValueOrThrow("color")));
	}
}
