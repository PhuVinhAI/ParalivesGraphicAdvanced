using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGameBar : UIWindow
{
	[Header("Build Mode Buttons")]
	public GameObject SpacingBuildMode;

	public GameObject SpacingBuildModeLeft;

	public GameObject ButtonUndo;

	public GameObject ButtonRedo;

	public GameObject ButtonDefaultCursor;

	public GameObject DefaultCursorIsOn;

	public GameObject ButtonBulldoze;

	public GameObject ButtonBulldozeLot;

	public GameObject BulldozeIsOn;

	public GameObject ButtonPipettte;

	public GameObject PipetteIsOn;

	[Header("Money Buttons")]
	public GameObject ButtonMoney;

	public TextMeshProUGUI LabelMoney;

	public Paralives.UIAnimations.AnimationUnit AnimationMoneyAmountChanged;

	public GameObject SpacingMoney;

	[Header("Camera and View Buttons")]
	public GameObject ButtonChangeFloor;

	public GameObject ButtonWallView;

	public Image ButtonWallViewImage;

	public Sprite SpriteWallViewOutline;

	public Sprite SpriteWallViewCamera;

	public Sprite SpriteWallViewFull;

	[Header("Paramaker Buttons")]
	public GameObject SpacingCharacterCreator;

	public GameObject ButtonSaveCharacterAsPremade;

	public GameObject ButtonRandomizeCharacter;

	public GameObject ButtonSeeHouseholdRelationships;

	public GameObject ButtonCharacterGenetics;

	public GameObject ButtonHouseholdBiography;

	public GameObject ButtonSaveHouseholdAsPremade;

	public GameObject ButtonPremadeHouseholdSelection;

	[Header("Developer Buttons")]
	public GameObject SpacingDeveloper;

	public GameObject ButtonFeedbackReport;

	public GameObject ButtonDiscord;

	public GameObject ButtonHelpMenu;

	public GameObject ButtonLogs;

	[Header("Music Buttons")]
	public GameObject SpacingMusic;

	public GameObject ButtonLikeMusicTrack;

	public GameObject ButtonSkipMusicTrack;

	public TooltipOpenerSimple ButtonLikeMusicTrackTooltip;

	[Header("Photo Buttons")]
	public GameObject SpacingPhoto;

	public GameObject ButtonTimeOfDayLighting;

	public GameObject ButtonPhotoMode;

	[Header("Newspapers and Letter Buttons")]
	public GameObject ButtonNewspapers;

	public GameObject ButtonMailbox;

	public GameObject MailboxNotification;

	public TextMeshProUGUI LabelMailboxNotificationCount;

	[Header("Escape menu")]
	public GameObject ButtonEscapeMenu;

	[Header("Context Adaptation")]
	public HorizontalLayoutGroup HorizontalLayoutGroup;

	public GameObject PanelBackground;

	public int RightPadding;

	public int RightPaddingInParamaker;

	public Color ButtonColor;

	public Color ButtonColorInParamaker;

	public GameObject SocialClusterDebug;

	public ulong LastLanguage;

	public AudioUnit LastCurrentMusicTrackUpdate { get; set; }

	public int LastMoneyBalance { get; set; } = -1;

	public void OnButtonSaveCharacterAsPremade()
	{
		CharacterManager.Instance.SaveCharacterAsPremade(base.PlayerOwner.Player.GetSelectedCharacterGUID(), base.PlayerOwnerIndex);
	}

	public void OnButtonSaveHouseholdAsPremade()
	{
		UI.Get<UIPremadeHouseholdInfo>(base.PlayerOwnerIndex).Init(HouseholdManager.Instance.CurrentHousehold, toSave: true);
	}

	public void OnButtonPremadeHouseholdSelection()
	{
		UI.Get<UIPremadeHouseholdSelection>(base.PlayerOwnerIndex).Init();
	}

	public void OnButtonRandonmizeCharacter()
	{
		CharacterManager.Instance.RandomizeCurrentCharacter(base.PlayerOwner.Player.GetSelectedCharacterGUID());
	}

	public void OnButtonHouseholdBiography()
	{
		UI.Get<UICharacterCreator>(base.PlayerOwnerIndex).ToggleHouseholdBiography();
	}

	public void OnButtonSeeRelationships()
	{
		UIRelationships uIRelationships = UI.Get<UIRelationships>(base.PlayerOwnerIndex);
		uIRelationships.PlayerOwner = base.PlayerOwner;
		uIRelationships.Show();
	}

	public void OnButtonLikeMusicTrack()
	{
	}

	public void OnButtonSkipMusicTrack()
	{
		AudioManager.Instance.SkipToNextMusicTrack();
	}

	public void ChangeVisibilityLayerDown()
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeVisibleLayer
		{
			PlayerIndex = base.PlayerOwnerIndex,
			LayerUp = false
		});
	}

	public void ChangeVisibilityLayerUp()
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeVisibleLayer
		{
			PlayerIndex = base.PlayerOwnerIndex,
			LayerUp = true
		});
	}

	public void OnButtonPhotoMode()
	{
		SystemManager.Instance.RegisterMessage(new MessageSetPlayerPhotoMode
		{
			PlayerIndex = base.PlayerOwnerIndex
		});
	}

	public void OnButtonUndo()
	{
		base.PlayerOwner.Player.HasPressedUndoButton = true;
	}

	public void OnButtonRedo()
	{
		base.PlayerOwner.Player.HasPressedRedoButton = true;
	}

	public void OnButtonDefaultCursor()
	{
		if (!DefaultCursorIsOn.activeInHierarchy)
		{
			base.PlayerOwner.ForceTriggerCancelEscapeBackWithRightClick = true;
		}
	}

	public void OnButtonBulldoze()
	{
		SystemManager.Instance.RegisterMessage(new MessageSetPlayerBulldozerMode
		{
			PlayerIndex = base.PlayerOwnerIndex
		});
	}

	public void OnButtonBulldozeLot()
	{
		List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
		UIPrompt uIPrompt = UI.Get<UIPrompt>();
		if (currentPlayerHouseholdLots.Count > 1)
		{
			uIPrompt.ShowOk("", "UIGameBar_ErrorBulldozeMultipleLot", null, 0uL);
			PlayerManager.Instance.HybridPlayer1.HybridCamera.FreeCamera.TargetDistance = Settings.Get<FreeCamera>().MaxZoomDistance;
		}
		else
		{
			SystemManager.Instance.RegisterMessage(new MessageBulldozeLot
			{
				LotGUID = currentPlayerHouseholdLots[0].GUID,
				PlayerIndex = base.PlayerOwnerIndex
			});
		}
	}

	public void OnButtonPipette()
	{
		SystemManager.Instance.RegisterMessage(new MessageSetPlayerPipetteMode
		{
			PlayerIndex = base.PlayerOwnerIndex
		});
	}

	public void OnOpenFeedbackWebpage()
	{
		Application.OpenURL("https://paralives.com/gamefeedback");
	}

	public void OnOpenDiscord()
	{
		Application.OpenURL("https://discord.com/invite/paralives");
	}
}
