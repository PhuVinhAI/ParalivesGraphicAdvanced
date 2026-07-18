using System;
using System.Collections.Generic;
using TriLibCore.Interfaces;

namespace TriLibCore.Fbx;

public class FBXAnimationStack : FBXObject, IAnimation, IObject
{
	public string Description;

	public long LocalStart;

	public long LocalStop;

	public long ReferenceStart;

	public long ReferenceStop;

	public IList<FBXAnimationLayer> Layers;

	public int LayersCount;

	public int AnimationCurveBindingsCount;

	public HashSet<FBXModel> AnimatedModels;

	public IList<IAnimationCurveBinding> AnimationCurveBindings { get; set; }

	public float FrameRate
	{
		get
		{
			switch (base.Document.GlobalSettings.TimeMode)
			{
			case FBXMode.Frames120:
				return 120f;
			case FBXMode.Frames100:
				return 100f;
			case FBXMode.Frames60:
				return 60f;
			case FBXMode.Frames50:
				return 50f;
			case FBXMode.Frames48:
				return 48f;
			case FBXMode.Frames30:
			case FBXMode.Frames30Drop:
				return 30f;
			case FBXMode.eNTSCDropFrame:
				return 29.97f;
			case FBXMode.eNTSCFullFrame:
				return 29.97f;
			case FBXMode.ePAL:
				return 25f;
			case FBXMode.eFrames24:
				return 24f;
			case FBXMode.eFrames1000:
				return 1000f;
			case FBXMode.eFilmFullFrame:
				return 23.976f;
			case FBXMode.eCustom:
				return base.Document.GlobalSettings.CustomFrameRate;
			case FBXMode.eFrames96:
				return 96f;
			case FBXMode.eFrames72:
				return 72f;
			case FBXMode.eFrames59dot94:
				return 59.94f;
			case FBXMode.eFrames119dot88:
				return 119.88f;
			default:
				return 30f;
			}
		}
		set
		{
		}
	}

	public FBXAnimationStack(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.AnimationStack;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.AnimationStackDefinition != null)
		{
			Description = base.Document.AnimationStackDefinition.Description;
			LocalStart = base.Document.AnimationStackDefinition.LocalStart;
			LocalStop = base.Document.AnimationStackDefinition.LocalStop;
			ReferenceStart = base.Document.AnimationStackDefinition.ReferenceStart;
			ReferenceStop = base.Document.AnimationStackDefinition.ReferenceStop;
		}
	}

	public long GetLocalStop()
	{
		if (LocalStop != 0L)
		{
			return LocalStop;
		}
		long num = long.MinValue;
		foreach (FBXModel animatedModel in AnimatedModels)
		{
			if (!animatedModel.Layers.TryGetValue(this, out var value))
			{
				continue;
			}
			foreach (FBXAnimationLayer item in value)
			{
				if (animatedModel.AnimatedTimes == null || !animatedModel.AnimatedTimes.TryGetValue(item, out var value2))
				{
					continue;
				}
				foreach (long item2 in value2)
				{
					num = Math.Max(item2, num);
				}
			}
		}
		return num;
	}
}
