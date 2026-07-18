using TMPro;
using UnityEngine;

public class UIRelationshipsCharacter : UIListItemBase
{
	[Header("References")]
	public CharacterThumbnail Thumbnail;

	public TextMeshProUGUI LabelCharacterName;

	private UIRelationships _ui;

	public AssetCharacter _character { get; set; }

	public void Init(AssetCharacter character)
	{
		_character = character;
		Thumbnail.InitCharacter(_character);
		LabelCharacterName.text = character.Data.ShortName;
	}

	public void Init(UIRelationships uiRelationships, AssetCharacter character)
	{
		_ui = uiRelationships;
		Init(character);
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		if (_ui != null)
		{
			_ui.RelationshipWithCharacter = _character.GUID;
		}
	}
}
