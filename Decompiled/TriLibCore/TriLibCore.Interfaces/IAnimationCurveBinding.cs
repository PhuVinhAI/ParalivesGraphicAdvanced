using System.Collections.Generic;

namespace TriLibCore.Interfaces;

public interface IAnimationCurveBinding
{
	IModel Model { get; set; }

	IList<IAnimationCurve> AnimationCurves { get; set; }
}
