using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateGameUI : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		UIForm orNull = UI.GetOrNull<UIForm>(player.PlayerIndex);
		if (!(orNull != null) || !orNull.IsVisible)
		{
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			if (hybridPlayer.ButtonToggleUI.Down && !player.PlayerActionBlockedByUIWindow && !hybridPlayer.HasInputFieldFocused)
			{
				player.ShowUI = !player.ShowUI;
			}
			bool flag = player.State == GameStates.CharacterCreator;
			bool flag2 = player.State != GameStates.LiveMode && !flag;
			UIEscapeMenu orNull2 = UI.GetOrNull<UIEscapeMenu>(player.PlayerIndex);
			bool flag3 = player.State == GameStates.PrefabEditor;
			bool flag4 = player.State == GameStates.Photo;
			bool flag5 = hybridPlayer.IsInTownMap();
			bool flag6 = player.TownMapForFastTravelMethod != 0;
			bool flag7 = !HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold || HouseholdManager.Instance.CurrentHousehold.JustCameOutOfTheIntro;
			bool flag8 = (player.ItemSelected != null && player.ItemSelected.IsLotMovementItem) || (player.ItemInPlacement != null && player.ItemInPlacement.Item.IsLotMovementItem);
			bool flag9 = StoryboardManager.Instance.IsCurrentyPlayingStoryboardHidingUI();
			bool num = player.IsGameOver();
			bool flag10 = SavedGameManager.Instance.HasLoadedSavedGame && player.ShowUI && !hybridPlayer.UIManager.HasWindowHidingOtherUIs() && (orNull2 == null || !orNull2.IsVisible) && !flag3 && !flag8 && !flag9 && !flag6;
			UIKeyBindingTips orNull3 = UI.GetOrNull<UIKeyBindingTips>(player.PlayerIndex);
			UIBuildModeCancelMoveItem orNull4 = UI.GetOrNull<UIBuildModeCancelMoveItem>(player.PlayerIndex);
			UIBuildModeModes orNull5 = UI.GetOrNull<UIBuildModeModes>(player.PlayerIndex);
			bool num2 = orNull3 != null && orNull3.IsVisible;
			bool flag11 = orNull4 != null && orNull4.IsVisible;
			bool flag12 = player.ItemInPlacement != null && player.ItemInPlacement.IsInOffset;
			bool flag13 = player.ItemInRotation != null;
			bool flag14 = num2 || flag11 || (orNull5 != null && orNull5.IsVisible) || flag12 || flag13;
			UpdateUITownMap(player, flag5 && player.ShowUI && !flag8 && !flag9 && !player.IsInIntro);
			UI.Get<UIThoughtBubbles>(player.PlayerIndex).IsVisible = flag10 && !flag5 && !flag && !flag2 && !flag7;
			UI.Get<UINewHousehold>(player.PlayerIndex).IsVisible = flag10 && !flag && flag7 && !player.IsInIntro;
			UpdateGameBar(player, flag10 && !flag4);
			UpdateCharacterSubMenuBar(player, flag10 && !flag4 && !flag7 && (!player.IsInIntro || player.IsInTutorialThatShowsSubMenuBar()));
			UpdateTimeUI(player, flag10 && !flag && !flag4 && !flag7 && !flag14 && (!flag2 || !Settings.Get<Gameplay>().PauseTheGameInBuildMode) && !player.IsInIntro);
			UpdateUIBuildMode(player, flag10 && !flag && !flag4 && !flag7 && !flag5);
			UpdateUITrainMode(player, flag10 && player.IsInSelectHouseholdTutorial && player.State == GameStates.LiveMode);
			UpdateUICharacters(player, flag10 && !flag4 && (!flag7 || player.State == GameStates.CharacterCreator) && !flag14);
			UpdateUIInteractionQueue(player, flag10 && !flag4 && !flag7);
			UpdatePhotoMode(player, flag10 && flag4 && !flag7 && !flag5);
			UpdateStoryboard(player, (flag10 || flag9) && !flag4);
			List<Type> typesToIgnore = new List<Type>
			{
				typeof(UINewspaper),
				typeof(UIOfferedRequests)
			};
			bool isVisible = SavedGameManager.Instance.HasLoadedSavedGame && player.ShowUI && !hybridPlayer.UIManager.HasWindowHidingOtherUIs(typesToIgnore) && (orNull2 == null || !orNull2.IsVisible) && !flag3 && !flag8 && !flag9;
			UI.Get<UINotifications>(player.PlayerIndex).IsVisible = isVisible;
			if (num)
			{
				UI.Get<UIGameOver>(player.PlayerIndex).IsVisible = true;
			}
			UI.Get<UISkillsInProgressAndUpcomingEvents>(player.PlayerIndex).IsVisible = flag10 && !flag && !flag4 && !flag7 && !flag14 && (!flag2 || !Settings.Get<Gameplay>().PauseTheGameInBuildMode) && !player.IsInIntro;
			if (player.State == GameStates.Bulldozer)
			{
				CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().BulldozerCursor;
			}
			else if (player.State == GameStates.Painting)
			{
				CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().PaintCursor;
			}
			else if (player.State == GameStates.Molding)
			{
				CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().MoldingCursor;
			}
			else if (player.State == GameStates.ReplaceWallWithFence)
			{
				CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().FenceCursor;
			}
		}
	}

	private void UpdateUITownMap(Player player, bool showUI)
	{
		UITownMap uITownMap = UI.Get<UITownMap>(player.PlayerIndex);
		uITownMap.IsVisible = showUI;
		uITownMap.UpdateLotsIcons();
		foreach (UITownMapLotIcon townMapIcon in uITownMap.TownMapIcons)
		{
			townMapIcon.IsVisible = showUI;
		}
		foreach (KeyValuePair<ulong, UITownMapCharacterIcon> characterIcon in uITownMap.CharacterIcons)
		{
			characterIcon.Value.IsVisible = showUI;
		}
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			uITownMap.Clear();
		}
		if (player.LastTownMapState != showUI)
		{
			SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex));
			player.LastTownMapState = showUI;
		}
	}

	private void UpdateUITrainMode(Player player, bool showUI)
	{
		UI.Get<UITrainSelectStartingHousehold>(player.PlayerIndex).IsVisible = showUI;
	}

	private void UpdateGameBar(Player player, bool showUI)
	{
		bool flag = !SavedGameManager.Instance.HasLoadedSavedGame;
		bool flag2 = !flag && HouseholdManager.Instance.HasCurrentHousehold;
		bool flag3 = flag2 && (HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count > 0 || SavedGameManager.Instance.VisitedLots.Count > 0);
		bool flag4 = showUI || flag;
		UIGameBar orNull = UI.GetOrNull<UIGameBar>(player.PlayerIndex, flag4);
		bool isInIntro = player.IsInIntro;
		bool flag5 = false;
		flag5 = true;
		if (orNull == null)
		{
			return;
		}
		orNull.IsVisible = flag4;
		if (!flag4)
		{
			return;
		}
		orNull.ButtonEscapeMenu.SetActive(!flag);
		orNull.ButtonLikeMusicTrack.SetActive(value: false);
		orNull.ButtonSkipMusicTrack.SetActive(value: false);
		orNull.SpacingMusic.SetActive(value: false);
		AudioUnit currentlyPlayingMusicAudioUnit = AudioManager.Instance.GetCurrentlyPlayingMusicAudioUnit();
		if (orNull.LastCurrentMusicTrackUpdate != currentlyPlayingMusicAudioUnit)
		{
			orNull.LastCurrentMusicTrackUpdate = currentlyPlayingMusicAudioUnit;
			if (currentlyPlayingMusicAudioUnit != null)
			{
				orNull.ButtonLikeMusicTrackTooltip.SetTranslationParameters(currentlyPlayingMusicAudioUnit.DisplayName);
			}
		}
		bool active = player.State != GameStates.CharacterCreator && player.State != GameStates.LiveMode && !flag && flag2 && !isInIntro;
		orNull.SpacingBuildMode.SetActive(active);
		orNull.SpacingBuildModeLeft.SetActive(active);
		orNull.ButtonUndo.SetActive(!flag && flag2 && player.State != GameStates.LiveMode);
		orNull.ButtonRedo.SetActive(!flag && flag2 && player.State != GameStates.LiveMode);
		orNull.ButtonDefaultCursor.SetActive(active);
		orNull.ButtonBulldoze.SetActive(active);
		orNull.ButtonPipettte.SetActive(active);
		orNull.ButtonBulldozeLot.SetActive(active);
		orNull.BulldozeIsOn.SetActive(player.State == GameStates.Bulldozer);
		orNull.PipetteIsOn.SetActive(player.State == GameStates.Pipette);
		bool active2 = player.State == GameStates.BuildMode && player.ItemSelected == null && player.PlatformSelected == null && player.SegmentSelected == null && player.ItemInPlacement == null;
		orNull.DefaultCursorIsOn.SetActive(active2);
		bool flag6 = player.State != GameStates.CharacterCreator && !flag && flag2 && flag3 && !isInIntro;
		orNull.ButtonChangeFloor.SetActive(flag6);
		orNull.ButtonWallView.SetActive(flag6);
		if (flag6)
		{
			switch (PlayerManager.WallVisibility)
			{
			case WallVisibilityState.Camera:
				orNull.ButtonWallViewImage.sprite = orNull.SpriteWallViewCamera;
				break;
			case WallVisibilityState.Outline:
				orNull.ButtonWallViewImage.sprite = orNull.SpriteWallViewOutline;
				break;
			case WallVisibilityState.Full:
				orNull.ButtonWallViewImage.sprite = orNull.SpriteWallViewFull;
				break;
			}
		}
		bool flag7 = player.State == GameStates.CharacterCreator;
		bool flag8 = player.LimitedCharacterCreatorAccess != 0;
		orNull.SpacingCharacterCreator.SetActive(flag7 && !flag8);
		orNull.ButtonSaveCharacterAsPremade.SetActive(flag7 && !flag8 && !flag5 && !isInIntro);
		orNull.ButtonSaveHouseholdAsPremade.SetActive(flag7 && !flag8);
		orNull.ButtonPremadeHouseholdSelection.SetActive(flag7 && !flag8);
		orNull.ButtonRandomizeCharacter.SetActive(flag7 && !flag8);
		orNull.ButtonSeeHouseholdRelationships.SetActive(flag7 && !flag8);
		orNull.ButtonHouseholdBiography.SetActive(flag7 && !flag8);
		orNull.SocialClusterDebug.SetActive(Settings.Get<SocialClusters>().EnableSocialClusterDebug);
		orNull.SpacingDeveloper.SetActive(value: true);
		orNull.ButtonFeedbackReport.SetActive(value: true);
		orNull.ButtonDiscord.SetActive(flag);
		orNull.ButtonLogs.SetActive(value: false);
		bool flag9 = player.State != GameStates.CharacterCreator && flag2 && !isInIntro;
		orNull.SpacingMoney.SetActive(flag9);
		orNull.ButtonMoney.SetActive(flag9);
		if (flag9)
		{
			int money = MoneyManager.Instance.Money;
			ulong language = Settings.Get<GeneralOptions>().Language;
			if (money != orNull.LastMoneyBalance || language != orNull.LastLanguage)
			{
				orNull.LabelMoney.text = FormatService.GetMoney(money);
				orNull.AnimationMoneyAmountChanged.Play();
				orNull.LastMoneyBalance = money;
				orNull.LastLanguage = language;
			}
		}
		bool flag10 = player.State != GameStates.Photo && player.State != GameStates.CharacterCreator && flag2 && !HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold && !isInIntro;
		orNull.SpacingPhoto.SetActive(flag10);
		orNull.ButtonPhotoMode.SetActive(flag10);
		orNull.ButtonTimeOfDayLighting.SetActive(flag10 && player.State != GameStates.LiveMode);
		orNull.ButtonNewspapers.SetActive(Settings.Get<Newspapers>().EnableNewspapers && flag2 && flag3 && !isInIntro && player.State != GameStates.BuildMode && player.State != GameStates.CharacterCreator);
		Mailbox mailbox = Settings.Get<Mailbox>();
		int num = ((mailbox.EnableMailbox && flag2) ? MailboxManager.Instance.GetNumberOfUnreadLetters() : 0);
		orNull.ButtonMailbox.SetActive(mailbox.EnableMailbox && flag2 && flag3 && !isInIntro && player.State != GameStates.BuildMode && player.State != GameStates.CharacterCreator);
		orNull.MailboxNotification.SetActive(num > 0);
		orNull.LabelMailboxNotificationCount.text = num.ToString();
		orNull.PanelBackground.SetActive(!flag7 && !flag);
		RectOffset padding = orNull.HorizontalLayoutGroup.padding;
		padding.right = (flag7 ? orNull.RightPaddingInParamaker : orNull.RightPadding);
		orNull.HorizontalLayoutGroup.padding = padding;
	}

	private void UpdateCharacterSubMenuBar(Player player, bool showUI)
	{
		bool flag = showUI && player.State == GameStates.LiveMode && player.SelectedCharactersGUID.Count > 0;
		if (flag)
		{
			UICharacters uICharacters = UI.Get<UICharacters>(player.PlayerIndex);
			if (uICharacters.IsTogetherCardsMode || uICharacters.IsShowingOutcomes)
			{
				flag = false;
			}
		}
		UICharacterSubMenuBar orNull = UI.GetOrNull<UICharacterSubMenuBar>(player.PlayerIndex, flag);
		if (orNull != null)
		{
			orNull.IsVisible = flag;
		}
	}

	private void UpdateTimeUI(Player player, bool showUI)
	{
		bool flag = showUI;
		UITime orNull = UI.GetOrNull<UITime>(player.PlayerIndex, flag);
		if (!(orNull == null))
		{
			orNull.IsVisible = flag;
		}
	}

	private void UpdateUIBuildMode(Player player, bool showUI)
	{
		UIBuildModeModes uIBuildModeModes = UI.Get<UIBuildModeModes>(player.PlayerIndex);
		UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(player.PlayerIndex);
		bool flag = player.State == GameStates.CharacterCreator || player.State == GameStates.LiveMode;
		bool flag2 = player.State == GameStates.Pipette || player.State == GameStates.Bulldozer;
		bool flag3 = player.SegmentInPlacement != null;
		bool isVisible = showUI && !flag && !flag2 && !flag3;
		if (showUI && player.IsInModeAllowingUIBuildModeModes())
		{
			uIBuildModeModes.Show();
		}
		else
		{
			uIBuildModeModes.Hide();
		}
		if (player.ItemInPlacement != null && !uIBuildModeCatalog.IsCurrentItemInPlacementFromUIOrDuplicate)
		{
			uIBuildModeCatalog.IsVisible = false;
		}
		else
		{
			uIBuildModeCatalog.IsVisible = isVisible;
		}
	}

	private void UpdateUICharacters(Player player, bool showUI)
	{
		bool flag = showUI && HouseholdManager.Instance.HasCurrentHousehold;
		UICharacters orNull = UI.GetOrNull<UICharacters>(player.PlayerIndex, flag);
		if (orNull != null)
		{
			orNull.IsVisible = flag || orNull.IsInTargetCharacterSelectionMode;
		}
	}

	private void UpdateUIInteractionQueue(Player player, bool showUI)
	{
		bool flag = showUI && player.State == GameStates.LiveMode;
		if (flag)
		{
			UICharacters uICharacters = UI.Get<UICharacters>(player.PlayerIndex);
			if (uICharacters.IsTogetherCardsMode || uICharacters.IsShowingOutcomes)
			{
				flag = false;
			}
		}
		UIInteractionQueue orNull = UI.GetOrNull<UIInteractionQueue>(player.PlayerIndex, flag);
		if (orNull != null)
		{
			orNull.IsVisible = flag;
		}
	}

	private void UpdatePhotoMode(Player player, bool showUI)
	{
		UIPhotoMode orNull = UI.GetOrNull<UIPhotoMode>(player.PlayerIndex, showUI);
		if (orNull != null)
		{
			if (!orNull.IsVisible && showUI)
			{
				orNull.Init();
			}
			orNull.IsVisible = showUI;
		}
	}

	private void UpdateStoryboard(Player player, bool showUI)
	{
		showUI = StoryboardManager.Instance.IsCurrentlyEditingAStoryboard && (!StoryboardManager.Instance.IsCurrentlyPlayingTheStoryboardBeingEdited || !StoryboardManager.Instance.IsHideUIOnPlayActive);
		UIStoryboards orNull = UI.GetOrNull<UIStoryboards>(player.PlayerIndex, showUI);
		if (orNull != null)
		{
			orNull.IsVisible = showUI;
		}
	}
}
