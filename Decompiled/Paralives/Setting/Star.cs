using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "StarType", "")]
public class Star
{
	public ulong GUID;

	[Header("Star parameters")]
	public StarType StarType;

	public float Size;

	public float RevolutionDistance;

	[Tooltip("For moving stars only")]
	public float OrbitRevolutionDuration;

	[Header("Star Mesh")]
	[AssetInspector(AssetType.Mesh)]
	public ulong MeshGUID;

	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public ulong SurfaceGUID;

	[Header("Material and light")]
	public StarColorSetup Set;

	public StarColorSetup Rise;

	public StarColorSetup Up;

	public StarColorSetup Down;

	public float RiseStartAngle;

	public float RiseEndAngle;

	public float SetStartAngle;

	public float SetEndAngle;

	[Header("Directional Light")]
	public float ShadowStrength;

	[Tooltip("The moon, for instance")]
	public bool ProjectLightAtNightOnly;

	public float ShadowFadeAngleUp;

	public float ShadowFadeAngleDown;
}
