namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationConstraintBase
{
	public ulong GUID;

	public string DisplayName;

	[Slider(0f, 1f)]
	[Round(2)]
	public float Weight;
}
