using System.Collections.Generic;
using TriLibCore.Interfaces;

namespace TriLibCore.Gltf;

public class GltfAnimationCurveBinding : IAnimationCurveBinding
{
	public readonly Dictionary<string, IAnimationCurve> AnimationCurvesDictionary = new Dictionary<string, IAnimationCurve>();

	public IModel Model { get; set; }

	public IList<IAnimationCurve> AnimationCurves
	{
		get
		{
			return new List<IAnimationCurve>(AnimationCurvesDictionary.Values);
		}
		set
		{
		}
	}
}
