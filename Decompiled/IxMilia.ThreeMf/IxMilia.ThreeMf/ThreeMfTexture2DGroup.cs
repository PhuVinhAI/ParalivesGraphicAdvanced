using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using IxMilia.ThreeMf.Collections;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfTexture2DGroup : ThreeMfResource, IThreeMfPropertyResource
{
	private const string TextureIdAttributeName = "texid";

	public IList<ThreeMfTexture2DCoordinate> Coordinates { get; } = new ListNonNull<ThreeMfTexture2DCoordinate>();

	public ThreeMfTexture2D Texture { get; set; }

	IEnumerable<IThreeMfPropertyItem> IThreeMfPropertyResource.PropertyItems => Coordinates;

	public ThreeMfTexture2DGroup(ThreeMfTexture2D texture)
	{
		Texture = texture;
	}

	internal override XElement ToXElement(Dictionary<ThreeMfResource, int> resourceMap)
	{
		return new XElement(ThreeMfResource.Texture2DGroupName, new XAttribute("id", base.Id), new XAttribute("texid", resourceMap[Texture]), Coordinates.Select((ThreeMfTexture2DCoordinate c) => c.ToXElement()));
	}

	internal static ThreeMfTexture2DGroup ParseTexture2DGroup(XElement element, Dictionary<int, ThreeMfResource> resourceMap)
	{
		ThreeMfTexture2DGroup threeMfTexture2DGroup = new ThreeMfTexture2DGroup(resourceMap[element.AttributeIntValueOrThrow("texid")] as ThreeMfTexture2D);
		threeMfTexture2DGroup.Id = element.AttributeIntValueOrThrow("id");
		foreach (XElement item2 in element.Elements(ThreeMfTexture2DCoordinate.Texture2DCoordinateName))
		{
			ThreeMfTexture2DCoordinate item = ThreeMfTexture2DCoordinate.ParseCoordinate(item2);
			threeMfTexture2DGroup.Coordinates.Add(item);
		}
		return threeMfTexture2DGroup;
	}
}
