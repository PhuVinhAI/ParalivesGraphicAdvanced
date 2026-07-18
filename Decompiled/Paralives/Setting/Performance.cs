using System;
using UnityEngine;

namespace Setting;

public class Performance : SettingBase
{
	public TextureQuality[] TextureQualities;

	public FrameRateCap[] FrameRateCaps;

	public LODQualities LODQualities;

	public Action ActionDirtyUnloadTextures = DoDirtyUnloadTextures;

	[Header("Characters")]
	[Tooltip("A character farther than this distance from the camera's view point will be invisible")]
	public float MaximumDistanceToRenderCharacter = 80f;

	public bool AlwaysKeepNPCVisualsLoaded;

	public bool NeverLoadNPCVisuals;

	[VisibilityBasedOnBoolField("AlwaysKeepNPCVisualsLoaded", false)]
	[Tooltip("A NPC farther than this distance from the camera's look target will unload in certain scenarios")]
	public float MaximumDistanceToUnloadNPC = 30f;

	[VisibilityBasedOnBoolField("AlwaysKeepNPCVisualsLoaded", false)]
	[Tooltip("A NPC needs to be near the camera for this many seconds before being loaded")]
	public float NPCLoadTimer = 1f;

	[Tooltip("A NPC needs to be far from the camera for this many seconds before being unloaded")]
	public float NPCUnloadTimer = 10f;

	[Header("Lot Loading")]
	[Tooltip("In milliseconds")]
	public float LoadingScreenItemBudget = 100f;

	[Tooltip("In milliseconds")]
	public float GameplayItemBudget = 20f;

	[Header("Lot Saving")]
	[Tooltip("In milliseconds")]
	public float SavingFileBudget = 5f;

	[Header("Benchmarks")]
	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	public ulong TownBenchmarkStoryboard;

	public TextureQuality GetTextureQualityByGUID(ulong textureQualityGUID)
	{
		TextureQuality[] textureQualities = TextureQualities;
		foreach (TextureQuality textureQuality in textureQualities)
		{
			if (textureQuality.GUID == textureQualityGUID)
			{
				return textureQuality;
			}
		}
		return TextureQualities[0];
	}

	public FrameRateCap GetFrameRateCapByGUID(ulong frameRateCapGUID)
	{
		FrameRateCap[] frameRateCaps = FrameRateCaps;
		foreach (FrameRateCap frameRateCap in frameRateCaps)
		{
			if (frameRateCap.GUID == frameRateCapGUID)
			{
				return frameRateCap;
			}
		}
		return null;
	}

	private static void DoDirtyUnloadTextures()
	{
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetTexture>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			assetsOfType.Item1[i].IsLoaded = false;
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			character.Visual.Data.IsTextureDirty = true;
		}
		foreach (AssetCharacter fakePhotoCharacter in CharacterManager.Instance.FakePhotoCharacters)
		{
			fakePhotoCharacter.Visual.Data.IsTextureDirty = true;
		}
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in (allZone as ZoneWallObject).Platforms)
			{
				ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(platform);
			}
		}
		foreach (SegmentObject allSegment in SegmentManager.Instance.AllSegments)
		{
			SegmentManager.Instance.DirtyMaterials.AddUnique(allSegment);
		}
		foreach (ItemObjectRoot allItem in ItemManager.Instance.AllItems)
		{
			foreach (ItemMeshReference child in allItem.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
		}
	}
}
