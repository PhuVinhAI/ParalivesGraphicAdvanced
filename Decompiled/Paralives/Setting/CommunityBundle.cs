using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CommunityBundle
{
	public ulong GUID;

	[TranslatedText("CommunityBundle_", "")]
	public string DisplayName;

	[SettingItemReference(typeof(Collectibles), "CommunityBundleGroups", true)]
	public ulong BundleGroup;

	public CommunityBundleItem[] CommunityBundleItems;

	[Header("Requirement to unlock bundle")]
	public bool HasRequirements;

	[VisibilityBasedOnBoolField("HasRequirements", true)]
	[Tooltip("Leave empty if no conditions")]
	public ContextRequirement[] RequirementsToBeUnlocked;

	[VisibilityBasedOnBoolField("HasRequirements", true)]
	[TranslatedText("BundleUnlockConditions_", "DisplayName")]
	public string DescriptionOfUnlockConditions;

	[Header("Rewards")]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemRewarded;

	public int MoneyAmountRewarded;

	public bool IsUnlocked()
	{
		if (HasRequirements && RequirementsToBeUnlocked != null && RequirementsToBeUnlocked.Length != 0)
		{
			return ContextEvaluationManager.Instance.Evaluate(RequirementsToBeUnlocked, default(ContextData));
		}
		return true;
	}
}
