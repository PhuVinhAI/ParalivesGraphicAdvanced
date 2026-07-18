using Setting;
using TMPro;
using UnityEngine;

public class UISkillItem : UIListItemBase
{
	[Header("References")]
	public TranslatedText LabelSkillName;

	public TextMeshProUGUI LabelSkillLevel;

	public TooltipOpenerNumericBreakdown Tooltip;

	public TooltipOpenerSimple SimpleTooltip;

	public UISkillItemProgressBar ProgressBar;

	private SkillBurstCharacterData _burstData;

	private UISkills _uiSkills;

	private int _lastLevel = -1;

	public Skill Skill { get; set; }

	public bool IsKnowledgeSkill => Skill.ParentKnowledgeSkill == 0;

	public void Init(UISkills uiSkills, Skill skill)
	{
		_uiSkills = uiSkills;
		Skill = skill;
		Refresh();
	}

	private AssetCharacter GetSelectedCharacter()
	{
		return AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[_uiSkills.PlayerOwnerIndex].GetSelectedCharacterGUID());
	}

	private void Refresh()
	{
		AssetCharacter selectedCharacter = GetSelectedCharacter();
		int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(selectedCharacter, Skill.GUID);
		if (characterSkillLevel != _lastLevel)
		{
			_lastLevel = characterSkillLevel;
			LabelSkillLevel.text = characterSkillLevel.ToString();
		}
		if (LabelSkillName.Key != "SkillName_" + Skill.DisplayName)
		{
			LabelSkillName.Key = "SkillName_" + Skill.DisplayName;
		}
		float characterExperienceInCurrentLevel = SkillManager.Instance.GetCharacterExperienceInCurrentLevel(selectedCharacter, Skill.GUID);
		float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel);
		var (flag, num, _) = SkillManager.Instance.GetCharacterIsLevelingSkillAndSpeed(selectedCharacter, Skill.GUID);
		var (flag2, experienceToGain, currentExperience, currentLevel) = SkillManager.Instance.GetCharacterIsBurstingSkill(selectedCharacter, Skill.GUID);
		ProgressBar.UpdateBar(characterExperienceInCurrentLevel / experienceNeededToLevelUp, flag, num, 0uL, showThumbnail: false);
		if (flag2)
		{
			if (_burstData == null)
			{
				_burstData = new SkillBurstCharacterData
				{
					Character = selectedCharacter,
					SkillGUID = Skill.GUID,
					CurrentExperience = currentExperience,
					CurrentLevel = currentLevel,
					ExperienceToGain = experienceToGain
				};
			}
			UpdateBurst();
		}
		Tooltip.enabled = flag;
		SimpleTooltip.enabled = !flag;
		(string, string, (int, string, UITooltipNumericBreakdownColorThemeType)[]) breakdownTooltipData = SkillManager.Instance.GetBreakdownTooltipData(Skill, selectedCharacter);
		Tooltip.TextToShow = breakdownTooltipData.Item1;
		if (!flag)
		{
			SimpleTooltip.TextToShow = breakdownTooltipData.Item1;
			SimpleTooltip.RefreshTooltip();
		}
		else if (Tooltip.IsTooltipVisible)
		{
			UITooltipNumericBreakdown uITooltipNumericBreakdown = Tooltip.UITooltipNumericBreakdown;
			uITooltipNumericBreakdown.RefreshHeader($"{num}", (num > 0f) ? UITooltipNumericBreakdownColorThemeType.Blue : UITooltipNumericBreakdownColorThemeType.Red);
			uITooltipNumericBreakdown.TranslatedTextTitle.Key = breakdownTooltipData.Item2;
			int index = 0;
			(int, string, UITooltipNumericBreakdownColorThemeType)[] item = breakdownTooltipData.Item3;
			for (int i = 0; i < item.Length; i++)
			{
				(int, string, UITooltipNumericBreakdownColorThemeType) tuple3 = item[i];
				uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index++).Init(uITooltipNumericBreakdown, tuple3.Item1, tuple3.Item2, tuple3.Item3);
			}
			uITooltipNumericBreakdown.UIListBreakdownItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
			uITooltipNumericBreakdown.TooltipPlacement.Place(Tooltip.RectTransform);
		}
	}

	private void UpdateBurst()
	{
		if (_burstData != null)
		{
			float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(_burstData.CurrentLevel);
			_burstData.ExperienceToGain -= 0.1f;
			_burstData.CurrentExperience += 0.1f;
			if (_burstData.CurrentExperience >= SkillManager.Instance.GetExperienceNeededToLevelUp(_burstData.CurrentLevel))
			{
				_burstData.CurrentExperience = 0f;
				_burstData.CurrentLevel++;
				ProgressBar.UpdateBar(0f, isLeveling: false, 0f, 0uL, showThumbnail: false);
			}
			ProgressBar.UpdateBurst(_burstData.CurrentExperience / experienceNeededToLevelUp);
			if (_burstData.ExperienceToGain <= 0f)
			{
				_burstData = null;
			}
		}
	}

	protected override void OnListItemClicked()
	{
		if (IsKnowledgeSkill && _uiSkills != null)
		{
			_uiSkills.CurrentlySelectedKnowledgeSkill = Skill.GUID;
		}
		if (IsKnowledgeSkill)
		{
			ClickedAudio.PlayAudioContainer();
		}
	}
}
