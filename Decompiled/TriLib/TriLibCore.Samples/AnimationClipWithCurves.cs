using System;
using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Samples;

public class AnimationClipWithCurves
{
	private readonly AnimationClip _animationClip;

	private readonly IList<AnimationCurve> _animationCurves = new List<AnimationCurve>();

	private readonly IList<string> _gameObjectPaths = new List<string>();

	private readonly IList<Type> _types = new List<Type>();

	private readonly IList<string> _properties = new List<string>();

	public string Name => _animationClip?.name;

	public float FrameRate
	{
		get
		{
			if (!(_animationClip == null))
			{
				return _animationClip.frameRate;
			}
			return 0f;
		}
	}

	public AnimationClipWithCurves(string name, float frameRate)
	{
		_animationClip = new AnimationClip();
		_animationClip.name = name;
		_animationClip.legacy = true;
		_animationClip.frameRate = frameRate;
	}

	public AnimationCurve GetCurve(string gameObjectPath, Type type, string property)
	{
		for (int i = 0; i < _animationCurves.Count; i++)
		{
			AnimationCurve result = _animationCurves[i];
			string text = _gameObjectPaths[i];
			Type type2 = _types[i];
			string text2 = _properties[i];
			if (text == gameObjectPath && type2 == type && text2 == property)
			{
				return result;
			}
		}
		AnimationCurve animationCurve = new AnimationCurve();
		_animationCurves.Add(animationCurve);
		_gameObjectPaths.Add(gameObjectPath);
		_types.Add(type);
		_properties.Add(property);
		return animationCurve;
	}

	public AnimationClip BuildAnimationClip()
	{
		for (int i = 0; i < _animationCurves.Count; i++)
		{
			AnimationCurve curve = _animationCurves[i];
			string relativePath = _gameObjectPaths[i];
			Type type = _types[i];
			string propertyName = _properties[i];
			_animationClip.SetCurve(relativePath, type, propertyName, curve);
		}
		return _animationClip;
	}
}
