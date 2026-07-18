using UnityEngine.Rendering.Universal;

namespace Setting;

public class ParaFilmGrain
{
	public FilmGrainLookup Type;

	[Slider(0f, 1f)]
	[Round(3)]
	public float Intensity;

	[Slider(0f, 1f)]
	[Round(3)]
	public float Response = 0.8f;
}
