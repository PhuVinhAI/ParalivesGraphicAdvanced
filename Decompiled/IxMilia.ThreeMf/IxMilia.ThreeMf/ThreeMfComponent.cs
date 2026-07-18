using System;
using System.Collections.Generic;
using System.Xml.Linq;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfComponent
{
	private const string ObjectIdAttributeName = "objectid";

	private const string TransformAttributeName = "transform";

	internal static XName ComponentName = XName.Get("component", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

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

	public ThreeMfComponent(ThreeMfResource obj, ThreeMfMatrix transform)
	{
		Object = obj;
		Transform = transform;
	}

	internal XElement ToXElement(Dictionary<ThreeMfResource, int> resourceMap)
	{
		int num = resourceMap[Object];
		return new XElement(ComponentName, new XAttribute("objectid", num), Transform.ToXAttribute());
	}

	internal static ThreeMfComponent ParseComponent(XElement element, Dictionary<int, ThreeMfResource> resourceMap)
	{
		if (element == null)
		{
			return null;
		}
		if (!int.TryParse(element.AttributeValueOrThrow("objectid"), out var result) && !resourceMap.ContainsKey(result))
		{
			throw new ThreeMfParseException($"Invalid object id {result}.");
		}
		ThreeMfResource obj = resourceMap[result];
		ThreeMfMatrix transform = ThreeMfMatrix.ParseMatrix(element.Attribute("transform"));
		return new ThreeMfComponent(obj, transform);
	}
}
