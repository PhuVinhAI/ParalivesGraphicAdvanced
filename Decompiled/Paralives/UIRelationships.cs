using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIRelationships : UIWindow
{
	[Header("References")]
	public UIList UIListOtherCharacters;

	public UIProfile OtherCharacterProfile;

	public GameObject EditRelationshipLabelsButton;

	public GameObject PanelLabels;

	public GameObject PanelLabelsButton;

	public GameObject PanelLabelsButtonFocused;

	public GameObject PanelInfos;

	public GameObject PanelInfosButton;

	public GameObject PanelInfosButtonFocused;

	public GameObject LabelEmptyRelationshipList;

	[Header("Selected Character Info Panel")]
	public TextMeshProUGUI[] OtherCharacterName;

	public UIList UIListLabels;

	public RectTransform LabelsContainer;

	private ulong _lastOtherCharacter;

	private ulong _selectedCharacter;

	private bool _shouldRefreshLayout;

	private List<ulong> _alreadyShown = new List<ulong>();

	public ulong RelationshipWithCharacter { get; set; }

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		bool active = base.PlayerOwner.Player.State == GameStates.CharacterCreator;
		EditRelationshipLabelsButton.SetActive(active);
		UpdateCharacterList();
		UpdateLabelList();
		PanelLabelsButton.SetActive(RelationshipWithCharacter != 0);
		PanelInfosButton.SetActive(RelationshipWithCharacter != 0);
		if (_lastOtherCharacter != RelationshipWithCharacter)
		{
			_lastOtherCharacter = RelationshipWithCharacter;
			OtherCharacterProfile.UIList.DeactivateAndPoolAllItems();
			UIRelationshipsPicker orNull = UI.GetOrNull<UIRelationshipsPicker>(base.PlayerOwnerIndex);
			if (orNull != null && orNull.IsVisible)
			{
				orNull.Init(_selectedCharacter, RelationshipWithCharacter);
			}
		}
		if (_shouldRefreshLayout)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(LabelsContainer);
			LayoutRebuilder.ForceRebuildLayoutImmediate(PanelLabels.GetComponent<RectTransform>());
			_shouldRefreshLayout = false;
		}
	}

	private void UpdateCharacterList()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
		if (RelationshipWithCharacter == selectedCharacterGUID)
		{
			RelationshipWithCharacter = _selectedCharacter;
		}
		if (_selectedCharacter != selectedCharacterGUID)
		{
			_selectedCharacter = selectedCharacterGUID;
			_shouldRefreshLayout = true;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		int num = 0;
		_alreadyShown.Clear();
		foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
		{
			ulong with = relationship.With;
			if (!_alreadyShown.Contains(with))
			{
				AssetCharacter character2 = AssetManager.Instance.GetCharacter(with);
				if (character2 != null)
				{
					_alreadyShown.Add(with);
					UIRelationshipsCharacter itemAtIndex = UIListOtherCharacters.GetItemAtIndex<UIRelationshipsCharacter>(num);
					itemAtIndex.Init(this, character2);
					itemAtIndex.IsOn = with == RelationshipWithCharacter;
					num++;
				}
			}
		}
		UIListOtherCharacters.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		LabelEmptyRelationshipList.SetActive(num == 0);
	}

	private void UpdateLabelList()
	{
		int num = 0;
		bool flag = RelationshipWithCharacter != 0;
		if (flag)
		{
			_shouldRefreshLayout = true;
			AssetCharacter character = AssetManager.Instance.GetCharacter(RelationshipWithCharacter);
			AssetSavedGame currentSavedGame = SavedGameManager.Instance.CurrentSavedGame;
			bool flag2 = false;
			foreach (ulong character3 in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
			{
				if (RelationshipWithCharacter == character3)
				{
					KnownInformationOnCharacter knownInformation = (KnownInformationOnCharacter)Enum.GetValues(typeof(KnownInformationOnCharacter)).Cast<int>().Sum();
					AssetCharacter character2 = AssetManager.Instance.GetCharacter(character3);
					OtherCharacterProfile.Refresh(base.PlayerOwnerIndex, knownInformation, character2);
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				KnownInformationOnCharacter knownInformation2 = (KnownInformationOnCharacter)0;
				foreach (AssetKnownInformationOnCharacterData knownInformationOnCharacter in currentSavedGame.Data.KnownInformationOnCharacters)
				{
					if (knownInformationOnCharacter.CharacterGUID == RelationshipWithCharacter)
					{
						knownInformation2 = knownInformationOnCharacter.KnownInformation;
						break;
					}
				}
				OtherCharacterProfile.ObscuredGetToKnowInformation = true;
				OtherCharacterProfile.Refresh(base.PlayerOwnerIndex, knownInformation2, character);
			}
			else
			{
				OtherCharacterProfile.ObscuredGetToKnowInformation = false;
			}
			TextMeshProUGUI[] otherCharacterName = OtherCharacterName;
			for (int i = 0; i < otherCharacterName.Length; i++)
			{
				otherCharacterName[i].text = character.Data.FullName;
			}
			ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
			List<AssetCharacterRelationshipLabelData> labelsBetweenCharacters = RelationshipManager.Instance.GetLabelsBetweenCharacters(selectedCharacterGUID, RelationshipWithCharacter);
			if (labelsBetweenCharacters == null || labelsBetweenCharacters.Count == 0)
			{
				flag = false;
			}
			else
			{
				foreach (AssetCharacterRelationshipLabelData item in labelsBetweenCharacters)
				{
					RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(item.LabelGUID);
					if (labelByGUID != null && !labelByGUID.IsHidden)
					{
						UIListLabels.GetItemAtIndex<UIRelationshipsLabel>(num).Init(item, selectedCharacterGUID, RelationshipWithCharacter);
						num++;
					}
				}
			}
		}
		if (flag && !PanelLabels.activeSelf && !PanelInfos.activeSelf)
		{
			PanelLabels.SetActive(value: true);
		}
		UIListLabels.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	public void OnEditRelationships()
	{
		UIRelationshipsPicker uIRelationshipsPicker = UI.Get<UIRelationshipsPicker>(base.PlayerOwnerIndex);
		uIRelationshipsPicker.Init(_selectedCharacter, RelationshipWithCharacter);
		uIRelationshipsPicker.Show();
	}

	public void OnButtonSeeFamilyTree()
	{
		UIFamilyTreeCharacter uIFamilyTreeCharacter = UI.Get<UIFamilyTreeCharacter>(base.PlayerOwnerIndex);
		uIFamilyTreeCharacter.Init();
		uIFamilyTreeCharacter.Show();
	}

	public override void Show()
	{
		base.Show();
		_shouldRefreshLayout = true;
	}

	public override void Hide()
	{
		UIRelationshipsPicker uIRelationshipsPicker = UI.Get<UIRelationshipsPicker>(base.PlayerOwnerIndex);
		if (uIRelationshipsPicker != null && uIRelationshipsPicker.IsVisible)
		{
			uIRelationshipsPicker.Hide();
		}
		UIFamilyTreeCharacter uIFamilyTreeCharacter = UI.Get<UIFamilyTreeCharacter>(base.PlayerOwnerIndex);
		if (uIFamilyTreeCharacter != null && uIFamilyTreeCharacter.IsVisible)
		{
			uIFamilyTreeCharacter.Hide();
		}
		base.Hide();
	}

	public override void Back()
	{
		Hide();
	}

	public void OnButtonLabels()
	{
		PanelLabels.SetActive(value: true);
		PanelLabelsButtonFocused.SetActive(value: true);
		PanelInfos.SetActive(value: false);
	}

	public void OnButtonInfos()
	{
		PanelLabels.SetActive(value: false);
		PanelLabelsButtonFocused.SetActive(value: false);
		PanelInfos.SetActive(value: true);
	}

	public void OnClickFindParafolk()
	{
		HybridCameraFree freeCamera = PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex).HybridCamera.FreeCamera;
		AssetCharacter character = AssetManager.Instance.GetCharacter(RelationshipWithCharacter);
		if (character.IsInImpostorLot)
		{
			UI.Get<UITownMap>(base.PlayerOwnerIndex).AddTemporaryCharacterToDisplay(character.GUID);
			Vector3 position = character.Data.Position + freeCamera.LookTarget.transform.right * -20f;
			freeCamera.ZoomTo(position, 1f);
		}
		else
		{
			Vector3 position2 = character.Data.Position + freeCamera.LookTarget.transform.right * -1f;
			freeCamera.ZoomTo(position2, 0.1f);
		}
	}
}
