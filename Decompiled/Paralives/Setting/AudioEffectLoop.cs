namespace Setting;

public class AudioEffectLoop
{
	public AudioLoopType LoopType;

	[VisibilityBasedOnEnumField("LoopType", 1, false, false)]
	public int LoopCount = 1;

	[VisibilityBasedOnEnumField("LoopType", 2, false, false)]
	public int MinLoopCount = 1;

	[VisibilityBasedOnEnumField("LoopType", 2, false, false)]
	public int MaxLoopCount = 2;
}
