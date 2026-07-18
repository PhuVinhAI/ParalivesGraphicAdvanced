using UnityEngine;

public class UICharacterCreatorContextualListEquipments : UIListItemBase
{
	public UIList UIList;

	public RectTransform RectTransform;

	private void OnDisable()
	{
		UIList.DeactivateAndPoolAllItems();
	}

	public void RefreshEquippedEquipmentThumbnails(ulong equipmentGUID, Color[] colors, ulong patternGUID)
	{
		foreach (UIEquipmentItem currentItem in UIList.CurrentItems)
		{
			currentItem.RefreshThumbnailIfEquipped(equipmentGUID, colors, patternGUID);
		}
	}
}
