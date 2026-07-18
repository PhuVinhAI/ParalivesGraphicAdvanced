using System.Collections.Generic;
using TriLibCore.Interfaces;

namespace TriLibCore.Fbx;

public class FBXAnimationCurveBinding : FBXObject, IAnimationCurveBinding
{
	public IModel Model { get; set; }

	public IList<IAnimationCurve> AnimationCurves { get; set; }
}
