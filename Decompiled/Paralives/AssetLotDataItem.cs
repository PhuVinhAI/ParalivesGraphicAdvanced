using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

[Serializable]
public class AssetLotDataItem
{
	public int InstanceID;

	public Vector3 Position;

	public Quaternion Rotation;

	public Vector3 Size;

	public float3 Scale;

	public Vector3 Offset;

	public ulong CatalogueGUID;

	public int Layer;

	public Color[] Colors;

	public ulong[] SurfaceOverrides;

	public bool Flipped;

	public float Timer;

	public ulong SkinGUID;

	public List<AssetLotDataMeshes> ItemMeshes;

	public List<AssetLotDataPictures> ItemPictures;

	public List<AssetLotDataText> ItemTexts;

	public List<AssetLotDataPlacementSlot> ItemPlacementSlots;

	public List<AssetLotDataChairSlot> ItemChairSlots;

	public AssetLotDataItemPlacement PlacedOn;

	public List<AssetLotDataItemSlots> ItemSlotGUIDs;

	public List<AssetLotDataBedSlot> ItemBedSlot;

	public List<AssetLotDataStateValues> ItemStates;

	public List<AssetLotDataStateValues> ItemStatesTargets;

	public ulong CreatorGUID;

	public int SegmentSnappedToID;

	public ulong ItemSpawnerGroupGUID;

	public ulong CommunityBundleGroupGUID;

	public int ItemRopeAInstanceID;

	public int ItemRopeBInstanceID;

	public ulong ItemRopeGUID;

	public ulong PlacementSlotPlacedOnGUID;

	public ulong ChairSlotPlacedOnGUID;

	public ulong StoryboardGUID;

	public ulong OutfitGUID;

	public bool ManuallyResized;

	public bool ShouldBeShownOnImpostor;

	public bool AlwaysShownOnImpostor;

	public ulong LotLayerGUID;

	public Vector3 FastTravelDestination;

	public ulong HighestSkillPortrait;
}
