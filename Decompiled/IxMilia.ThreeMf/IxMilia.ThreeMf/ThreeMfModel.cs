using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using IxMilia.ThreeMf.Collections;

namespace IxMilia.ThreeMf;

public class ThreeMfModel
{
	internal const string ModelNamespace = "http://schemas.microsoft.com/3dmanufacturing/core/2015/02";

	internal const string MaterialNamespace = "http://schemas.microsoft.com/3dmanufacturing/material/2015/02";

	private const string Metadata_Title = "Title";

	private const string Metadata_Designer = "Designer";

	private const string Metadata_Description = "Description";

	private const string Metadata_Copyright = "Copyright";

	private const string Metadata_LicenseTerms = "LicenseTerms";

	private const string Metadata_Rating = "Rating";

	private const string Metadata_CreationDate = "CreationDate";

	private const string Metadata_ModificationDate = "ModificationDate";

	private const string UnitAttributeName = "unit";

	private const string NameAttributeName = "name";

	private const string RequiredExtensionsAttributeName = "requiredextensions";

	private const string DefaultLanguage = "en-US";

	private static XName ModelName = XName.Get("model", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	private static XName BuildName = XName.Get("build", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	internal static XName ResourcesName = XName.Get("resources", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	private static XName MetadataName = XName.Get("metadata", "http://schemas.microsoft.com/3dmanufacturing/core/2015/02");

	private static XName XmlLanguageAttributeName = XNamespace.Xml + "lang";

	private static HashSet<string> KnownExtensionNamespaces = new HashSet<string> { "http://schemas.microsoft.com/3dmanufacturing/core/2015/02", "http://schemas.microsoft.com/3dmanufacturing/material/2015/02" };

	public ThreeMfModelUnits ModelUnits { get; set; }

	public string Title { get; set; }

	public string Designer { get; set; }

	public string Description { get; set; }

	public string Copyright { get; set; }

	public string LicenseTerms { get; set; }

	public string Rating { get; set; }

	public string CreationDate { get; set; }

	public string ModificationDate { get; set; }

	public IList<ThreeMfResource> Resources { get; } = new ListNonNull<ThreeMfResource>();

	public IList<ThreeMfModelItem> Items { get; } = new ListNonNull<ThreeMfModelItem>();

	public ThreeMfModel()
	{
		ModelUnits = ThreeMfModelUnits.Millimeter;
	}

	private void ParseModelUnits(string value)
	{
		switch (value)
		{
		case "micron":
			ModelUnits = ThreeMfModelUnits.Micron;
			break;
		case "millimeter":
			ModelUnits = ThreeMfModelUnits.Millimeter;
			break;
		case "centimeter":
			ModelUnits = ThreeMfModelUnits.Centimeter;
			break;
		case "inch":
			ModelUnits = ThreeMfModelUnits.Inch;
			break;
		case "foot":
			ModelUnits = ThreeMfModelUnits.Foot;
			break;
		case "meter":
			ModelUnits = ThreeMfModelUnits.Meter;
			break;
		case null:
			ModelUnits = ThreeMfModelUnits.Millimeter;
			break;
		default:
			throw new ThreeMfParseException("Unsupported model unit '" + value + "'");
		}
	}

	internal static ThreeMfModel LoadXml(XElement root, Package package)
	{
		ThreeMfModel threeMfModel = new ThreeMfModel();
		threeMfModel.ParseModelUnits(root.Attribute("unit")?.Value);
		foreach (string item in from prefix in (root.Attribute("requiredextensions")?.Value ?? string.Empty).Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
			select root.GetNamespaceOfPrefix(prefix).NamespaceName)
		{
			if (!KnownExtensionNamespaces.Contains(item))
			{
				throw new ThreeMfParseException("The required namespace '" + item + "' is not supported.");
			}
		}
		threeMfModel.Title = GetMetadataValue(root, "Title");
		threeMfModel.Designer = GetMetadataValue(root, "Designer");
		threeMfModel.Description = GetMetadataValue(root, "Description");
		threeMfModel.Copyright = GetMetadataValue(root, "Copyright");
		threeMfModel.LicenseTerms = GetMetadataValue(root, "LicenseTerms");
		threeMfModel.Rating = GetMetadataValue(root, "Rating");
		threeMfModel.CreationDate = GetMetadataValue(root, "CreationDate");
		threeMfModel.ModificationDate = GetMetadataValue(root, "ModificationDate");
		Dictionary<int, ThreeMfResource> resourceMap = threeMfModel.ParseResources(root.Element(ResourcesName), package);
		threeMfModel.ParseBuild(root.Element(BuildName), resourceMap);
		return threeMfModel;
	}

	internal XElement ToXElement(Package package)
	{
		HashSet<ThreeMfResource> hashSet = new HashSet<ThreeMfResource>(Resources);
		foreach (ThreeMfModelItem item in Items)
		{
			if (hashSet.Add(item.Object))
			{
				Resources.Add(item.Object);
			}
		}
		foreach (ThreeMfResource item2 in Resources.ToList())
		{
			if (item2 is ThreeMfObject threeMfObject)
			{
				foreach (ThreeMfComponent component in threeMfObject.Components)
				{
					if (hashSet.Add(component.Object))
					{
						Resources.Insert(0, component.Object);
					}
				}
				if (threeMfObject.PropertyResource != null && hashSet.Add((ThreeMfResource)threeMfObject.PropertyResource))
				{
					Resources.Insert(0, (ThreeMfResource)threeMfObject.PropertyResource);
				}
				foreach (ThreeMfTriangle triangle in threeMfObject.Mesh.Triangles)
				{
					if (triangle.PropertyResource != null && hashSet.Add((ThreeMfResource)triangle.PropertyResource))
					{
						Resources.Insert(0, (ThreeMfResource)triangle.PropertyResource);
					}
				}
			}
			else if (item2 is ThreeMfTexture2DGroup threeMfTexture2DGroup && hashSet.Add(threeMfTexture2DGroup.Texture))
			{
				Resources.Insert(0, threeMfTexture2DGroup.Texture);
			}
		}
		Dictionary<ThreeMfResource, int> resourceMap = new Dictionary<ThreeMfResource, int>();
		for (int i = 0; i < Resources.Count; i++)
		{
			Resources[i].Id = i + 1;
			resourceMap.Add(Resources[i], Resources[i].Id);
		}
		XElement xElement = new XElement(ModelName);
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		if (Resources.Any((ThreeMfResource r) => r is ThreeMfColorGroup || r is ThreeMfTexture2D || r is ThreeMfTexture2DGroup))
		{
			list.Add(Tuple.Create("http://schemas.microsoft.com/3dmanufacturing/material/2015/02", "m"));
		}
		xElement.Add(new XAttribute("unit", ModelUnits.ToString().ToLowerInvariant()), new XAttribute(XmlLanguageAttributeName, "en-US"), list.Select((Tuple<string, string> rns) => new XAttribute(XNamespace.Xmlns + rns.Item2, rns.Item1)), GetMetadataXElements("Title", Title), GetMetadataXElements("Designer", Designer), GetMetadataXElements("Description", Description), GetMetadataXElements("Copyright", Copyright), GetMetadataXElements("LicenseTerms", LicenseTerms), GetMetadataXElements("Rating", Rating), GetMetadataXElements("CreationDate", CreationDate), GetMetadataXElements("ModificationDate", ModificationDate), new XElement(ResourcesName, Resources.Select((ThreeMfResource r) => r.ToXElement(resourceMap))), new XElement(BuildName, Items.Select((ThreeMfModelItem threeMfModelItem) => threeMfModelItem.ToXElement(resourceMap))));
		return xElement;
	}

	internal void AfterPartAdded(Package package, PackagePart packagePart)
	{
		foreach (ThreeMfResource resource in Resources)
		{
			resource.AfterPartAdded(package, packagePart);
		}
	}

	private IEnumerable<XElement> GetMetadataXElements(string metadataType, string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return from l in value.Split('\n')
				select l.TrimEnd('\r') into l
				select new XElement(MetadataName, new XAttribute("name", metadataType), l);
		}
		return null;
	}

	private Dictionary<int, ThreeMfResource> ParseResources(XElement resources, Package package)
	{
		Dictionary<int, ThreeMfResource> dictionary = new Dictionary<int, ThreeMfResource>();
		if (resources == null)
		{
			return dictionary;
		}
		foreach (XElement item in resources.Elements())
		{
			ThreeMfResource threeMfResource = ThreeMfResource.ParseResource(item, dictionary, package);
			if (threeMfResource != null)
			{
				Resources.Add(threeMfResource);
				dictionary.Add(threeMfResource.Id, threeMfResource);
			}
		}
		return dictionary;
	}

	private void ParseBuild(XElement build, Dictionary<int, ThreeMfResource> resourceMap)
	{
		if (build == null)
		{
			return;
		}
		foreach (XElement item in build.Elements())
		{
			ThreeMfModelItem threeMfModelItem = ThreeMfModelItem.ParseItem(item, resourceMap);
			if (threeMfModelItem != null)
			{
				Items.Add(threeMfModelItem);
			}
		}
	}

	private static string GetMetadataValue(XElement root, string name)
	{
		List<XElement> list = root.Elements(MetadataName)?.Where((XElement e) => e.Attribute("name")?.Value == name).ToList();
		if (list.Count != 0)
		{
			return string.Join("\r\n", list.Select((XElement a) => a.Value));
		}
		return null;
	}
}
