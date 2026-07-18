using System;
using Setting;

[Serializable]
[ArrayItemNameBasedOnGUIDField("ContextRequirement", "")]
public class ItemContextRequirementStateEffectRule : StateEffectRule
{
	[SettingItemReference(typeof(ItemStateContextRequirementReferences), "RequirementReferences", true)]
	public ulong ContextRequirement;
}
