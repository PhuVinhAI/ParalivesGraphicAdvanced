using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class RelationshipLabel
{
	public ulong GUID;

	[TranslatedText("RelationshipLabel_", "")]
	public string DisplayName;

	public int OverrideMaxLevel;

	public bool IsComboLabel;

	[Tooltip("If hidden, this label won't show in the list of labels and will not get shown in outcome results")]
	public bool IsHidden;

	[Tooltip("If checked, this label will only be visible in the label edition panel when in debug mode")]
	public bool HiddenWhenNotInDebugMode;

	public ContextRequirement[] RequirementsToAddInEdition;

	[Tooltip("Labels in this list are considered equivalent to this label. If this is label A and the list contains B, C and D, checking if two characters have Label A together while they have B will return true")]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public UlongAndGuid[] EquivalentLabels;

	[Header("Add extra relationship label")]
	public SymmetricalLabelOutcome[] ExtraLabelsToAdd;

	[Header("Notifications")]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public UlongAndGuid[] NotificationsWhenUnlocked;

	public bool IsEquivalentTo(ulong otherLabelGUID)
	{
		if (EquivalentLabels != null && EquivalentLabels.Length != 0)
		{
			for (int i = 0; i < EquivalentLabels.Length; i++)
			{
				if (EquivalentLabels[i] == otherLabelGUID)
				{
					return true;
				}
			}
		}
		return false;
	}
}
