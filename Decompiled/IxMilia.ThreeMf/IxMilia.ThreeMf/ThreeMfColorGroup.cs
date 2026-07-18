using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using IxMilia.ThreeMf.Collections;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfColorGroup : ThreeMfResource, IThreeMfPropertyResource
{
	public IList<ThreeMfColor> Colors { get; } = new ListNonNull<ThreeMfColor>();

	IEnumerable<IThreeMfPropertyItem> IThreeMfPropertyResource.PropertyItems => Colors;

	internal override XElement ToXElement(Dictionary<ThreeMfResource, int> resourceMap)
	{
		return new XElement(ThreeMfResource.ColorGroupName, new XAttribute("id", base.Id), Colors.Select((ThreeMfColor c) => c.ToXElement()));
	}

	internal static ThreeMfColorGroup ParseColorGroup(XElement element)
	{
		ThreeMfColorGroup threeMfColorGroup = new ThreeMfColorGroup();
		threeMfColorGroup.Id = element.AttributeIntValueOrThrow("id");
		foreach (XElement item2 in element.Elements(ThreeMfColor.ColorName))
		{
			ThreeMfColor item = ThreeMfColor.ParseColor(item2);
			threeMfColorGroup.Colors.Add(item);
		}
		return threeMfColorGroup;
	}
}
