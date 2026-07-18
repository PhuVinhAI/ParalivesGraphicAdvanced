using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using IxMilia.ThreeMf.Collections;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfBaseMaterials : ThreeMfResource, IThreeMfPropertyResource
{
	public IList<ThreeMfBase> Bases { get; } = new ListNonNull<ThreeMfBase>();

	IEnumerable<IThreeMfPropertyItem> IThreeMfPropertyResource.PropertyItems => Bases;

	internal override XElement ToXElement(Dictionary<ThreeMfResource, int> resourceMap)
	{
		return new XElement(ThreeMfResource.BaseMaterialsName, new XAttribute("id", base.Id), Bases.Select((ThreeMfBase b) => b.ToXElement()));
	}

	internal static ThreeMfBaseMaterials ParseBaseMaterials(XElement element)
	{
		ThreeMfBaseMaterials threeMfBaseMaterials = new ThreeMfBaseMaterials();
		threeMfBaseMaterials.Id = element.AttributeIntValueOrThrow("id");
		foreach (XElement item2 in element.Elements(ThreeMfBase.BaseName))
		{
			ThreeMfBase item = ThreeMfBase.ParseBaseMaterial(item2);
			threeMfBaseMaterials.Bases.Add(item);
		}
		return threeMfBaseMaterials;
	}
}
