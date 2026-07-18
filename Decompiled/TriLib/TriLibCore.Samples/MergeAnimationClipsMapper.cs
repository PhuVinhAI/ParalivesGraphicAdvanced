using System;
using System.Collections.Generic;
using TriLibCore.Interfaces;
using TriLibCore.Mappers;
using UnityEngine;

namespace TriLibCore.Samples;

public class MergeAnimationClipsMapper : AnimationClipMapper
{
	public string[] AnimationNamesA;

	public string[] AnimationNamesB;

	public IList<AnimationClipWithCurves> MergedAnimationClips;

	public override AnimationClip[] MapArray(AssetLoaderContext assetLoaderContext, AnimationClip[] sourceAnimationClips)
	{
		if (assetLoaderContext.RootGameObject == null || !assetLoaderContext.RootGameObject.TryGetComponent<Animation>(out var component) || AnimationNamesA == null || AnimationNamesB == null || AnimationNamesA.Length != AnimationNamesB.Length || assetLoaderContext.RootModel?.AllAnimations == null)
		{
			return sourceAnimationClips;
		}
		MergedAnimationClips = new List<AnimationClipWithCurves>();
		for (int i = 0; i < AnimationNamesA.Length; i++)
		{
			string strB = AnimationNamesA[i];
			string strB2 = AnimationNamesB[i];
			IAnimation animation = null;
			IAnimation animation2 = null;
			foreach (IAnimation allAnimation in assetLoaderContext.RootModel.AllAnimations)
			{
				if (animation != null && animation2 != null)
				{
					break;
				}
				if (string.Compare(allAnimation.Name, strB, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					animation = allAnimation;
				}
				else if (string.Compare(allAnimation.Name, strB2, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					animation2 = allAnimation;
				}
			}
			if (animation == null || animation2 == null || animation == animation2)
			{
				continue;
			}
			string text = animation.Name + "|" + animation2.Name + "|merged";
			float frameRate = (animation.FrameRate + animation2.FrameRate) * 0.5f;
			AnimationClipWithCurves animationClipWithCurves = new AnimationClipWithCurves(text, frameRate);
			MergedAnimationClips.Add(animationClipWithCurves);
			float lastProcessedTime = 0f;
			float lastProcessedTime2 = 0f;
			foreach (IAnimationCurveBinding animationCurveBinding in animation.AnimationCurveBindings)
			{
				AddAllCurvesToClip(animationCurveBinding, animationClipWithCurves, lastProcessedTime, ref lastProcessedTime2);
			}
			lastProcessedTime2 += 1f / animationClipWithCurves.FrameRate;
			foreach (IAnimationCurveBinding animationCurveBinding2 in animation2.AnimationCurveBindings)
			{
				AddAllCurvesToClip(animationCurveBinding2, animationClipWithCurves, lastProcessedTime2, ref lastProcessedTime);
			}
		}
		List<AnimationClip> list = new List<AnimationClip>(sourceAnimationClips);
		foreach (AnimationClipWithCurves mergedAnimationClip in MergedAnimationClips)
		{
			AnimationClip animationClip = mergedAnimationClip.BuildAnimationClip();
			if (assetLoaderContext.Options.EnsureQuaternionContinuity)
			{
				animationClip.EnsureQuaternionContinuity();
			}
			list.Add(animationClip);
			component.AddClip(animationClip, animationClip.name);
		}
		return list.ToArray();
		void AddAllCurvesToClip(IAnimationCurveBinding animationCurveBinding, AnimationClipWithCurves animationClipWithCurves2, float lastKeyTime, ref float reference)
		{
			foreach (IAnimationCurve animationCurf in animationCurveBinding.AnimationCurves)
			{
				GameObject key = assetLoaderContext.GameObjects[animationCurveBinding.Model];
				string gameObjectPath = assetLoaderContext.GameObjectPaths[key];
				AnimationCurve curve = animationClipWithCurves2.GetCurve(gameObjectPath, animationCurf.AnimatedType, animationCurf.Property);
				Keyframe[] keys = animationCurf.AnimationCurve.keys;
				for (int j = 0; j < keys.Length; j++)
				{
					Keyframe keyframe = keys[j];
					curve.AddKey(new Keyframe(lastKeyTime + keyframe.time, keyframe.value, keyframe.inTangent, keyframe.outTangent, keyframe.inWeight, keyframe.outWeight));
					reference = Mathf.Max(reference, keyframe.time);
				}
			}
		}
	}
}
