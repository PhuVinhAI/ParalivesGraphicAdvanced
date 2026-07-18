using System.Xml.Linq;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfBase : IThreeMfPropertyItem
{
	private const string NameAttributeName = "name";

	private const string DisplayColorAttributeName = "displaycolor";

	internal static XName BaseName = XName.Get("base", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	public string Name { get; set; }

	public ThreeMfsRGBColor Color { get; set; }

	public ThreeMfBase(string name, ThreeMfsRGBColor color)
	{
		Name = name;
		Color = color;
	}

	internal XElement ToXElement()
	{
		return new XElement(BaseName, new XAttribute("name", Name), new XAttribute("displaycolor", Color.ToString()));
	}

	internal static ThreeMfBase ParseBaseMaterial(XElement baseElement)
	{
		string name = baseElement.AttributeValueOrThrow("name");
		ThreeMfsRGBColor color = ThreeMfsRGBColor.Parse(baseElement.AttributeValueOrThrow("displaycolor"));
		return new ThreeMfBase(name, color);
	}
}
