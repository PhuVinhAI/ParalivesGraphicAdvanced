using System.Collections.Generic;

namespace TriLibCore.Fbx;

public class FBXAnimationCurveNode : FBXObject
{
	public float DX;

	public float DY;

	public float DZ;

	public float DeformPercent;

	public float Visibility;

	public FBXAnimationCurveModelBinding AnimationCurveModelBinding;

	public FBXAnimationCurveGeometryBinding AnimationCurveGeometryBinding;

	public FBXAnimationCurveBlendShapeBinding AnimationCurveBlendShapeBinding;

	public FBXAnimationLayer AnimationLayer;

	public IList<FBXAnimationCurve> AnimationCurves;

	public int AnimationCurvesCount;

	public FBXAnimationCurveNode(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.AnimationCurveNode;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.AnimationCurveNodeDefinition != null)
		{
			DX = base.Document.AnimationCurveNodeDefinition.DX;
			DY = base.Document.AnimationCurveNodeDefinition.DY;
			DZ = base.Document.AnimationCurveNodeDefinition.DZ;
			DeformPercent = base.Document.AnimationCurveNodeDefinition.DeformPercent;
			Visibility = base.Document.AnimationCurveNodeDefinition.Visibility;
		}
	}
}
