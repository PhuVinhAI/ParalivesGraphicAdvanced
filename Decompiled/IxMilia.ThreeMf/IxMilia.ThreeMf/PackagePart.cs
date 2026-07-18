using System;
using System.IO;

namespace IxMilia.ThreeMf;

public class PackagePart
{
	private Package _package;

	public Uri Uri { get; }

	public string ContentType { get; }

	public PackagePart(Uri uri, Package package)
	{
		_package = package;
		Uri = uri;
	}

	public Stream GetStream()
	{
		long fileSize;
		return _package.ReadFile(Uri.OriginalString, out fileSize);
	}

	public void CreateRelationship(Uri uri, TargetMode targetMode, string textureRelationshipType)
	{
		throw new NotImplementedException();
	}
}
