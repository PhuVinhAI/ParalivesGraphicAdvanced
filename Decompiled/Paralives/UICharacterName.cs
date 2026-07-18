using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterName : UIWindow
{
	[Header("References")]
	public TMP_InputField LabelNickname;

	public TMP_InputField LabelFirstName;

	public TMP_InputField LabelMiddleName;

	public TMP_InputField LabelLastName;

	public GameObject LabelNoName;

	public Toggle ToggleHasNickName;

	public Toggle ToggleHasFirstName;

	public Toggle ToggleHasMiddleName;

	public Toggle ToggleHasLastName;

	public Toggle ToggleInvertFirstAndLastName;

	public GameObject SpacerNickName;

	public GameObject SpacerMiddleName;

	public UICharacterCreator UICharacterCreator;

	public AssetCharacter CurrentCharacter { get; set; }

	public AssetCharacterData CurrentCharacterData { get; set; }

	public void UpdateUIForPlayer(AssetCharacter character)
	{
		CurrentCharacter = character;
		CurrentCharacterData = character.Data;
		if (!LabelNickname.isFocused)
		{
			LabelNickname.text = CurrentCharacterData.NickName.ToString();
		}
		if (!LabelFirstName.isFocused)
		{
			LabelFirstName.text = CurrentCharacterData.FirstName.ToString();
		}
		if (!LabelMiddleName.isFocused)
		{
			LabelMiddleName.text = CurrentCharacterData.MiddleName.ToString();
		}
		if (!LabelLastName.isFocused)
		{
			LabelLastName.text = CurrentCharacterData.LastName.ToString();
		}
		LabelNoName.SetActive(!CurrentCharacterData.HasFirstName && !CurrentCharacterData.HasLastName);
		LabelFirstName.gameObject.SetActive(CurrentCharacterData.HasFirstName);
		LabelLastName.gameObject.SetActive(CurrentCharacterData.HasLastName);
		if (CurrentCharacterData.InvertFirstAndLastName)
		{
			LabelFirstName.transform.SetAsLastSibling();
		}
		else
		{
			LabelLastName.transform.SetAsLastSibling();
		}
		ToggleHasNickName.isOn = CurrentCharacterData.HasNickName;
		ToggleHasFirstName.isOn = CurrentCharacterData.HasFirstName;
		ToggleHasMiddleName.isOn = CurrentCharacterData.HasMiddleName;
		ToggleHasLastName.isOn = CurrentCharacterData.HasLastName;
		ToggleInvertFirstAndLastName.isOn = CurrentCharacterData.InvertFirstAndLastName;
		LabelNickname.gameObject.SetActive(CurrentCharacterData.HasNickName);
		SpacerNickName.SetActive(CurrentCharacterData.HasNickName);
		LabelMiddleName.gameObject.SetActive(CurrentCharacterData.HasMiddleName);
		SpacerMiddleName.SetActive(CurrentCharacterData.HasMiddleName);
	}

	public void OnNickNameChanged()
	{
		UndoRedoManager.Instance.AddAction(new SetNicknameAction
		{
			OldNickname = CurrentCharacterData.NickName,
			NewNickname = LabelNickname.text
		}, CurrentCharacter.GetSelectingPlayer());
		CurrentCharacterData.NickName = LabelNickname.text;
	}

	public void OnFirstNameChanged()
	{
		UndoRedoManager.Instance.AddAction(new SetFirstNameAction
		{
			OldFirstName = CurrentCharacterData.FirstName,
			NewFirstName = LabelFirstName.text
		}, CurrentCharacter.GetSelectingPlayer());
		CurrentCharacterData.FirstName = LabelFirstName.text;
		UICharacterCreator.SetCurrentCharacterName(CurrentCharacter);
	}

	public void OnMiddleNameChanged()
	{
		UndoRedoManager.Instance.AddAction(new SetMiddleNameAction
		{
			OldMiddleName = CurrentCharacterData.MiddleName,
			NewMiddleName = LabelMiddleName.text
		}, CurrentCharacter.GetSelectingPlayer());
		CurrentCharacterData.MiddleName = LabelMiddleName.text;
		UICharacterCreator.SetCurrentCharacterName(CurrentCharacter);
	}

	public void OnLastNameChanged()
	{
		UndoRedoManager.Instance.AddAction(new SetLastNameAction
		{
			OldLastName = CurrentCharacterData.LastName,
			NewLastName = LabelLastName.text
		}, CurrentCharacter.GetSelectingPlayer());
		CurrentCharacterData.LastName = LabelLastName.text;
		UICharacterCreator.SetCurrentCharacterName(CurrentCharacter);
	}

	public void OnToggleHasNickNameClicked()
	{
		UndoRedoManager.Instance.AddAction(new SetHasNicknameAction
		{
			SetValue = ToggleHasNickName.isOn
		}, CurrentCharacter.GetSelectingPlayer());
		CurrentCharacterData.HasNickName = ToggleHasNickName.isOn;
	}

	public void OnToggleHasFirstNameClicked()
	{
		UndoRedoManager.Instance.AddAction(new SetHasFirstNameAction
		{
			SetValue = ToggleHasFirstName.isOn
		}, CurrentCharacter.GetSelectingPlayer());
		CurrentCharacterData.HasFirstName = ToggleHasFirstName.isOn;
	}

	public void OnToggleHasMiddleNameClicked()
	{
		UndoRedoManager.Instance.AddAction(new SetHasMiddleNameAction
		{
			SetValue = ToggleHasMiddleName.isOn
		}, CurrentCharacter.GetSelectingPlayer());
		CurrentCharacterData.HasMiddleName = ToggleHasMiddleName.isOn;
	}

	public void OnToggleHasLastNameClicked()
	{
		UndoRedoManager.Instance.AddAction(new SetHasLastNameAction
		{
			SetValue = ToggleHasLastName.isOn
		}, CurrentCharacter.GetSelectingPlayer());
		CurrentCharacterData.HasLastName = ToggleHasLastName.isOn;
	}

	public void OnToggleInvertNamesClicked()
	{
		UndoRedoManager.Instance.AddAction(new SetInvertNamesAction
		{
			SetValue = ToggleInvertFirstAndLastName.isOn
		}, CurrentCharacter.GetSelectingPlayer());
		CurrentCharacterData.InvertFirstAndLastName = ToggleInvertFirstAndLastName.isOn;
	}

	public override void Back()
	{
		Hide();
	}

	protected override void OnHide()
	{
		base.OnHide();
		if (CurrentCharacterData != null)
		{
			if (CurrentCharacterData.NickName == "")
			{
				CurrentCharacterData.HasNickName = false;
			}
			if (CurrentCharacterData.MiddleName == "")
			{
				CurrentCharacterData.HasMiddleName = false;
			}
		}
	}
}
