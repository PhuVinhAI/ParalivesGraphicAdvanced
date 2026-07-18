using System.Collections.Generic;
using System.Xml.Linq;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public struct ThreeMfTriangle
{
	private const string V1AttributeName = "v1";

	private const string V2AttributeName = "v2";

	private const string V3AttributeName = "v3";

	private const string PropertyIndexAttributeName = "pid";

	private const string V1PropertyAttributeName = "p1";

	private const string V2PropertyAttributeName = "p2";

	private const string V3PropertyAttributeName = "p3";

	internal static XName TriangleName = XName.Get("triangle", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	public ThreeMfVertex V1 { get; set; }

	public ThreeMfVertex V2 { get; set; }

	public ThreeMfVertex V3 { get; set; }

	public IThreeMfPropertyResource PropertyResource { get; set; }

	public int? V1PropertyIndex { get; set; }

	public int? V2PropertyIndex { get; set; }

	public int? V3PropertyIndex { get; set; }

	public ThreeMfTriangle(ThreeMfVertex v1, ThreeMfVertex v2, ThreeMfVertex v3)
	{
		V1 = v1;
		V2 = v2;
		V3 = v3;
		PropertyResource = null;
		V1PropertyIndex = null;
		V2PropertyIndex = null;
		V3PropertyIndex = null;
	}

	internal XElement ToXElement(Dictionary<ThreeMfVertex, int> vertices, Dictionary<ThreeMfResource, int> resourceMap)
	{
		return new XElement(TriangleName, new XAttribute("v1", vertices[V1]), new XAttribute("v2", vertices[V2]), new XAttribute("v3", vertices[V3]), (PropertyResource == null) ? null : new XAttribute[4]
		{
			new XAttribute("pid", resourceMap[(ThreeMfResource)PropertyResource]),
			(!V1PropertyIndex.HasValue) ? null : new XAttribute("p1", V1PropertyIndex.GetValueOrDefault()),
			(!V2PropertyIndex.HasValue) ? null : new XAttribute("p2", V2PropertyIndex.GetValueOrDefault()),
			(!V3PropertyIndex.HasValue) ? null : new XAttribute("p3", V3PropertyIndex.GetValueOrDefault())
		});
	}

	internal static ThreeMfTriangle ParseTriangle(XElement triangleElement, IList<ThreeMfVertex> vertices, Dictionary<int, ThreeMfResource> resourceMap)
	{
		int num = triangleElement.AttributeIntValueOrThrow("v1");
		int num2 = triangleElement.AttributeIntValueOrThrow("v2");
		int num3 = triangleElement.AttributeIntValueOrThrow("v3");
		if (num == num2 || num == num3 || num2 == num3)
		{
			throw new ThreeMfParseException("Triangle must specify distinct indices.");
		}
		if (num < 0 || num >= vertices.Count || num2 < 0 || num2 >= vertices.Count || num3 < 0 || num3 >= vertices.Count)
		{
			throw new ThreeMfParseException("Triangle vertex index does not exist.");
		}
		ThreeMfTriangle result = new ThreeMfTriangle(vertices[num], vertices[num2], vertices[num3]);
		if (resourceMap.TryGetPropertyResource(triangleElement, "pid", out var propertyResource))
		{
			result.PropertyResource = propertyResource;
			result.V1PropertyIndex = propertyResource.ParseAndValidateOptionalResourceIndex(triangleElement, "p1");
			result.V2PropertyIndex = propertyResource.ParseAndValidateOptionalResourceIndex(triangleElement, "p2");
			result.V3PropertyIndex = propertyResource.ParseAndValidateOptionalResourceIndex(triangleElement, "p3");
		}
		return result;
	}
}
