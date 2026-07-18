using Setting;
using UnityEngine;

public class UpdateTogetherEnergy : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		Together together = Settings.Get<Together>();
		foreach (SocialGroup socialGroup in SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups)
		{
			if (!socialGroup.CanIncreaseTogetherBar())
			{
				continue;
			}
			if (socialGroup.CharactersInGroup.Count <= 1)
			{
				socialGroup.TogetherEnergy = 0f;
			}
			else if (PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
			{
				if (socialGroup.TogetherCardsUsed == 0)
				{
					UI.Get<UITogetherCardsClickTutorial>(0).Show();
					socialGroup.TogetherEnergy = Mathf.Min(1f, socialGroup.TogetherEnergy + Time.fixedDeltaTime / 5f);
				}
				else
				{
					if (socialGroup.TogetherCardsUsed != 1)
					{
						continue;
					}
					if (NeedsTutorialManager.Instance.TutorialStep == NeedsTutorialStep.Inactive)
					{
						NeedsTutorialManager.Instance.StartTutorial();
					}
					else if (NeedsTutorialManager.Instance.TutorialStep == NeedsTutorialStep.AfterStoryteller)
					{
						if (socialGroup.TogetherEnergy >= 1f)
						{
							UI.Get<UITogetherCardsClickTutorial>(0).Show();
						}
						socialGroup.TogetherEnergy = Mathf.Min(1f, socialGroup.TogetherEnergy + Time.fixedDeltaTime / 5f);
					}
				}
			}
			else if (together.TogetherCardsInstant)
			{
				socialGroup.TogetherEnergy = 1f;
			}
			else if (socialGroup.TogetherEnergy >= 1f)
			{
				socialGroup.TogetherBarSpeed = together.TimeToFillTheTogetherBar;
			}
			else
			{
				float num = ParaTime.DeltaMinute / socialGroup.TogetherBarSpeed;
				float num2 = 0f;
				for (int i = 0; i < socialGroup.CharactersInGroup.Count; i++)
				{
					num2 += StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.TogetherBarFillSpeedBonus, 0uL, AssetManager.Instance.GetCharacter(socialGroup.CharactersInGroup[i])).value;
				}
				num += num * num2;
				socialGroup.TogetherEnergy = Mathf.Min(1f, socialGroup.TogetherEnergy + num);
			}
		}
	}
}
