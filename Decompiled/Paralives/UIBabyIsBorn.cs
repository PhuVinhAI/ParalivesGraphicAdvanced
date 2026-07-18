using System.Collections.Generic;
using UnityEngine;

public class UIBabyIsBorn : UIWindow
{
	[Header("References")]
	public ParaButton OKButton;

	public UIList ListOfBabyItems;

	private float _pauseTimer = 2.5f;

	public void Show(List<AssetCharacter> babies, AssetCharacter pregnantCharacter, ulong otherParent)
	{
		_pauseTimer = 2.5f;
		int index = 0;
		foreach (AssetCharacter baby in babies)
		{
			ListOfBabyItems.GetOrReplaceItemAtIndex<UIBabyIsBornBabyItem>(index++).Refresh(baby, pregnantCharacter, otherParent);
		}
		ListOfBabyItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		OKButton.transform.SetAsLastSibling();
		base.Show();
		Update();
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		if (_pauseTimer >= 0f)
		{
			_pauseTimer -= Time.deltaTime;
		}
		HideOtherInterfacesWhenShown = _pauseTimer <= 0f;
		PauseTimeWhenShown = _pauseTimer <= 0f;
		bool interactable = true;
		foreach (UIBabyIsBornBabyItem currentItem in ListOfBabyItems.CurrentItems)
		{
			currentItem.UpdateBabyThumbnailAndName();
			if (!currentItem.IsNameValid())
			{
				interactable = false;
			}
		}
		OKButton.Interactable = interactable;
	}

	public void ConfirmAndClose()
	{
		foreach (UIBabyIsBornBabyItem currentItem in ListOfBabyItems.CurrentItems)
		{
			currentItem.Confirm();
		}
		Hide();
	}
}
