using System;
using System.Collections.Generic;

namespace TriLibCore.Fbx;

public class FBXAnimationLayer : FBXObject, IComparer<FBXAnimationLayer>, IComparable<FBXAnimationLayer>
{
	public FBXAnimationLayerBlendMode BlendMode;

	public FBXRotationAccumulationOrder RotationAccumulationMode;

	public FBXScaleAccumulationMode ScaleAccumulationMode;

	public int LayerId;

	public float Weight;

	public bool Mute;

	public bool Solo;

	public bool Lock;

	public IList<FBXAnimationCurveNode> CurveNodes;

	public int CurveNodesCount;

	public Dictionary<FBXModel, IList<FBXAnimationCurveNode>> CurveNodesDictionary;

	public Dictionary<FBXModel, IList<FBXAnimationCurveNode>> GeometryCurveNodesDictionary;

	public IList<FBXAnimationStack> AnimationStacks = new List<FBXAnimationStack>(1);

	public FBXAnimationLayer(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.AnimationLayer;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.AnimationLayerDefinition != null)
		{
			BlendMode = base.Document.AnimationLayerDefinition.BlendMode;
			RotationAccumulationMode = base.Document.AnimationLayerDefinition.RotationAccumulationMode;
			ScaleAccumulationMode = base.Document.AnimationLayerDefinition.ScaleAccumulationMode;
			Weight = base.Document.AnimationLayerDefinition.Weight;
			Mute = base.Document.AnimationLayerDefinition.Mute;
			Solo = base.Document.AnimationLayerDefinition.Solo;
			Lock = base.Document.AnimationLayerDefinition.Lock;
		}
	}

	public int Compare(FBXAnimationLayer x, FBXAnimationLayer y)
	{
		if (x == y)
		{
			return 0;
		}
		if (y == null)
		{
			return 1;
		}
		return x?.LayerId.CompareTo(y.LayerId) ?? (-1);
	}

	public int CompareTo(FBXAnimationLayer other)
	{
		if (this == other)
		{
			return 0;
		}
		if (other == null)
		{
			return 1;
		}
		return LayerId.CompareTo(other.LayerId);
	}
}
