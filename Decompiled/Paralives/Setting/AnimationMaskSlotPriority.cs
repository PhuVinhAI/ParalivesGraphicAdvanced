namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("AnimationMaskSlot", "")]
public class AnimationMaskSlotPriority
{
	public ulong GUID;

	[SettingItemReference(typeof(Animations), "AnimationMaskSlots", true)]
	public ulong AnimationMaskSlot;

	public MaskSlotPriority MaskSlotPriority = MaskSlotPriority.Low;
}
