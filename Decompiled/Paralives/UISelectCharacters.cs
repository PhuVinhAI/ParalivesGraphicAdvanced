using System.Collections.Generic;
using UnityEngine;

public class UISelectCharacters : UIWindow
{
	public delegate void UserSelectedCharacters(List<AssetCharacter> characters, ulong townAutonomyRule, ulong lotGUID, ulong notificationNormalGUID, ulong notificationErrorGUID);

	[Header("References")]
	public UIList CharacterList;

	private List<AssetCharacter> _characters = new List<AssetCharacter>();

	private ulong _townAutonomyRule;

	private ulong _lotGUID;

	private ulong _notificationNormalGUID;

	private ulong _notificationErrorGUID;

	public event UserSelectedCharacters ActionUserSelectedCharacters;

	public void Init(List<AssetCharacter> characters, ulong townAutonomyRule, ulong lotGUID, ulong notificationNormalGUID, ulong notificationErrorGUID, UserSelectedCharacters userSelectedCharactersCallback)
	{
		_characters = characters;
		_townAutonomyRule = townAutonomyRule;
		_lotGUID = lotGUID;
		_notificationNormalGUID = notificationNormalGUID;
		_notificationErrorGUID = notificationErrorGUID;
		int index = 0;
		foreach (AssetCharacter character in characters)
		{
			CharacterList.GetOrReplaceItemAtIndex<UIRelationshipsCharacter>(index++).Init(character);
		}
		CharacterList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		this.ActionUserSelectedCharacters = userSelectedCharactersCallback;
	}

	public void OnValidateClicked()
	{
		List<AssetCharacter> list = new List<AssetCharacter>();
		for (int i = 0; i < CharacterList.CurrentItems.Count; i++)
		{
			if (CharacterList.CurrentItems[i].IsOn)
			{
				list.Add(_characters[i]);
			}
		}
		this.ActionUserSelectedCharacters(list, _townAutonomyRule, _lotGUID, _notificationNormalGUID, _notificationErrorGUID);
		Hide();
	}
}
