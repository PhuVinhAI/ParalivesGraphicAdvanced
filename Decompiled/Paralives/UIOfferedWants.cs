using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIOfferedWants : UIWindow
{
	[Header("References")]
	public UIList OfferedWantsList;

	public RectTransformPlacement Placement;

	public UIContainer TutorialOverlay;

	private AssetCharacter _character;

	public RectTransform EmotionRect { get; set; }

	public void Init(RectTransform emotionRect, List<AssetCharacterOfferedWant> wants, AssetCharacter character)
	{
		base.Show();
		EmotionRect = emotionRect;
		Placement.Place(emotionRect);
		TutorialOverlay.IsVisible = WantsTutorialManager.Instance.TutorialStep == WantsTutorialSteps.PickAWant;
		OfferedWantsList.DeactivateAndPoolAllItems();
		int num = 0;
		foreach (AssetCharacterOfferedWant want in wants)
		{
			OfferedWantsList.GetItemAtIndex<UIOfferedWantsItem>(num++).Init(want);
		}
		_character = character;
		PauseTimeWhenShown = true;
		RectTransform[] componentsInChildren = GetComponentsInChildren<RectTransform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i]);
		}
	}

	private void Update()
	{
		if (PlayerManager.Instance.Players[0].GetSelectedCharacterGUID() != _character.GUID)
		{
			Back();
		}
	}

	public override void Back()
	{
		Hide();
	}
}
