using System.Collections.Generic;
using TriLibCore.Interfaces;

namespace TriLibCore.Gltf;

public class GltfAnimation : IAnimation, IObject
{
	public string Name { get; set; }

	public bool Used { get; set; }

	public IList<IAnimationCurveBinding> AnimationCurveBindings { get; set; }

	public float FrameRate { get; set; }
}
