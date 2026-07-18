using UnityEngine;
using UnityEngine.UI;

public class UICharacterOutfitOptions : UIListItemBase
{
	public UICharacterOutfits UICharacterOutfits;

	public Image OutfitThumbnail;

	public GameObject SelectedImage;

	public TooltipOpenerSimple Tooltip;

	public ParaButtonAnimationSetActive DeleteButtonAnimation;

	public int Index { get; set; }

	public ulong OutfitGUID { get; set; }

	public void Init(ulong outfitGUID, string tooltipText, int index, bool isOn)
	{
		OutfitGUID = outfitGUID;
		SelectedImage.SetActive(isOn);
		if (!UICharacterOutfits.InCharacterCreator)
		{
			Tooltip.TextToShow = tooltipText;
		}
		Index = index - 1;
		if (UICharacterOutfits.ThumbnailReferences.ContainsKey(outfitGUID))
		{
			OutfitThumbnail.sprite = UICharacterOutfits.ThumbnailReferences[outfitGUID];
		}
		else
		{
			CharacterThumbnailManager.Instance.CreateRequest(UICharacterOutfits.CurrentCharacter.GUID, 0uL, 0uL, outfitGUID, OnThumbnailCreated, null, 0uL, 0uL, 0uL, writeOnDisk: false, null, 0uL, 0uL);
		}
		if (DeleteButtonAnimation != null)
		{
			DeleteButtonAnimation.Target.SetActive(UICharacterOutfits.InCharacterCreator);
		}
	}

	public void UpdateThumbnail()
	{
		CharacterThumbnailManager.Instance.CreateRequest(UICharacterOutfits.CurrentCharacter.GUID, 0uL, 0uL, OutfitGUID, OnThumbnailCreated, null, 0uL, 0uL, 0uL, writeOnDisk: false, null, 0uL, 0uL);
	}

	protected override void OnClick()
	{
		UICharacterOutfits.SelectedOutfit(OutfitGUID);
	}

	private void OnThumbnailCreated(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture)
	{
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.one * 0.5f);
		OutfitThumbnail.sprite = sprite;
		UICharacterOutfits.ThumbnailReferences[OutfitGUID] = sprite;
	}
}
