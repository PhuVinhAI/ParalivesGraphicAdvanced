using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UISecondaryEquipmentSelection : UIWindow
{
	public UISecondaryEquipmentsList UISecondaryEquipments;

	public RectTransform Container;

	public RectTransformPlacement Placement;

	public GridLayoutGroup EquipmentItemList;

	public void Show(ulong equipmentGUID, RectTransform buttonPosition, UserChangedSecondaryEquipment userChangedSecondaryEquipment)
	{
		UISecondaryEquipments.Init(base.PlayerOwnerIndex, equipmentGUID, userChangedSecondaryEquipment);
		Equipment equipment = Settings.Get<Equipment>();
		int num = EquipmentItemList.padding.top + EquipmentItemList.padding.bottom;
		float y = EquipmentItemList.spacing.y;
		int num2 = equipment.GetEquipmentByGUID(equipmentGUID).SecondaryPiecesOfEquipment.Length;
		float y2 = EquipmentItemList.cellSize.y;
		int num3 = Mathf.Min(equipment.MaxNumberOfRowsInLayersUI, Mathf.CeilToInt((float)num2 / (float)equipment.NumberOfEquipmentPerRowInLayersUI));
		Container.sizeDelta = new Vector2(Container.sizeDelta.x, (float)num3 * y2 + (float)(num3 - 1) * y + (float)num);
		Placement.Place(buttonPosition, 0f, 0f, 15f, placeVertically: true);
		Settings.Get<Audio>().CharacterCreator.AudioOpenSecondaryItemMenu.Play();
		Show();
	}

	public override void Back()
	{
		Hide();
	}

	protected override void OnHide()
	{
		Settings.Get<Audio>().CharacterCreator.AudioCloseSecondaryItemMenu.Play();
		UISecondaryEquipments.enabled = false;
	}
}
