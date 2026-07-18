using UnityEngine;

namespace TriLibCore.Interfaces;

public interface ILight : IModel, IObject
{
	LightType LightType { get; set; }

	Color Color { get; set; }

	float Intensity { get; set; }

	float Range { get; set; }

	float InnerSpotAngle { get; set; }

	float OuterSpotAngle { get; set; }

	float Width { get; set; }

	float Height { get; set; }
}
