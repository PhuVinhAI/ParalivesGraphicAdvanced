using System;
using TriLibCore.General;
using UnityEngine;

namespace TriLibCore.Interfaces;

public interface IAnimationCurve
{
	string Property { get; set; }

	Type AnimatedType { get; set; }

	AnimationCurve AnimationCurve { get; set; }

	[Obsolete("The TangentMode comes from the Unity Animation Curve now.")]
	TangentMode TangentMode { get; set; }
}
