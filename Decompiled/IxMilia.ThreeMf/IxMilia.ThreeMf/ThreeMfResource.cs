using System.Collections.Generic;
using System.Xml.Linq;

namespace IxMilia.ThreeMf;

public abstract class ThreeMfResource
{
	protected const string IdAttributeName = "id";

	internal static XName ObjectName = XName.Get("object", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	internal static XName BaseMaterialsName = XName.Get("basematerials", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	internal static XName ColorGroupName = XName.Get("colorgroup", "http://schemas.microsoft.com/3dmanufacturing/material/2015/02");

	internal static XName Texture2DName = XName.Get("texture2d", "http://schemas.microsoft.com/3dmanufacturing/material/2015/02");

	internal static XName Texture2DGroupName = XName.Get("texture2dgroup", "http://schemas.microsoft.com/3dmanufacturing/material/2015/02");

	public int Id { get; internal set; }

	internal abstract XElement ToXElement(Dictionary<ThreeMfResource, int> resourceMap);

	internal virtual void AfterPartAdded(Package package, PackagePart packagePart)
	{
	}

	internal static ThreeMfResource ParseResource(XElement element, Dictionary<int, ThreeMfResource> resourceMap, Package package)
	{
		if (element.Name == ObjectName)
		{
			return ThreeMfObject.ParseObject(element, resourceMap, package);
		}
		if (element.Name == BaseMaterialsName)
		{
			return ThreeMfBaseMaterials.ParseBaseMaterials(element);
		}
		if (element.Name == ColorGroupName)
		{
			return ThreeMfColorGroup.ParseColorGroup(element);
		}
		if (element.Name == Texture2DName)
		{
			return ThreeMfTexture2D.ParseTexture(element, package);
		}
		if (element.Name == Texture2DGroupName)
		{
			return ThreeMfTexture2DGroup.ParseTexture2DGroup(element, resourceMap);
		}
		return null;
	}
}
