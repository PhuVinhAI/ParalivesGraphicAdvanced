using System;
using System.Collections.Generic;
using System.Xml.Linq;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfModelItem
{
	private const string ObjectIdAttributeName = "objectid";

	private const string PartNumberAttributeName = "partnumber";

	private static XName ItemName = XName.Get("item", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	private ThreeMfResource _obj;

	public ThreeMfResource Object
	{
		get
		{
			return _obj;
		}
		set
		{
			_obj = value ?? throw new ArgumentNullException("value");
		}
	}

	public ThreeMfMatrix Transform { get; set; }

	public string PartNumber { get; set; }

	public ThreeMfModelItem(ThreeMfResource obj)
	{
		Object = obj;
		Transform = ThreeMfMatrix.Identity;
	}

	internal XElement ToXElement(Dictionary<ThreeMfResource, int> resourceMap)
	{
		int num = resourceMap[Object];
		return new XElement(ItemName, new XAttribute("objectid", num), Transform.ToXAttribute(), string.IsNullOrEmpty(PartNumber) ? null : new XAttribute("partnumber", PartNumber));
	}

	internal static ThreeMfModelItem ParseItem(XElement element, Dictionary<int, ThreeMfResource> resourceMap)
	{
		if (!int.TryParse(element.AttributeValueOrThrow("objectid"), out var result) && !resourceMap.ContainsKey(result))
		{
			throw new ThreeMfParseException($"Invalid object id {result}.");
		}
		return new ThreeMfModelItem(resourceMap[result])
		{
			Transform = ThreeMfMatrix.ParseMatrix(element.Attribute("transform")),
			PartNumber = element.Attribute("partnumber")?.Value
		};
	}
}
