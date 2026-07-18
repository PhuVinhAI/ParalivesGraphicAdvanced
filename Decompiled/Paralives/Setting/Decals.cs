using UnityEngine;

namespace Setting;

public class Decals : SettingBase
{
	public EquipmentDecalSections[] DecalSections;

	[Header("Decal Data")]
	public float DefaultDecalScale = 1f;

	public float DecalScaleMin = 0.25f;

	public float DecalScaleMax = 1.5f;

	public float DecalHandlesDelta = 16f;

	public float DefaultDecalRotation;

	public float MinimumDecalSize = 50f;

	public EquipmentDecalSections GetDecalSectionByGUID(ulong decalSectionGUID)
	{
		EquipmentDecalSections[] decalSections = DecalSections;
		foreach (EquipmentDecalSections equipmentDecalSections in decalSections)
		{
			if (equipmentDecalSections.GUID == decalSectionGUID)
			{
				return equipmentDecalSections;
			}
		}
		return null;
	}
}
