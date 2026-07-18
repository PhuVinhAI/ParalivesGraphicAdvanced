using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;

namespace IxMilia.ThreeMf;

public class Package : IDisposable
{
	private ZipFile _zipFile;

	private XDocument _rels;

	public static Package Open(Stream stream, FileMode fileMode)
	{
		Package package = new Package();
		if (fileMode == FileMode.Open)
		{
			package._zipFile = new ZipFile(stream);
			package.ReadRelationships();
		}
		else
		{
			package = null;
		}
		return package;
	}

	public Stream ReadFile(string path, out long fileSize)
	{
		path = new ZipNameTransform().TransformFile(path);
		ZipEntry entry = _zipFile.GetEntry(path);
		if (entry == null)
		{
			fileSize = 0L;
			return null;
		}
		fileSize = entry.Size;
		return _zipFile.GetInputStream(entry);
	}

	private void ReadRelationships()
	{
		long fileSize;
		using Stream stream = ReadFile("\\_rels\\.rels", out fileSize);
		if (stream != null)
		{
			byte[] array = new byte[fileSize];
			StreamUtils.ReadFully(stream, array);
			string text = Encoding.UTF8.GetString(array);
			_rels = XDocument.Parse(text);
		}
	}

	public static Package Open(Stream stream)
	{
		return Open(stream, FileMode.Open);
	}

	public void Dispose()
	{
	}

	public void CreateRelationship(Uri uri, TargetMode targetMode, string modelRelationshipType)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<PackageRelationship> GetRelationshipsByType(string modelRelationshipType)
	{
		string value = _rels.Root.Attribute(XName.Get("xmlns")).Value;
		return from rel in _rels.Root.Descendants(XName.Get("Relationship", value))
			where rel.Attribute(XName.Get("Type")).Value == modelRelationshipType
			select new PackageRelationship(this, rel.Attribute(XName.Get("Target")).Value, rel.Attribute(XName.Get("Id")).Value, rel.Attribute(XName.Get("Type")).Value);
	}

	public PackagePart GetPart(Uri uri)
	{
		return new PackagePart(uri, this);
	}

	public PackagePart CreatePart(Uri uri, string contentType, CompressionOption compressionOption)
	{
		throw new NotImplementedException();
	}
}
