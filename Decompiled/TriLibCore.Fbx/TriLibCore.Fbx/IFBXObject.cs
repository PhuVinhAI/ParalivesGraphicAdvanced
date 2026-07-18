using TriLibCore.Interfaces;

namespace TriLibCore.Fbx;

public interface IFBXObject : IObject
{
	FBXDocument Document { get; set; }

	long Id { get; set; }

	FBXObjectType ObjectType { get; set; }

	string Class { get; set; }

	void LoadDefinition();

	void ReleaseTemporary();
}
