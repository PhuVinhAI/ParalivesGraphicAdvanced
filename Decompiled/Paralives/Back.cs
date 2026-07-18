using Setting;

public class Back : ParaSystemBase
{
	public override void Update()
	{
		bool flag = HybridReferences.Instance.UIManagerCommon.CurrentWindow == null;
		foreach (Player player in PlayerManager.Instance.Players)
		{
			if (player.HasOverlayOpen)
			{
				player.HasOverlayOpen = false;
				break;
			}
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			if (flag)
			{
				hybridPlayer.UIManager.NavigateMenu(hybridPlayer);
			}
			else
			{
				HybridReferences.Instance.UIManagerCommon.NavigateMenu(PlayerManager.Instance.GetHybridPlayer(0));
			}
			if ((!hybridPlayer.ButtonCancel.Down && !hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick) || player.IsDoingCancelableAction)
			{
				continue;
			}
			if (!StoryboardManager.Instance.StopAllSkippableStoryboards())
			{
				if (flag)
				{
					bool flag2 = false;
					if (hybridPlayer.ButtonCancel.Down || Settings.Get<Accessibility>().RightClickClosesCurrentUIWindow)
					{
						flag2 = hybridPlayer.UIManager.PressBackButton();
					}
					if (!flag2)
					{
						bool flag3 = player.IsInIntro && UI.Get<UITrainSelectStartingHousehold>(player.PlayerIndex).IsVisible && UI.Get<UITrainSelectStartingHousehold>(player.PlayerIndex).IsInfoPanelVisible();
						if (player.State == GameStates.Pipette || player.State == GameStates.Bulldozer)
						{
							player.State = GameStates.BuildMode;
							UI.Get<UITooltipBuildModeCatalogItem>(player.PlayerIndex).Hide();
						}
						else if (SavedGameManager.Instance.HasLoadedSavedGame && !hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick && !flag3)
						{
							UI.Get<UIEscapeMenu>(player.PlayerIndex).Show();
						}
						if (UI.Get<UISelected>(player.PlayerIndex).IsVisible)
						{
							UI.Get<UISelected>(player.PlayerIndex).Back();
						}
						if (flag3)
						{
							UI.Get<UITrainSelectStartingHousehold>(player.PlayerIndex).HideInfoPanel();
						}
					}
				}
				else
				{
					HybridReferences.Instance.UIManagerCommon.PressBackButton();
				}
			}
			hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick = false;
		}
	}
}
