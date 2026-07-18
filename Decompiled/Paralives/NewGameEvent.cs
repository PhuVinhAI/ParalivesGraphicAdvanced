using System;
using Setting;
using UnityEngine;

public class NewGameEvent : ParaMessageSystem<MessageNewGame>
{
	private void StartNewGame(ulong gameGUID, bool showTutorial, int playerIndex)
	{
		UITransitionFade uiTransitionFade = UI.Get<UITransitionFade>(0);
		Action showStorytellerAction = null;
		if (!showTutorial)
		{
			UIStorytellerSelection uiStoryteller = UI.Get<UIStorytellerSelection>(playerIndex);
			uiStoryteller.RegisterWindowForEscapeButtonEvent = false;
			showStorytellerAction = delegate
			{
				uiStoryteller.Show();
			};
		}
		uiTransitionFade.ActionFadedIn = delegate
		{
			SavedGameManager.Instance.LoadNewGame(gameGUID, createSaveFile: true, showTutorial, showStorytellerAction, delegate
			{
				uiTransitionFade.Hide();
			});
		};
		uiTransitionFade.Show();
	}

	public override void UpdateMessage(MessageNewGame message)
	{
		NewGame setting = Settings.Get<NewGame>();
		UI.Get<UIPrompt>(0).Show("UIPrompt_NewGame", "UIPrompt_StartingMapSelection", new UIPromptData
		{
			ButtonText = "UIPrompt_RealTownNewGame",
			CallbackAction = delegate
			{
				if (setting.EnableTutorial)
				{
					if (PlayerPrefs.HasKey("SeenTrainIntro"))
					{
						UI.Get<UIPrompt>(0).ShowYesNo("UIPrompt_Tutorial", "UIPrompt_SeeTutorialQuestion", delegate
						{
							StartNewGame(setting.DefaultTownGUID, showTutorial: true, message.PlayerIndex);
						}, defaultIsYes: true, delegate
						{
							StartNewGame(setting.DefaultTownGUID, showTutorial: false, message.PlayerIndex);
						}, 0uL, 0uL);
					}
					else
					{
						PlayerPrefs.SetInt("SeenTrainIntro", 1);
						PlayerPrefs.Save();
						StartNewGame(setting.DefaultTownGUID, showTutorial: true, message.PlayerIndex);
					}
				}
				else
				{
					StartNewGame(setting.DefaultTownGUID, showTutorial: false, message.PlayerIndex);
				}
			}
		}, new UIPromptData
		{
			ButtonText = "UIPrompt_SimpleTerrainNewGame",
			CallbackAction = delegate
			{
				StartNewGame(setting.DefaultSimpleGameGUID, showTutorial: false, message.PlayerIndex);
			}
		});
	}
}
