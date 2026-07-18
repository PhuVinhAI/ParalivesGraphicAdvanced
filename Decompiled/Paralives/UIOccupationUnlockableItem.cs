using System;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIOccupationUnlockableItem : UIListItemBase
{
	[Serializable]
	public class UIOccupationUnlockableItemStyle
	{
		public Color BackgroundColor;

		public Color LabelNameColor;

		public Color PanelRankColor;

		public Color LabelRankColor;
	}

	[Header("References")]
	public TranslatedText LabelUnlockableName;

	public TextMeshProUGUI LabelMoneyGain;

	public TranslatedText LabelMoneyGainTranslated;

	public TranslatedText LabelDescription;

	public Image ImageBackground;

	public Image PanelDescriptionBackground;

	public TextMeshProUGUI PanelDescriptionLabel;

	public TooltipOpenerSimple Tooltip;

	public ParaButton ButtonRemove;

	[Header("Style")]
	public UIOccupationUnlockableItemStyle StyleRank;

	public UIOccupationUnlockableItemStyle StyleExpertise;

	public UIOccupationUnlockableItemStyle StyleExtra;

	public UIOccupationUnlockableItemStyle StyleInstantExtra;

	public Color MoneyGainColor;

	public Color ComboBonusColor;

	public UIOccupations UIOccupations { get; private set; }

	public bool InUpgradeSelectionMode { get; private set; }

	public bool InGraduationMode { get; private set; }

	public OccupationUnlockable OccupationUnlockable { get; private set; }

	public bool IsRankUpgrade => OccupationUnlockable == null;

	public AssetCharacter Character { get; private set; }

	public int OccupationIndex { get; private set; }

	public AssetCharacterOccupationData OccupationData { get; private set; }

	public AssetCharacterOccupationUnlockableData UnlockableData { get; private set; }

	public SchoolJobTypes OccupationType { get; private set; }

	public void InitForUIOccupations(UIOccupations uiOccupations, bool inUpgradeSelectionMode, ulong unlockableGUID)
	{
		InGraduationMode = false;
		Occupations occupations = Settings.Get<Occupations>();
		UIOccupations = uiOccupations;
		InUpgradeSelectionMode = inUpgradeSelectionMode;
		OccupationUnlockable = occupations.GetOccupationUnlockableByGUID(unlockableGUID);
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[UIOccupations.PlayerOwnerIndex].GetSelectedCharacterGUID();
		Character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		OccupationIndex = uiOccupations.SelectedOccupationIndex;
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(Character.Data.Occupations[OccupationIndex].Occupation);
		OccupationType = occupationByGUID.Type;
		OccupationData = Character.Data.Occupations[OccupationIndex];
		if (OccupationUnlockable == null)
		{
			UnlockableData = null;
		}
		else
		{
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise in Character.Data.OccupationExpertises)
			{
				if (occupationExpertise.OccupationUnlockable == unlockableGUID)
				{
					UnlockableData = occupationExpertise;
				}
			}
			foreach (AssetCharacterOccupationUnlockableData extra in Character.Data.Occupations[OccupationIndex].Extras)
			{
				if (extra.OccupationUnlockable == unlockableGUID)
				{
					UnlockableData = extra;
				}
			}
		}
		Init();
	}

	public void InitForGraduation(AssetCharacter character, AssetCharacterOccupationUnlockableData unlockableData, SchoolJobTypes occupationType)
	{
		InGraduationMode = true;
		UIOccupations = null;
		OccupationData = null;
		InUpgradeSelectionMode = false;
		UnlockableData = unlockableData;
		OccupationUnlockable = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(UnlockableData.OccupationUnlockable);
		Character = character;
		OccupationIndex = -1;
		OccupationType = occupationType;
		Init();
	}

	private void Init()
	{
		Occupations occupations = Settings.Get<Occupations>();
		if (IsRankUpgrade)
		{
			LabelUnlockableName.Key = "UIOccupations_RankUpgrade";
		}
		else
		{
			LabelUnlockableName.Key = "OccupationUnlockableName_" + OccupationUnlockable.DisplayName;
		}
		int num = 0;
		if (OccupationType == SchoolJobTypes.Job)
		{
			num = (IsRankUpgrade ? (OccupationData.Level + 1) : (InUpgradeSelectionMode ? (OccupationsManager.Instance.GetCurrentRankOfExpertise(Character, OccupationUnlockable.GUID) + 1) : OccupationsManager.Instance.GetCurrentRankOfExpertise(Character, OccupationUnlockable.GUID)));
			LabelDescription.Key = ((InGraduationMode && num < 2) ? "UIOccupations_NewExpertiseGained" : (IsRankUpgrade ? "UIOccupations_UnlockableRank" : "UIOccupations_UnlockableLevel"));
			if (OccupationUnlockable != null)
			{
				LabelDescription.SetBaseParameters(OccupationUnlockable.DescriptionParameters);
			}
			else
			{
				LabelDescription.SetBaseParametersOff();
				LabelDescription.SetParameters(num.ToString());
			}
			Occupation occupationByGUID = occupations.GetOccupationByGUID(OccupationData.Occupation);
			OccupationProgressionLevel occupationProgressionLevelByGUID = Settings.Get<Occupations>().GetOccupationProgressionLevelByGUID(occupationByGUID.ProgressionLevel);
			LabelMoneyGain.text = FormatService.GetMoney(occupationProgressionLevelByGUID.SalaryBonusPerAdditionalRank, includePlusSign: true);
		}
		else if (OccupationType == SchoolJobTypes.School)
		{
			if (OccupationData == null)
			{
				LabelDescription.Key = "UIOccupations_Class";
			}
			else
			{
				PossibleUnlockable[] unlockables = occupations.GetOccupationByGUID(OccupationData.Occupation).Unlockables;
				foreach (PossibleUnlockable possibleUnlockable in unlockables)
				{
					if (possibleUnlockable.Unlockable == OccupationUnlockable.GUID)
					{
						LabelDescription.Key = (possibleUnlockable.IsAutoAddedWhenEnrolled ? "UIOccupations_MandatoryClass" : "UIOccupations_OptionalClass");
						LabelMoneyGainTranslated.Key = "UIOccupations_GradeLevel" + possibleUnlockable.StartingLevel;
					}
				}
			}
			bool flag = true;
			if (UnlockableData != null && UnlockableData.OccupationUnlockable == OccupationUnlockable.GUID)
			{
				flag = false;
				if (InUpgradeSelectionMode)
				{
					string text = TranslationManager.Get("UIOccupations_GradeLevel" + UnlockableData.Level);
					string text2 = TranslationManager.Get("UIOccupations_GradeLevel" + (UnlockableData.Level + 1));
					PossibleUnlockable[] unlockables = occupations.GetOccupationByGUID(OccupationData.Occupation).Unlockables;
					foreach (PossibleUnlockable possibleUnlockable2 in unlockables)
					{
						if (possibleUnlockable2.Unlockable == OccupationUnlockable.GUID)
						{
							_ = possibleUnlockable2.MaxLevel;
						}
					}
					LabelMoneyGainTranslated.Key = "UIOccupations_GradeUpgrade";
					LabelMoneyGainTranslated.SetParameters(text, text2);
				}
				else
				{
					LabelMoneyGainTranslated.Key = "UIOccupations_GradeLevel" + UnlockableData.Level;
				}
			}
			if (flag && InUpgradeSelectionMode)
			{
				LabelMoneyGainTranslated.Key = "UIOccupations_NewClass";
			}
		}
		ButtonRemove.gameObject.SetActive(!InUpgradeSelectionMode && OccupationUnlockable.Type == OccupationUnlockableTypes.Extra && base.IsMouseHovered);
		if (OccupationUnlockable != null && (OccupationUnlockable.Type == OccupationUnlockableTypes.Extra || OccupationUnlockable.Type == OccupationUnlockableTypes.Instant))
		{
			LabelDescription.Key = TranslationManager.GetKeyOfTranslationItemByGUID(OccupationUnlockable.Description);
			LabelDescription.SetBaseParameters(OccupationUnlockable.DescriptionParameters);
			LabelMoneyGain.text = "";
			if (OccupationUnlockable.Type == OccupationUnlockableTypes.Extra)
			{
				if (OccupationUnlockable.TimeDifferenceType != OccupationUnlockableScheduleExtra.None && OccupationUnlockable.TimeDifference != 0f)
				{
					string elapsedTimeFromMinutes = FormatService.GetElapsedTimeFromMinutes(OccupationUnlockable.TimeDifference);
					if (OccupationUnlockable.ImpactsSalary)
					{
						LabelUnlockableName.SetParameters(elapsedTimeFromMinutes);
						int extraSchedulePayForUnlockable = OccupationsManager.Instance.GetExtraSchedulePayForUnlockable(Character, OccupationIndex, OccupationUnlockable);
						LabelMoneyGain.text = FormatService.GetMoney(extraSchedulePayForUnlockable, includePlusSign: true);
					}
					else
					{
						LabelDescription.SetParameters(elapsedTimeFromMinutes);
					}
				}
				if (OccupationUnlockable.MoneyBonus != 0)
				{
					int num2 = 0;
					num2 = ((InUpgradeSelectionMode && OccupationUnlockable.IsMoneyBonusMultipliedByVariable && OccupationUnlockable.StartingValue != 0 && OccupationUnlockable.MoneyBonusVariable.Type == ContextRequirementType.UnlockableVariableScore) ? (OccupationUnlockable.MoneyBonus * (int)OccupationUnlockable.MoneyBonusVariable.Score * OccupationUnlockable.StartingValue) : ((!InUpgradeSelectionMode || !OccupationUnlockable.IsMoneyBonusMultipliedByVariable || OccupationUnlockable.MoneyBonusVariable.Type != ContextRequirementType.NumberOfUnoccupiedOccupationExtraSlots) ? OccupationsManager.Instance.GetTotalMoneyGainForUnlockable(Character, OccupationUnlockable.GUID, OccupationIndex) : Mathf.Max(0, OccupationUnlockable.MoneyBonus * (occupations.GetMaxNumberOfExtraSlots(Character, OccupationIndex) - OccupationData.Extras.Count - 1))));
					LabelMoneyGain.text = FormatService.GetMoney(num2, includePlusSign: true);
				}
			}
		}
		UIOccupationUnlockableItemStyle uIOccupationUnlockableItemStyle = StyleRank;
		if (!IsRankUpgrade)
		{
			uIOccupationUnlockableItemStyle = ((OccupationUnlockable.Type == OccupationUnlockableTypes.Expertise) ? StyleExpertise : ((OccupationUnlockable.Type == OccupationUnlockableTypes.Extra) ? StyleExtra : StyleInstantExtra));
		}
		ImageBackground.color = uIOccupationUnlockableItemStyle.BackgroundColor;
		LabelUnlockableName.Text.color = uIOccupationUnlockableItemStyle.LabelNameColor;
		PanelDescriptionBackground.color = uIOccupationUnlockableItemStyle.PanelRankColor;
		PanelDescriptionLabel.color = uIOccupationUnlockableItemStyle.LabelRankColor;
		bool flag2 = OccupationUnlockable != null && OccupationUnlockable.Type == OccupationUnlockableTypes.Extra && OccupationUnlockable.TimeDifferenceType != OccupationUnlockableScheduleExtra.None && OccupationUnlockable.TimeDifference != 0f && OccupationUnlockable.ImpactsSalary;
		LabelMoneyGain.color = MoneyGainColor;
		bool active = OccupationUnlockable == null || flag2 || OccupationUnlockable.MoneyBonus != 0 || OccupationUnlockable.Type == OccupationUnlockableTypes.Expertise;
		LabelMoneyGain.gameObject.SetActive(active);
	}

	protected override void OnListItemClicked()
	{
		if (!InUpgradeSelectionMode || InGraduationMode)
		{
			return;
		}
		AssetCharacterOccupationData assetCharacterOccupationData = Character.Data.Occupations[OccupationIndex];
		if (assetCharacterOccupationData.PendingUpgradeCount == 0)
		{
			return;
		}
		bool flag = OccupationUnlockable != null && OccupationUnlockable.Type == OccupationUnlockableTypes.Instant;
		int maxNumberOfExtraSlots = Settings.Get<Occupations>().GetMaxNumberOfExtraSlots(Character, OccupationIndex);
		bool flag2 = OccupationUnlockable != null && !flag && OccupationUnlockable.Type == OccupationUnlockableTypes.Extra && assetCharacterOccupationData.Extras.Count >= maxNumberOfExtraSlots;
		if (flag2)
		{
			Settings.Get<Audio>().LiveMode.AudioOccupationUpgradeCantAddNoEmptySlot.Play();
			UI.Get<UIPrompt>(UIOccupations.PlayerOwnerIndex).ShowOk("UIPrompt_ExtraSlotsFull", "UIPrompt_ExtraSlotsFullMessage", null, 0uL);
		}
		else
		{
			OccupationsManager.Instance.CompleteUpgrade(Character, OccupationIndex, OccupationUnlockable);
		}
		if (UIOccupations != null)
		{
			if (!flag)
			{
				UIOccupations.AnimateUnlockableUpgrade(OccupationUnlockable);
			}
			if (!flag2)
			{
				UIOccupations.PanelUpgradeSelection.Hide();
			}
		}
	}

	public void OnClickRemove()
	{
		UI.Get<UIPrompt>(UIOccupations.PlayerOwnerIndex).ShowYesNo("", "UIPrompt_RemoveThisExtra", delegate
		{
			OccupationsManager.Instance.RemoveExtra(Character, OccupationIndex, UnlockableData.OccupationUnlockable);
		}, defaultIsYes: true, null, 0uL, 0uL);
	}

	public override void OnF12SearchReferences()
	{
		if (OccupationUnlockable != null)
		{
			SettingSearchManager.Instance.CreateRequest(OccupationUnlockable.GUID, "Occupation Upgrade");
		}
	}

	protected override void OnRightClick()
	{
		if (Settings.Get<Occupations>().ShowAllAvailableExtras)
		{
			OnDeactivateForPool();
			base.gameObject.SetActive(value: false);
		}
	}
}
