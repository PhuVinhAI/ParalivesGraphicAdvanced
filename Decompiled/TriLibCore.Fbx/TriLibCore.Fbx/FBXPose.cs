using System.Collections.Generic;

namespace TriLibCore.Fbx;

public class FBXPose : FBXObject
{
	public int NbPoseNodes;

	public Dictionary<long, FBXPoseNode> PoseNodes;

	public FBXPose(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.Pose;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.PoseDefinition != null)
		{
			NbPoseNodes = base.Document.PoseDefinition.NbPoseNodes;
		}
	}
}
