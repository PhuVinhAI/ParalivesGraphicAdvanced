using System.Collections.Generic;
using UnityEngine;

public class CharacterThumbnailCreationRequest : RequestBase
{
	public delegate void ThumbnailCreated(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture);

	public CharacterThumbnailCreationPhase CurrentPhase;

	public ulong CharacterAssetGUID;

	public ulong EquipmentGUID;

	public ulong PresetGUID;

	public ulong OutfitGUID;

	public ulong OriginalCharacterAssetGUID;

	public ulong ThumbnailRuleGUID;

	public ulong DecalSectionGUID;

	public Color[] OverrideColors;

	public ulong OverridePatternGUID;

	public ulong OverrideSecondaryLayerGUID;

	public ulong OverrideSecondaryPatternGUID;

	public Color[] OverrideSecondaryColors;

	public ulong GlobalColorTag;

	public Color[] GlobalColors;

	public bool WriteOnDisk;

	public bool Debug;

	public ulong OldOutfit;

	public List<SaveDataCharacterEquipment> OldEquipment;

	public Dictionary<ulong, float> OldSliderValues;

	public List<SaveDataCharacterGlobalColor> OldGlobalColors;

	public Texture2D ThumbnailTexture;

	public float TimeToWait;

	public bool IsCancelled { get; set; }

	public event ThumbnailCreated OnThumbnailCreated;

	public void OnThumbnailCreatedCallback()
	{
		this.OnThumbnailCreated?.Invoke(CharacterAssetGUID, EquipmentGUID, PresetGUID, OverrideColors, ThumbnailTexture);
	}
}
