using Setting;
using UnityEngine;

public class UISkills : UIWindow
{
	[Header("References")]
	public UIList UIListKnowledgeSkills;

	public UIList UIListSkills;

	public GameObject ListSkillsContainer;

	private Skills _setting;

	public ulong CurrentlySelectedKnowledgeSkill { get; set; }

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		_setting = Settings.Get<Skills>();
		int num = 0;
		int num2 = 0;
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID());
		Skill[] allSkills = _setting.AllSkills;
		foreach (Skill skill in allSkills)
		{
			if (SkillManager.Instance.IsSkillAppropriateForCharacter(character, skill.GUID))
			{
				if (CurrentlySelectedKnowledgeSkill != 0L && skill.ParentKnowledgeSkill == CurrentlySelectedKnowledgeSkill)
				{
					UIListSkills.GetItemAtIndex<UISkillItem>(num2).Init(this, skill);
					num2++;
				}
				if (skill.ParentKnowledgeSkill == 0L)
				{
					UISkillItem itemAtIndex = UIListKnowledgeSkills.GetItemAtIndex<UISkillItem>(num);
					itemAtIndex.Init(this, skill);
					itemAtIndex.IsOn = skill.GUID == CurrentlySelectedKnowledgeSkill;
					num++;
				}
			}
		}
		ListSkillsContainer.SetActive(CurrentlySelectedKnowledgeSkill != 0L && num2 > 0);
		UIListKnowledgeSkills.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		UIListSkills.DeactivateAndPoolAllItemsAtIndexAndAfter(num2);
	}

	public override void Hide()
	{
		base.Hide();
		CurrentlySelectedKnowledgeSkill = 0uL;
	}

	public override void Back()
	{
		Hide();
	}
}
