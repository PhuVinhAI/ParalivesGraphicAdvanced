namespace Setting;

public class AnimationEffectPlaySpeed
{
	public bool RandomizePlaySpeed;

	[VisibilityBasedOnBoolField("RandomizePlaySpeed", false)]
	public float PlaySpeed = 1f;

	[VisibilityBasedOnBoolField("RandomizePlaySpeed", true)]
	public float MinPlaySpeed;

	[VisibilityBasedOnBoolField("RandomizePlaySpeed", true)]
	public float MaxPlaySpeed = 1f;
}
