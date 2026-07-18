using UnityEngine;

public class UICharacterCreatorContextualListPresets : UIListItemBase
{
	public UIList UIList;

	public RectTransform RectTransform;

	private void OnDisable()
	{
		UIList.DeactivateAndPoolAllItems();
	}
}
