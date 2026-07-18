using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "BoneName", "")]
public class BoneDeformationSliderItem
{
	public ulong GUID;

	public string BoneName;

	public BoneSliderItemType TransformType;

	public float3 Offset;

	public float DeformationMultiplier = 1f;

	public bool Invert;

	[Slider(0f, 1f)]
	[Round(2)]
	public float StartRatio;

	[Slider(0f, 1f)]
	[Round(2)]
	public float EndRatio = 1f;

	public bool AdditiveToAnimation = true;
}
