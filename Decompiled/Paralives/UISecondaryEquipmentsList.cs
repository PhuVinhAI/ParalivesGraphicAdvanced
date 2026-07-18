using Setting;

public class UISecondaryEquipmentsList : UIListItemBase
{
	public UIList UIList;

	private int _playerOwnerIndex;

	private EquipmentItem _primaryEquipment;

	private UserChangedSecondaryEquipment _userChangedSecondaryEquipment;

	public void Init(int playerOwnerIndex, ulong primaryEquipmentGUID, UserChangedSecondaryEquipment userChangedSecondaryEquipment)
	{
		_playerOwnerIndex = playerOwnerIndex;
		_primaryEquipment = Settings.Get<Equipment>().GetEquipmentByGUID(primaryEquipmentGUID);
		_userChangedSecondaryEquipment = userChangedSecondaryEquipment;
		RefreshEquipmentList();
	}

	private void RefreshEquipmentList()
	{
		UIList.DeactivateAndPoolAllItems();
		Equipment equipment = Settings.Get<Equipment>();
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[_playerOwnerIndex].GetSelectedCharacterGUID();
		CharacterCreatorTags tagSettings = Settings.Get<CharacterCreatorTags>();
		CharacterRequirements requirementSettings = Settings.Get<CharacterRequirements>();
		Equipment equipment2 = Settings.Get<Equipment>();
		int num = 0;
		UlongAndGuid[] secondaryPiecesOfEquipment = _primaryEquipment.SecondaryPiecesOfEquipment;
		foreach (UlongAndGuid ulongAndGuid in secondaryPiecesOfEquipment)
		{
			EquipmentItem equipmentByGUID = equipment2.GetEquipmentByGUID(ulongAndGuid);
			if (EquipmentManager.Instance.ProcessCharacterRequirement(selectedCharacterGUID, equipmentByGUID, tagSettings, requirementSettings))
			{
				EquipmentItem equipmentByGUID2 = equipment.GetEquipmentByGUID(ulongAndGuid);
				UIList.CreateItemAtIndex<UIEquipmentItem>(num).Init(equipmentByGUID2, _playerOwnerIndex, null, _primaryEquipment.GUID, _userChangedSecondaryEquipment, null, null, 0uL);
				num++;
			}
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	private void OnDisable()
	{
		_userChangedSecondaryEquipment = null;
		UIList.DeactivateAndPoolAllItems();
	}
}
