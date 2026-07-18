using UnityEngine;

namespace Setting;

public class BuildModeAudio
{
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioEnterBuildMode;

	[Header("Lot")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioBulldozeLot;

	[Header("Miscellaneous")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioBuildMiscToolPippete;

	[Header("Walls")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWallStretcht;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPlaceLotNode;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioNewLotZone;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSnapSegment;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPaint;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFloorSelect;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWallSelect;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioChangeFloorHeight;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioConfirmReleaseFloorHeight;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPlaceMolding;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPlaceNoneMolding;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioHideSegment;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWidgetRaiseSegment;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioChangeHeightSegment;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSegmentNodeRoom;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioBuildWallPlaceCurve;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioBuildWallDelete;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWallPlaceCancel;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWallPlaceHalf;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWallPlaceSeparator;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWallPlaceLot;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWallThicknessMore;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWallThicknessLess;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSeparatorConvertWall;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWallMove;

	[Header("Structures")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioStructureFenceStretcht;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioBuildFenceConvertWall;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFloorTextureRotate;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFloorDuplicate;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFloorDelete;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioMoldingPlace;

	[Header("Items")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSelectItem;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDeleteItem;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDuplicateItem;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemPlacement;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemAutoPosition;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioResizeItem;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioRescaleItem;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOffsetItem;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemPlaceOnWall;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemAddToInventory;

	[Header("Terrain tools")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioRaiseTerrain;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioRaiseTerrainEnd;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioLowerTerrain;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioLowerTerrainEnd;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSmoothTerrain;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSmoothTerrainEnd;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFlattenTerrain;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFlattenTerrainEnd;
}
