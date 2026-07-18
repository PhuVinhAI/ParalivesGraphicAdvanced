using UnityEngine;

namespace Setting;

public class Widgets : SettingBase
{
	public WidgetProfile WidgetMoveUpDown;

	public WidgetProfile WidgetAdd;

	public WidgetProfile WidgetResize;

	public WidgetProfile WidgetResizeWallItem;

	public WidgetProfile WidgetScale;

	public WidgetProfile WidgetScaleWallItem;

	public WidgetProfile WidgetItemLocator;

	public WidgetProfile WidgetMoveWalls;

	public WidgetProfile WidgetRaiseWalls;

	public WidgetProfile WidgetAngleCurve;

	public WidgetProfile WidgetRightAngle;

	public WidgetProfile WidgetCurvedWallControl;

	public WidgetProfile WidgetNodeCircle;

	public WidgetProfile WidgetAlignmentLine;

	public WidgetProfile WidgetItemFootprint;

	public WidgetProfile WidgetRotate;

	public WidgetProfile WidgetItemMove;

	public WidgetProfile WidgetWallItemMove;

	public WidgetProfile WidgetOffsetLineExtension;

	public WidgetProfile WidgetNodeCursorExtensionLine;

	public WidgetProfile WidgetTerrainCursor;

	public WidgetProfile WidgedCurvedWallExtensionLine;

	public WidgetProfile WidgetMovementRotationScale;

	public WidgetProfile WidgetNodeCursor;

	public WidgetProfile WidgetMeasuringLine;

	public WidgetProfile WidgetMeasurineLinePoint;

	public WidgetProfile WidgetSegmentMovePreview;

	public WidgetProfile WidgetSegmentSidePreview;

	public WidgetProfile WidgetSegmentRaisePreview;

	public WidgetProfile WidgetDebugZoneRefresh;

	public WidgetProfile WidgetPlatformPreview;

	public WidgetProfile WidgetPrefabSelected;

	public WidgetProfile WidgetPrefabSelectedRoot;

	public WidgetProfile WidgetCharacterLocator;

	public WidgetProfile WidgetItemSlot;

	public WidgetProfile WidgetNavmeshPreview;

	public WidgetProfile WidgetChangeTerrainChunk;

	public WidgetProfile WidgetSpotLightRadius;

	public WidgetProfile WidgetPointLightRadius;

	public WidgetProfile WidgetLightIcon;

	public WidgetProfile WidgetFrontLotSegment;

	public WidgetProfile WidgetTransparentCube;

	public WidgetProfile WidgetPlacementSlot;

	public WidgetProfile WidgetChairSlot;

	[Header("Widget-Specific Settings")]
	public float MovementRotationScaleAngleSnapping;

	public float MovementRotationScaleSize;

	public float ReferenceDistanceBetweenCameraAndItemForScale;
}
