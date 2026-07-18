using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UIProfilePickPersonalityTrait : UIWindow
{
	public UIList UIListTraits;

	public RectTransformPlacement Placement;

	public List<(PersonalityTrait trait, Action action)> Traits { get; private set; }

	public Action ClickAction { get; set; }

	public UIWindow ParentWindow { get; private set; }

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		if (ParentWindow != null && !ParentWindow.IsVisible)
		{
			Hide();
		}
		int num = 0;
		foreach (var trait in Traits)
		{
			UIListTraits.GetOrReplaceItemAtIndex<UIProfilePickPersonalityTraitItem>(num++).Refresh(trait.trait, trait.action);
		}
		UIListTraits.DeactivateAndPoolAllItemsAtIndexAndAfter(Traits.Count);
	}

	public void Toggle(List<(PersonalityTrait, Action)> traits, RectTransform rect, UIWindow parentWindow)
	{
		Placement.Place(rect);
		Traits = traits;
		ParentWindow = parentWindow;
		if (base.IsVisible)
		{
			Hide();
		}
		else
		{
			base.Show();
		}
	}

	public override void Back()
	{
		base.Hide();
	}

	public override void Hide()
	{
		base.Hide();
	}
}
