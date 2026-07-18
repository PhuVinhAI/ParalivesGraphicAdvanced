using UnityEngine;

public class UIGoalOfferedLine : UIListItemBase
{
	[Header("References")]
	public CharacterThumbnail Thumbnail;

	public TranslatedText Description;

	public TooltipOpenerSimple ThumbnailTooltip;

	public CharacterThumbnail SelectedCharacterThumbnail;

	public void RefreshOfferedLine(ulong requesterGUID, string translationKeyDescription)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(requesterGUID);
		if (characterByGUID != null)
		{
			Thumbnail.InitCharacter(characterByGUID);
			Description.Key = translationKeyDescription;
			ThumbnailTooltip.SetTranslationParameters(characterByGUID.Data.FullName);
			SelectedCharacterThumbnail.InitCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID());
		}
	}
}
