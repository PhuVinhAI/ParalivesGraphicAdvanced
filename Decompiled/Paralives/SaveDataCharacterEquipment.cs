using System;
using Setting;
using Unity.Mathematics;
using UnityEngine;

[Serializable]
public class SaveDataCharacterEquipment
{
	public ulong EquipmentGUID;

	public BodySides Side;

	public ulong DecalSectionGUID;

	public ulong IsEquippedAsASecondaryLayerOf;

	public float Opacity;

	public Color[] Colors;

	public ulong PatternGUID;

	public float2 Position = Vector2.zero;

	public float Scale = 1f;

	public float Rotation;

	public bool2 Flip = new bool2
	{
		x = false,
		y = false
	};

	public bool UsesAlternateZOrder;

	public float RealScale
	{
		get
		{
			return Scale / CharacterManager.Instance.GetCharacterTextureQuality();
		}
		set
		{
			Scale = value;
		}
	}
}
