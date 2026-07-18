using TMPro;
using UnityEngine;

public class HybridReferences : MonoBehaviour
{
	[Header("UI")]
	public UIManager UIManagerCommon;

	public TMP_SpriteAsset KeybindingSpriteAtlas;

	[Header("General References")]
	public Mesh QuadMesh;

	[Header("Character")]
	public Material HighlightMaterial;

	[Header("Segment Wall")]
	public Mesh WallSegmentMesh;

	public Mesh WallNodeMesh;

	public Material WallNodeDebugMaterial;

	[Header("Segment Lot Perimeter")]
	public Mesh LotSegmentMesh;

	public Material LotSegmentMaterial;

	public Color LotSegmentColor;

	public Color LotSegmentSelectedColor;

	public Mesh LotNodeMesh;

	public Material LotNodeMaterial;

	[Header("Segment Roads")]
	public Mesh RoadMesh;

	public Material RoadMaterial;

	public Color RoadColor;

	public Color RoadSelectedColor;

	[Header("Segment Preview")]
	public Material SegmentPreviewMaterial;

	[Header("Segment Angle Widget")]
	public Material SegmentAngleWidgetMaterial;

	public Mesh SegmentAngleWidgetMesh;

	[Header("Terrain Cursor")]
	public Material TerrainCursorMaterial;

	[Header("MeasuringLine")]
	public Material MeasuringLineMaterial;

	[Header("StencilBufferHoleMaterial")]
	public Material StencilBufferHoleMaterial;

	[Header("Debug")]
	public DebugPositionWidget DebugPositionWidget;

	[Header("Layers")]
	public int LayerObject;

	public int LayerTerrain;

	public int LayerResizeWidget;

	public int LayerCharacterVisual;

	public static HybridReferences Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}
}
