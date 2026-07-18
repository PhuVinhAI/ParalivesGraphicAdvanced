using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace IxMilia.ThreeMf;

public class ThreeMfMesh
{
	private static XName VerticesName = XName.Get("vertices", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	private static XName TrianglesName = XName.Get("triangles", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	public IList<ThreeMfTriangle> Triangles { get; } = new List<ThreeMfTriangle>();

	internal XElement ToXElement(Dictionary<ThreeMfResource, int> resourceMap)
	{
		Dictionary<ThreeMfVertex, int> vertices = Triangles.SelectMany((ThreeMfTriangle t) => new ThreeMfVertex[3] { t.V1, t.V2, t.V3 }).Distinct().Select((ThreeMfVertex v, int i) => new { v, i })
			.ToDictionary(x => x.v, x => x.i);
		IEnumerable<XElement> content = vertices.Select((KeyValuePair<ThreeMfVertex, int> v) => v.Key.ToXElement());
		IEnumerable<XElement> content2 = Triangles.Select((ThreeMfTriangle t) => t.ToXElement(vertices, resourceMap));
		return new XElement(ThreeMfObject.MeshName, new XElement(VerticesName, content), new XElement(TrianglesName, content2));
	}

	internal static ThreeMfMesh ParseMesh(XElement element, Dictionary<int, ThreeMfResource> resourceMap)
	{
		if (element == null)
		{
			throw new ThreeMfParseException("Missing element <mesh>.");
		}
		List<ThreeMfVertex> list = new List<ThreeMfVertex>();
		foreach (XElement item3 in element.Element(VerticesName).Elements(ThreeMfVertex.VertexName))
		{
			ThreeMfVertex item = ThreeMfVertex.ParseVertex(item3);
			list.Add(item);
		}
		ThreeMfMesh threeMfMesh = new ThreeMfMesh();
		foreach (XElement item4 in element.Element(TrianglesName).Elements(ThreeMfTriangle.TriangleName))
		{
			ThreeMfTriangle item2 = ThreeMfTriangle.ParseTriangle(item4, list, resourceMap);
			threeMfMesh.Triangles.Add(item2);
		}
		return threeMfMesh;
	}
}
