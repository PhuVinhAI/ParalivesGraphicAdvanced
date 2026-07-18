using UnityEngine;

public class UICharacterNPCItem : UICharacterListItem
{
	[Header("Together Cards")]
	public UIResults TogetherCardResults;

	public bool IsOverflowIcon { get; set; }

	public bool IsInTogetherCards { get; set; }

	public ulong CurrentSocialGroup { get; set; }

	public override bool UpdateItem(AssetCharacter character, UICharacters ui)
	{
		_ui = ui;
		if (IsOverflowIcon)
		{
			Thumbnail.ThumbnailImage.sprite = null;
		}
		else
		{
			Thumbnail.InitCharacter(character);
		}
		return false;
	}

	protected override void OnListItemClicked()
	{
		if (GreyedOut.activeInHierarchy)
		{
			return;
		}
		if (_ui.IsInTargetCharacterSelectionMode)
		{
			_ui.OnCharacterSelection(base.CharacterGUID);
		}
		if (!IsOverflowIcon && !IsInTogetherCards && !PlayerManager.Instance.Players[0].IsInIntro)
		{
			if (CurrentSocialGroup != 0L)
			{
				SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(CurrentSocialGroup, base.CharacterGUID);
			}
			CharacterManager.Instance.UnselectCharacter(base.CharacterGUID, base.PlayerIndex);
			DeleteButton.SetActive(value: false);
		}
	}

	public void OnHoverStart()
	{
		if (!IsOverflowIcon && !IsInTogetherCards && !PlayerManager.Instance.Players[0].IsInIntro)
		{
			DeleteButton.SetActive(value: true);
		}
	}

	public void OnHoverEnd()
	{
		if (!IsOverflowIcon && !IsInTogetherCards)
		{
			DeleteButton.SetActive(value: false);
		}
	}
}
