using Unity.Mathematics;
using UnityEngine;

[TranslatedLabel("UIDecal_")]
public class UIDecalPlacementData
{
	[Round(1)]
	public Vector2 Position;

	[Slider(-180f, 180f)]
	[Round(0)]
	public float Rotation;

	public bool2 Flip;

	[Slider(0.25f, 1.5f)]
	[Round(2)]
	public float Scale;

	public override bool Equals(object obj)
	{
		UIDecalPlacementData uIDecalPlacementData = (UIDecalPlacementData)obj;
		if (uIDecalPlacementData.Position == Position && uIDecalPlacementData.Rotation == Rotation && uIDecalPlacementData.Flip.Equals(Flip))
		{
			return uIDecalPlacementData.Scale == Scale;
		}
		return false;
	}
}
