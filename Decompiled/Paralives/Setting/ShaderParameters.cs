using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ShaderParameters
{
	public ulong GUID;

	public Color _Color;

	public Color _OutlineColor;

	public Color _EmissionColor = Color.white;

	[Slider(-10f, 10f)]
	[Round(1)]
	public float EmissionColorIntensity;

	public float _OutlineWidth;

	public bool _UseAlphaClipping;

	public float _Smoothness;

	public float _Metallic;
}
