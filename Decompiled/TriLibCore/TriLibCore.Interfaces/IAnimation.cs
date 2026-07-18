using System.Collections.Generic;

namespace TriLibCore.Interfaces;

public interface IAnimation : IObject
{
	IList<IAnimationCurveBinding> AnimationCurveBindings { get; set; }

	float FrameRate { get; set; }
}
