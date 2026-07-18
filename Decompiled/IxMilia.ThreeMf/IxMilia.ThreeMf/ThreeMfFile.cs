using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using IxMilia.ThreeMf.Collections;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfFile
{
	private const string RelationshipNamespace = "http://schemas.openxmlformats.org/package/2006/relationships";

	private const string ModelRelationshipType = "http://schemas.microsoft.com/3dmanufacturing/2013/01/3dmodel";

	private const string ModelContentType = "application/vnd.ms-package.3dmanufacturing-3dmodel+xml";

	private const string DefaultModelEntryName = "/3D/3dmodel";

	private const string ModelPathExtension = ".model";

	private const string TargetAttributeName = "Target";

	private const string IdAttributeName = "Id";

	private const string TypeAttributeName = "Type";

	internal static XName RelationshipsName = XName.Get("Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");

	private static XName RelationshipName = XName.Get("Relationship", "http://schemas.openxmlformats.org/package/2006/relationships");

	public IList<ThreeMfModel> Models { get; } = new ListNonNull<ThreeMfModel>();

	public void Save(string path)
	{
		using FileStream stream = new FileStream(path, FileMode.Create);
		Save(stream);
	}

	public void Save(Stream stream)
	{
		int currentModelSuffix = 0;
		using (Package package = Package.Open(stream, FileMode.Create))
		{
			List<string> list = (from _ in Enumerable.Range(0, Models.Count)
				select NextModelFileName()).ToList();
			for (int num = 0; num < Models.Count; num++)
			{
				ThreeMfModel threeMfModel = Models[num];
				XElement xml = threeMfModel.ToXElement(package);
				string text = list[num];
				PackagePart packagePart = package.WriteXml(text, "application/vnd.ms-package.3dmanufacturing-3dmodel+xml", xml);
				package.CreateRelationship(new Uri(text, UriKind.RelativeOrAbsolute), TargetMode.Internal, "http://schemas.microsoft.com/3dmanufacturing/2013/01/3dmodel");
				threeMfModel.AfterPartAdded(package, packagePart);
			}
		}
		string NextModelFileName()
		{
			string text2 = ((currentModelSuffix++ == 0) ? string.Empty : $"-{currentModelSuffix}");
			return "/3D/3dmodel" + text2 + ".model";
		}
	}

	internal static XElement GetRelationshipElement(string target, string id, string type)
	{
		return new XElement(RelationshipName, new XAttribute("Target", target), new XAttribute("Id", id), new XAttribute("Type", type));
	}

	public static ThreeMfFile Load(string path)
	{
		using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		return Load(stream);
	}

	public static ThreeMfFile Load(Stream stream)
	{
		using Package package = Package.Open(stream);
		return Load(package);
	}

	public static ThreeMfFile Load(Package package)
	{
		ThreeMfFile threeMfFile = new ThreeMfFile();
		foreach (PackageRelationship item2 in package.GetRelationshipsByType("http://schemas.microsoft.com/3dmanufacturing/2013/01/3dmodel"))
		{
			Uri targetUri = item2.TargetUri;
			using Stream stream = package.GetPart(targetUri).GetStream();
			ThreeMfModel item = ThreeMfModel.LoadXml(XDocument.Load(stream).Root, package);
			threeMfFile.Models.Add(item);
		}
		return threeMfFile;
	}
}
