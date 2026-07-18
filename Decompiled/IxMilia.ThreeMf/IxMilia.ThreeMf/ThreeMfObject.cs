using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using IxMilia.ThreeMf.Collections;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfObject : ThreeMfResource
{
	private const string NameAttributeName = "name";

	private const string PartNumberAttributeName = "partnumber";

	private const string PropertyReferenceAttributeName = "pid";

	private const string PropertyIndexAttributeName = "pindex";

	private const string ThumbnailAttributeName = "thumbnail";

	private const string TypeAttributeName = "type";

	private const string ThumbnailRelationshipType = "http://schemas.openxmlformats.org/package/2006/relationships/metadata/thumbnail";

	internal const string ThumbnailPathPrefix = "/3D/Thumbnails/";

	internal static XName MeshName = XName.Get("mesh", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	internal static XName ComponentsName = XName.Get("components", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	private ThreeMfMesh _mesh;

	private Uri _thumbnailUri;

	public ThreeMfObjectType Type { get; set; }

	public IThreeMfPropertyResource PropertyResource { get; set; }

	public int PropertyIndex { get; set; }

	public string PartNumber { get; set; }

	public string Name { get; set; }

	public ThreeMfImageContentType ThumbnailContentType { get; set; }

	public byte[] ThumbnailData { get; set; }

	public ThreeMfMesh Mesh
	{
		get
		{
			return _mesh;
		}
		set
		{
			_mesh = value ?? throw new ArgumentNullException("value");
		}
	}

	public IList<ThreeMfComponent> Components { get; } = new ListNonNull<ThreeMfComponent>();

	public ThreeMfObject()
	{
		Type = ThreeMfObjectType.Model;
		Mesh = new ThreeMfMesh();
	}

	internal override XElement ToXElement(Dictionary<ThreeMfResource, int> resourceMap)
	{
		string text = null;
		if (ThumbnailData != null)
		{
			text = "/3D/Thumbnails/" + Guid.NewGuid().ToString("N") + ThumbnailContentType.ToExtensionString();
			_thumbnailUri = new Uri(text, UriKind.RelativeOrAbsolute);
		}
		else
		{
			_thumbnailUri = null;
		}
		return new XElement(ThreeMfResource.ObjectName, new XAttribute("id", base.Id), new XAttribute("type", Type.ToString().ToLowerInvariant()), (PropertyResource == null) ? null : new XAttribute[2]
		{
			new XAttribute("pid", resourceMap[(ThreeMfResource)PropertyResource]),
			new XAttribute("pindex", PropertyIndex)
		}, (text == null) ? null : new XAttribute("thumbnail", text), (PartNumber == null) ? null : new XAttribute("partnumber", PartNumber), (Name == null) ? null : new XAttribute("name", Name), Mesh.ToXElement(resourceMap), (Components.Count == 0) ? null : new XElement(ComponentsName, Components.Select((ThreeMfComponent c) => c.ToXElement(resourceMap))));
	}

	internal override void AfterPartAdded(Package package, PackagePart packagePart)
	{
		if (_thumbnailUri != null)
		{
			package.WriteBinary(_thumbnailUri.ToString(), ThumbnailContentType.ToContentTypeString(), ThumbnailData);
			packagePart.CreateRelationship(_thumbnailUri, TargetMode.Internal, "http://schemas.openxmlformats.org/package/2006/relationships/metadata/thumbnail");
		}
	}

	internal static ThreeMfObject ParseObject(XElement element, Dictionary<int, ThreeMfResource> resourceMap, Package package)
	{
		ThreeMfObject threeMfObject = new ThreeMfObject();
		threeMfObject.Id = element.AttributeIntValueOrThrow("id");
		threeMfObject.Type = ParseObjectType(element.Attribute("type")?.Value);
		threeMfObject.PartNumber = element.Attribute("partnumber")?.Value;
		threeMfObject.Name = element.Attribute("name")?.Value;
		XElement xElement = element.Element(MeshName);
		if (xElement != null)
		{
			threeMfObject.Mesh = ThreeMfMesh.ParseMesh(xElement, resourceMap);
		}
		string text = element.Attribute("thumbnail")?.Value;
		if (text != null)
		{
			threeMfObject.ThumbnailData = package.GetPartBytes(text);
		}
		XElement xElement2 = element.Element(ComponentsName);
		if (xElement2 != null)
		{
			foreach (XElement item2 in xElement2.Elements())
			{
				ThreeMfComponent item = ThreeMfComponent.ParseComponent(item2, resourceMap);
				threeMfObject.Components.Add(item);
			}
		}
		if (resourceMap.TryGetPropertyResource(element, "pid", out var propertyResource))
		{
			threeMfObject.PropertyResource = propertyResource;
			threeMfObject.PropertyIndex = propertyResource.ParseAndValidateRequiredResourceIndex(element, "pindex");
		}
		else if (element.Attribute("pid") == null && element.Attribute("pindex") != null)
		{
			throw new ThreeMfParseException("Attribute 'pindex' is only valid if 'pid' is also specified.");
		}
		return threeMfObject;
	}

	internal static ThreeMfObjectType ParseObjectType(string value)
	{
		switch (value)
		{
		case "model":
		case null:
			return ThreeMfObjectType.Model;
		case "support":
			return ThreeMfObjectType.Support;
		case "other":
			return ThreeMfObjectType.Other;
		default:
			throw new ThreeMfParseException("Invalid object type '" + value + "'.");
		}
	}
}
