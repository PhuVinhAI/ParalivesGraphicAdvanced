using TriLibCore.Interfaces;

namespace TriLibCore.Fbx;

public interface IFBXGeometryGroupBase : IFBXObject, IObject
{
	FBXNode Node { get; set; }
}
