namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationMaskingGroup
{
	public ulong GUID;

	public string DisplayName;

	[Tooltip("Define a priority for each body parts. When combining animations for multitasking, each animation will look at these priorities to see if they have priority over the other animations for specific body parts. This is how the correct animation mask to use will be deduced.")]
	public AnimationMaskSlotPriority[] AnimationMaskSlots;
}
