using UnityEngine;

public class UICharacterCreatorSliders : UIListItemBase
{
	public UIList UIList;

	public RectTransform RectTransform;

	private void OnDisable()
	{
		UIList.DeactivateAndPoolAllItems();
	}
}
