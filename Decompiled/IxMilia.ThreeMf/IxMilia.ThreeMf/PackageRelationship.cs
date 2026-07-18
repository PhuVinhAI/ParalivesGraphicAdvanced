using System;

namespace IxMilia.ThreeMf;

public class PackageRelationship
{
	private string _type;

	public string Id { get; }

	public Package Package { get; }

	public Uri SourceUri { get; }

	public TargetMode TargetMode { get; }

	public Uri TargetUri { get; }

	public PackageRelationship(Package package, string target, string id, string type)
	{
		Package = package;
		TargetUri = new Uri(target, UriKind.RelativeOrAbsolute);
		Id = id;
		_type = type;
	}
}
