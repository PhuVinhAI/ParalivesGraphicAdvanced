using System;
using UnityEngine;

namespace Setting;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class StarColorSetup
{
	public ulong GUID;

	public Color MaterialColor;

	public float EmissionIntensity;

	public Color EmissionColor;

	public Color LightColor;

	public float LightIntensity;
}
