using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace IxMilia.ThreeMf.Extensions;

internal static class IThreeMfPropertyResourceExtensions
{
	public static bool TryGetPropertyResource(this Dictionary<int, ThreeMfResource> resourceMap, XElement element, string attributeName, out IThreeMfPropertyResource propertyResource)
	{
		propertyResource = null;
		XAttribute xAttribute = element.Attribute(attributeName);
		if (xAttribute != null)
		{
			if (!int.TryParse(xAttribute.Value, out var result))
			{
				throw new ThreeMfParseException("Property reference index '" + xAttribute.Value + "' is not an int.");
			}
			if (resourceMap.ContainsKey(result))
			{
				propertyResource = resourceMap[result] as IThreeMfPropertyResource;
				if (propertyResource == null)
				{
					throw new ThreeMfParseException("Property resource was expected to be of type IThreeMfPropertyResource.");
				}
				return true;
			}
		}
		return false;
	}

	public static int ParseAndValidateRequiredResourceIndex(this IThreeMfPropertyResource propertyResource, XElement element, string attributeName)
	{
		int num = element.AttributeIntValueOrThrow(attributeName);
		propertyResource.ValidatePropertyIndex(num);
		return num;
	}

	public static int? ParseAndValidateOptionalResourceIndex(this IThreeMfPropertyResource propertyResource, XElement element, string attributeName)
	{
		XAttribute xAttribute = element.Attribute(attributeName);
		if (xAttribute == null)
		{
			return null;
		}
		if (!int.TryParse(xAttribute.Value, out var result))
		{
			throw new ThreeMfParseException("Property index '" + xAttribute.Value + "' is not an int.");
		}
		propertyResource.ValidatePropertyIndex(result);
		return result;
	}

	private static void ValidatePropertyIndex(this IThreeMfPropertyResource propertyResource, int index)
	{
		int num = (propertyResource.PropertyItems as IList<ThreeMfBase>)?.Count ?? (propertyResource.PropertyItems as IList<ThreeMfColor>)?.Count ?? (propertyResource.PropertyItems as IList<ThreeMfTexture2DCoordinate>)?.Count ?? (-1);
		if (num == -1)
		{
			num = propertyResource.PropertyItems.Count();
		}
		if (index < 0 || index >= num)
		{
			throw new ThreeMfParseException($"Property index is out of range.  Value must be [0, {num}).");
		}
	}
}
