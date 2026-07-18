using System.Globalization;
using System.Xml.Linq;

namespace IxMilia.ThreeMf.Extensions;

internal static class XmlExtensions
{
	public static string AttributeValueOrThrow(this XElement element, string attributeName, string errorMessage)
	{
		return (element.Attribute(attributeName) ?? throw new ThreeMfParseException(errorMessage)).Value;
	}

	public static string AttributeValueOrThrow(this XElement element, string attributeName)
	{
		return element.AttributeValueOrThrow(attributeName, "Expected attribute '" + attributeName + "'.");
	}

	public static int AttributeIntValueOrThrow(this XElement element, string attributeName)
	{
		if (!int.TryParse(element.AttributeValueOrThrow(attributeName), out var result))
		{
			throw new ThreeMfParseException("Unable to parse attribute '" + attributeName + "' as an int.");
		}
		return result;
	}

	public static double AttributeDoubleValueOrThrow(this XElement element, string attributeName)
	{
		if (!double.TryParse(element.AttributeValueOrThrow(attributeName), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			throw new ThreeMfParseException("Unable to parse  attribute '" + attributeName + "' as a double.");
		}
		return result;
	}
}
