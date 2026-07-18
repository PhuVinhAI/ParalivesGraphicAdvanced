using UnityEngine;

namespace Setting;

public class Wall : SettingBase
{
	[Header("Steps")]
	public int DefaultWallHeightSteps;

	public int DefaultHalfWallHeightSteps;

	public int MinHeightSteps;

	public int MaxHeightSteps;

	public float StepHeight;

	public float AboveFloorRatio = 0.75f;

	[Header("Thickness")]
	public int DefaultThickness;

	public int MinThickness;

	public int MaxThickness;

	public float ThicknessUnits;

	[Header("Debug")]
	public bool ShowClusterDebug;

	[Header("Prices")]
	public bool ShowPriceLabel;

	[Header("Particles")]
	public float WallPlacementParticleDistance;

	[Header("Mesh Generation")]
	public float WallMeshMaxJunctionDistance;
}
