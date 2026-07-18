using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIStorytellerSelection : UIWindow
{
	[Header("References")]
	public UIList UIListStorytellerItems;

	public Image BackgroundImage;

	public GameObject ButtonBack;

	public GameObject ButtonClose;

	[Header("Panel specific storyteller")]
	public GameObject PanelSpecificStoryteller;

	public TranslatedText TranslatedTextStorytellerName;

	public TranslatedText TranslatedTextStorytellerDescription;

	public UIStorytellerPortrait UIStorytellerPortrait;

	public Paralives.UIAnimations.AnimationUnit AnimationStorytellerChanged;

	public RectTransform RectTransformPanelSpecificStoryteller;

	public RectTransform PanelSpecificStorytellerPositionWhenInTrainIntro;

	public RectTransform PanelSpecificStorytellerPositionWhenNotInTrainIntro;

	[Header("Panel custom storyteller")]
	public GameObject PanelCustomStoryteller;

	public UIInspector CustomStorytellerInspector;

	public UIStorytellerPortrait CustomPortrait;

	public GameObject ButtonBackFromCustomStorytellerInTrainIntro;

	private ulong _currentStoryteller;

	public Storyteller CurrentStoryteller
	{
		get
		{
			if (!IsCustomStoryteller)
			{
				return StorytellerManager.Instance.GetStorytellerByGUID(_currentStoryteller);
			}
			return SavedGameManager.Instance.CurrentSavedGame.Data.CustomStoryteller;
		}
	}

	public Storyteller CustomStoryteller
	{
		get
		{
			return SavedGameManager.Instance.CurrentSavedGame.Data.CustomStoryteller;
		}
		set
		{
			SavedGameManager.Instance.CurrentSavedGame.Data.CustomStoryteller = value;
		}
	}

	public bool IsCustomStoryteller => _currentStoryteller == 0;

	public override void Show()
	{
		base.Show();
		_currentStoryteller = (StorytellerManager.Instance.IsUsingCustomStoryteller ? 0 : StorytellerManager.Instance.CurrentStoryteller.GUID);
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			RectTransform rectTransform = (base.PlayerOwner.Player.IsInIntro ? PanelSpecificStorytellerPositionWhenInTrainIntro : PanelSpecificStorytellerPositionWhenNotInTrainIntro);
			RectTransformPanelSpecificStoryteller.sizeDelta = rectTransform.sizeDelta;
			RectTransformPanelSpecificStoryteller.position = rectTransform.position;
			RectTransformPanelSpecificStoryteller.anchoredPosition = rectTransform.anchoredPosition;
			RectTransformPanelSpecificStoryteller.anchorMin = rectTransform.anchorMin;
			RectTransformPanelSpecificStoryteller.anchorMax = rectTransform.anchorMax;
			Storytellers storytellers = Settings.Get<Storytellers>();
			UIListStorytellerItems.gameObject.SetActive(!base.PlayerOwner.Player.IsInIntro);
			ButtonBack.SetActive(base.PlayerOwner.Player.IsInIntro);
			ButtonClose.SetActive(base.PlayerOwner.Player.IsInIntro);
			BackgroundImage.enabled = !base.PlayerOwner.Player.IsInIntro;
			int index = 0;
			Storyteller[] allStorytellers = storytellers.AllStorytellers;
			foreach (Storyteller storyteller in allStorytellers)
			{
				UIStorytellerSelectionItem itemAtIndex = UIListStorytellerItems.GetItemAtIndex<UIStorytellerSelectionItem>(index++);
				itemAtIndex.Init(this, storyteller, isCustomStoryteller: false);
				itemAtIndex.IsOn = storyteller.GUID == _currentStoryteller;
			}
			if (StorytellerManager.Instance.HasCustomStoryteller)
			{
				UIStorytellerSelectionItem itemAtIndex2 = UIListStorytellerItems.GetItemAtIndex<UIStorytellerSelectionItem>(index++);
				itemAtIndex2.Init(this, CustomStoryteller, isCustomStoryteller: true);
				itemAtIndex2.IsOn = IsCustomStoryteller;
			}
			UIListStorytellerItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
			Storyteller currentStoryteller = CurrentStoryteller;
			PanelSpecificStoryteller.SetActive(!IsCustomStoryteller);
			UIStorytellerPortrait.RefreshStoryteller(currentStoryteller);
			TranslatedTextStorytellerName.Key = "Storyteller_" + currentStoryteller.DisplayName;
			TranslatedTextStorytellerDescription.Key = "StorytellerDescription_" + currentStoryteller.DisplayName;
			PanelCustomStoryteller.SetActive(IsCustomStoryteller);
			if (StorytellerManager.Instance.HasCustomStoryteller)
			{
				CustomStorytellerInspector.CreateOrUpdateComponentVisualFromObject(CustomStoryteller);
				CustomPortrait.RefreshStoryteller(CustomStoryteller);
				ButtonBackFromCustomStorytellerInTrainIntro.SetActive(base.PlayerOwner.Player.IsInIntro);
			}
			AudioEffectDuckChannel[] channelsToDuckWhileSelectingStoryteller = Settings.Get<Audio>().LiveMode.ChannelsToDuckWhileSelectingStoryteller;
			foreach (AudioEffectDuckChannel audioEffectDuckChannel in channelsToDuckWhileSelectingStoryteller)
			{
				AudioManager.Instance.DuckChannel(audioEffectDuckChannel.ChannelGUID, 123456uL, audioEffectDuckChannel.VolumeVariation);
			}
		}
	}

	public void SetCurrentStoryteller(Storyteller storyteller, bool isCustomStoryteller)
	{
		if (base.IsVisible)
		{
			AnimationStorytellerChanged.Play();
		}
		UI.Get<UIPickStorytellerTutorial>(0).Hide();
		Show();
		SavedGameManager.Instance.CurrentSavedGame.Data.UsesCustomStoryteller = isCustomStoryteller;
		if (isCustomStoryteller)
		{
			SavedGameManager.Instance.CurrentSavedGame.Data.Storyteller = (_currentStoryteller = 0uL);
			CustomStoryteller = storyteller;
		}
		else
		{
			if (base.PlayerOwner.Player.IsInIntro)
			{
				Storyteller storytellerByGUID = Settings.Get<Storytellers>().GetStorytellerByGUID(_currentStoryteller);
				if (storytellerByGUID != null)
				{
					StoryboardManager.Instance.Stop(storytellerByGUID.StoryboardZoomTrainIntro);
				}
				StoryboardManager.Instance.Play(storyteller.StoryboardZoomTrainIntro);
			}
			SavedGameManager.Instance.CurrentSavedGame.Data.Storyteller = (_currentStoryteller = storyteller.GUID);
		}
		StorytellerManager.Instance.CurrentStoryteller.AudioWhenClickingOnStoryteller.Play();
	}

	public override void Back()
	{
		base.Back();
		Hide();
		if (base.PlayerOwner.Player.IsInIntro)
		{
			Storyteller storytellerByGUID = Settings.Get<Storytellers>().GetStorytellerByGUID(_currentStoryteller);
			if (storytellerByGUID != null)
			{
				StoryboardManager.Instance.Stop(storytellerByGUID.StoryboardZoomTrainIntro);
			}
			UI.Get<UIPickStorytellerTutorial>(0).Show();
		}
	}

	protected override void OnHide()
	{
		base.OnHide();
		RegisterWindowForEscapeButtonEvent = true;
		SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
		SavedGameManager.Instance.CurrentSavedGame.Data.Storyteller = _currentStoryteller;
		SavedGameManager.Instance.CurrentSavedGame.Data.UsesCustomStoryteller = IsCustomStoryteller;
	}

	public void OnFinishSelectStoryteller()
	{
		if (base.PlayerOwner.Player.IsInIntro)
		{
			base.PlayerOwner.Player.IsInSelectStoryteller = false;
			Storyteller storytellerByGUID = Settings.Get<Storytellers>().GetStorytellerByGUID(_currentStoryteller);
			if (!StorytellerManager.Instance.IsUsingCustomStoryteller)
			{
				StoryboardManager.Instance.Stop(storytellerByGUID.StoryboardZoomTrainIntro);
			}
			StoryboardManager.Instance.Stop(Settings.Get<Storyboards>().TrainIntroFocusCamStorytellers);
			NeedsTutorialManager.Instance.AdvanceTutorial();
		}
		Hide();
	}

	public void CreateCustomStorytellerBasedOnThis()
	{
		if (base.PlayerOwner.Player.IsInIntro)
		{
			Storyteller storytellerByGUID = Settings.Get<Storytellers>().GetStorytellerByGUID(_currentStoryteller);
			StoryboardManager.Instance.Stop(storytellerByGUID.StoryboardZoomTrainIntro);
			StoryboardManager.Instance.Play(Settings.Get<Storyboards>().TrainIntroFocusCamStorytellers);
		}
		if (StorytellerManager.Instance.HasCustomStoryteller)
		{
			UI.Get<UIPrompt>().ShowYesNo("", TranslationManager.Get("UIStorytellerSelection_AlreadyHaveCustomStoryteller"), delegate
			{
				Overwrite();
			}, defaultIsYes: true, null, 0uL, 0uL);
		}
		else
		{
			Overwrite();
		}
		void Overwrite()
		{
			if (StorytellerManager.Instance.HasCustomStoryteller)
			{
				CustomStorytellerInspector.DeleteComponentVisualFromObject(SavedGameManager.Instance.CurrentSavedGame.Data.CustomStoryteller.GetType());
			}
			CustomStoryteller = JsonUtility.FromJson<Storyteller>(JsonUtility.ToJson(StorytellerManager.Instance.CurrentStoryteller, prettyPrint: false));
			SetCurrentStoryteller(CustomStoryteller, isCustomStoryteller: true);
		}
	}
}
