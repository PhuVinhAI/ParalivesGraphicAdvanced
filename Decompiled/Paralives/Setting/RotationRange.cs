namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class RotationRange
{
	[AlwaysHidden]
	public ulong GUID;

	public string DisplayName;

	[Tooltip("0deg (or 360) for character facing the camera, 180deg for backwards character, 90deg for character looking left, 270deg for character looking right")]
	public float MinAngle;

	[Tooltip("0deg (or 360) for character facing the camera, 180deg for backwards character, 90deg for character looking left, 270deg for character looking right")]
	public float MaxAngle;
}
