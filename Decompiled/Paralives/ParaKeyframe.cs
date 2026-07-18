using UnityEngine;

[ClassGUID("GUID", "DisplayName", "")]
public class ParaKeyframe
{
	[AlwaysHidden]
	public ulong GUID;

	public float Time;

	public float Value;

	public float InTangent;

	public float OutTangent;

	public float InWeight;

	public float OutWeight;

	public WeightedMode WeightedMode;
}
