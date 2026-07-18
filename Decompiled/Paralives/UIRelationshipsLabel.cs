using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIRelationshipsLabel : UIListItemBase
{
	[Header("References")]
	public TranslatedText LabelName;

	public TextMeshProUGUI LabelLevel;

	public Image LabelBackground;

	[Header("Label Design - Normal")]
	public Sprite NormalLabelSprite;

	public Color NormalLabelColor;

	[Header("Label Design - Combo")]
	public Sprite ComboLabelSprite;

	public Color CombolabelColor;

	[Header("References for clickable labels only")]
	public Image BackgroundLabelImage;

	public Sprite SelectedBackgroundSprite;

	public Sprite UnselectedBackgroundSprite;

	public GameObject[] ButtonsLevelUpAndDown;

	private bool _isEditable;

	private bool _isSelected;

	private ulong _character;

	private ulong _otherCharacter;

	private AssetCharacterRelationshipLabelData _data;

	private bool _levelingUp;

	private bool _isGroupLevelingUp;

	public void Init(AssetCharacterRelationshipLabelData data, ulong characterGUID, ulong otherCharacterGUID, bool isEditable = false, bool isLevelingUp = false, bool isGroupLevelingUp = false)
	{
		_levelingUp = isLevelingUp;
		_isGroupLevelingUp = isGroupLevelingUp;
		_data = data;
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(data.LabelGUID);
		LabelName.SetGenderGUID(PersonalityManager.Instance.GetGenderFromPronouns(AssetManager.Instance.GetCharacter(otherCharacterGUID)));
		LabelName.Key = "RelationshipLabel_" + labelByGUID.DisplayName;
		if (!isEditable)
		{
			if (labelByGUID.IsComboLabel)
			{
				LabelBackground.sprite = ComboLabelSprite;
				LabelBackground.color = CombolabelColor;
			}
			else
			{
				LabelBackground.sprite = NormalLabelSprite;
				LabelBackground.color = NormalLabelColor;
			}
		}
		_isEditable = isEditable;
		_character = characterGUID;
		_otherCharacter = otherCharacterGUID;
		Update();
	}

	private void Update()
	{
		LabelLevel.text = (_isGroupLevelingUp ? "+1" : ((_data.Level == 0) ? "" : (_levelingUp ? $"{_data.Level}->{_data.Level + 1}" : $"<size=65%>lvl </size>{_data.Level}")));
		if (_isEditable)
		{
			_isSelected = RelationshipManager.Instance.IsRelationshipLabelPresent(_character, _otherCharacter, _data.LabelGUID);
			BackgroundLabelImage.sprite = (_isSelected ? SelectedBackgroundSprite : UnselectedBackgroundSprite);
			GameObject[] buttonsLevelUpAndDown = ButtonsLevelUpAndDown;
			for (int i = 0; i < buttonsLevelUpAndDown.Length; i++)
			{
				buttonsLevelUpAndDown[i].SetActive(_isSelected && Settings.Get<RelationshipLabels>().AllowCompleteLabelEdition);
			}
		}
	}

	public void OnToggleRelationship()
	{
		if (_isEditable)
		{
			if (_isSelected)
			{
				RelationshipManager.Instance.RemoveRelationshipLabel(_character, _otherCharacter, _data.LabelGUID, canRemoveSymmetricalLabel: true);
				_data.Level = 0;
			}
			else
			{
				RelationshipManager.Instance.UnlockLabel(_character, _otherCharacter, _data.LabelGUID, canAddInverseLabels: true, canAddOtherRelativeLabels: true);
				_data = RelationshipManager.Instance.GetRelationshipLabel(_character, _otherCharacter, _data.LabelGUID);
			}
			UIRelationshipsPicker orNull = UI.GetOrNull<UIRelationshipsPicker>(0);
			if (orNull != null)
			{
				orNull.Refresh();
			}
		}
	}

	public void OnLevelUp()
	{
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		RelationshipLabel labelByGUID = relationshipLabels.GetLabelByGUID(_data.LabelGUID);
		int num = relationshipLabels.DefaultLabelMaxLevel;
		if (labelByGUID.OverrideMaxLevel > 0)
		{
			num = labelByGUID.OverrideMaxLevel;
		}
		if (_data.Level + 1 <= num)
		{
			RelationshipManager.Instance.IncrementLabelLevel(_character, _otherCharacter, _data.LabelGUID, 1, canLevelSymmetricalRelationship: true);
		}
	}

	public void OnLevelDown()
	{
		if (_data.Level - 1 >= 1)
		{
			RelationshipManager.Instance.IncrementLabelLevel(_character, _otherCharacter, _data.LabelGUID, -1, canLevelSymmetricalRelationship: true);
		}
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(_data.LabelGUID, "Relationship Label");
	}
}
