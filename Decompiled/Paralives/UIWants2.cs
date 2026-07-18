using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIWants2 : UIContainer
{
	[Header("References")]
	public UIList ActiveWantsList;

	public RectTransform Rect;

	public UIContainer TutorialOverlay;

	private ulong _previousCharacter;

	private void Update()
	{
		TutorialOverlay.IsVisible = base.IsVisible && WantsTutorialManager.Instance.TutorialStep == WantsTutorialSteps.ActiveWants;
		if (!base.IsVisible)
		{
			return;
		}
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			ActiveWantsList.DeactivateAndPoolAllItems();
			return;
		}
		ulong num = selectedCharactersGUID[0];
		AssetCharacter character = AssetManager.Instance.GetCharacter(num);
		if (character != null && character.Data != null)
		{
			UpdateActiveWants(character);
			if (_previousCharacter != num)
			{
				_previousCharacter = num;
				LayoutRebuilder.ForceRebuildLayoutImmediate(Rect);
				LayoutRebuilder.ForceRebuildLayoutImmediate(UI.Get<UIThoughts>(0).VerticalLayoutRectTransform);
			}
		}
	}

	private void UpdateActiveWants(AssetCharacter character)
	{
		int num = 0;
		Wants wants = Settings.Get<Wants>();
		int wantCapacity = WantsManager.Instance.GetWantCapacity(character);
		foreach (AssetCharacterWantData want in character.Data.Wants)
		{
			Want wantByGUID = wants.GetWantByGUID(want.WantGUID);
			if (wantByGUID != null && wantByGUID.WantType == WantTypes.Want)
			{
				ActiveWantsList.GetOrReplaceItemAtIndex<UIActiveWant2Item>(num).Init(want, wantByGUID, character);
				num++;
			}
		}
		for (int i = num; i < wantCapacity; i++)
		{
			ActiveWantsList.GetOrReplaceItemAtIndex<UIActiveWant2Item>(num).Init(null, null, null);
			num++;
		}
		ActiveWantsList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	public void OnWantItemClicked(AssetCharacterOfferedWant want)
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharactersGUID[0]);
		if (Settings.Get<Wants>().GetWantByGUID(want.WantGUID).WantType != WantTypes.Reaction && !WantsManager.Instance.CanGetNewWants(character))
		{
			Settings.Get<Audio>().LiveMode.AudioWantCantAdd.Play();
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIWants_CanNotGetMoreWants"));
			return;
		}
		Settings.Get<Audio>().LiveMode.AudioWantAdded.Play();
		WantsManager.Instance.AddWant(character, want.WantGUID, want.BrainLogicGUID, want.OtherCharacterGUID, want.SkillGUID, want.SkinGUID, want.CatalogueGUID);
		WantsManager.Instance.SetCooldowns(character, want.BrainLogicGUID, want.EmotionGUID);
		WantsManager.Instance.CleanupOfferedWants(character);
		Update();
	}

	public void ProgressTutorial()
	{
		WantsTutorialManager.Instance.AdvanceTutorial();
	}
}
