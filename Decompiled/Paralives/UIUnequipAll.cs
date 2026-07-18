using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIUnequipAll : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public GameObject UnequipAllImage;

	private bool _isInited;

	private bool _isHovered;

	private UIGenericCategoriesData TagData { get; set; }

	private void Update()
	{
		if (!_isInited)
		{
			UnequipAllImage.SetActive(value: false);
			return;
		}
		bool active = _isHovered;
		if (_isHovered)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[TagData.PlayerOwnerIndex].GetSelectedCharacterGUID());
			int maxRecursiveLevelForUnequipAll = Settings.Get<CharacterCreatorTags>().MaxRecursiveLevelForUnequipAll;
			active = EquipmentManager.Instance.IsAnyEquippedByTagGUID(character, TagData.Tag, maxRecursiveLevelForUnequipAll);
		}
		UnequipAllImage.SetActive(active);
	}

	public void Init(UIGenericCategoriesData tagData)
	{
		if (tagData.IsCharacterCreatorTag)
		{
			_isInited = true;
			_isHovered = false;
			TagData = tagData;
			Update();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_isHovered = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_isHovered = false;
	}

	public void OnUnequipAll()
	{
		Player player = PlayerManager.Instance.Players[TagData.PlayerOwnerIndex];
		AssetCharacter character = AssetManager.Instance.GetCharacter(player.GetSelectedCharacterGUID());
		int maxRecursiveLevelForUnequipAll = Settings.Get<CharacterCreatorTags>().MaxRecursiveLevelForUnequipAll;
		List<SaveDataCharacterEquipment> list = EquipmentManager.Instance.UnequipAllByTagGUID(character, BodySides.Unspecified, TagData.Tag, maxRecursiveLevelForUnequipAll, forceUnequip: false, 0uL, null, 0uL);
		list.AddRange(EquipmentManager.Instance.UnequipAllByTagGUID(character, BodySides.Left, TagData.Tag, maxRecursiveLevelForUnequipAll, forceUnequip: false, 0uL, null, 0uL));
		list.AddRange(EquipmentManager.Instance.UnequipAllByTagGUID(character, BodySides.Right, TagData.Tag, maxRecursiveLevelForUnequipAll, forceUnequip: false, 0uL, null, 0uL));
		int actionID = UndoRedoManager.Instance.GenerateID(TagData.PlayerOwnerIndex);
		foreach (SaveDataCharacterEquipment item in list)
		{
			UndoRedoManager.Instance.AddAction(new SetEquipmentAction
			{
				CharacterGUID = PlayerManager.Instance.Players[TagData.PlayerOwnerIndex].GetSelectedCharacterGUID(),
				EquipmentGUID = item.EquipmentGUID,
				SetValue = false,
				Side = item.Side,
				Colors = item.Colors,
				Opacity = item.Opacity,
				ActionID = actionID
			}, TagData.PlayerOwnerIndex);
		}
	}
}
