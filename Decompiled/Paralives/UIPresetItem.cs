using System.Linq;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPresetItem : UIListItemBase
{
	[Header("References")]
	public Image ImagePresetIcon;

	public Image ImageBorder;

	public TextMeshProUGUI LabelName;

	public TooltipOpenerSimple TooltipOpenerSimple;

	public GameObject FromWorkshop;

	[Header("Colors")]
	public Color ColorIsEquipped;

	public Color ColorIsNotEquipped;

	private bool _iconSet;

	public PresetItem Preset { get; set; }

	public int PlayerOwnerIndex { get; set; }

	public HybridPlayer PlayerOwner => PlayerManager.Instance.GetHybridPlayer(PlayerOwnerIndex);

	private AssetCharacterVisual AssetCharacterVisual => AssetCharacter.Visual;

	private AssetCharacter AssetCharacter
	{
		get
		{
			ulong selectedCharacterGUID = PlayerOwner.Player.GetSelectedCharacterGUID();
			return AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		}
	}

	public void Init(PresetItem preset, ulong currentCharacterID)
	{
		_iconSet = false;
		Preset = preset;
		LabelName.text = Preset.DisplayName;
		FromWorkshop.SetActive(preset.CustomModGUID > 1 && SteamworksService.GetAssetWorkshopStatus(ModManager.Instance.GetAssetModByGUID(preset.CustomModGUID)) == SteamworksService.ModWorkshopStatus.WorkshopSubscribed);
		TooltipOpenerSimple.enabled = false;
		RefreshItemVisual();
	}

	private void Update()
	{
		RefreshItemVisual();
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		if (Input.GetKey(KeyCode.LeftControl))
		{
			RegenerateThumbnail();
			return;
		}
		Settings.Get<Audio>().CharacterCreator.AudioActivatePreset.Play();
		PresetManager.Instance.ApplyPresetItem(Preset, AssetCharacter, PlayerOwnerIndex);
	}

	private void RegenerateThumbnail()
	{
		CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(Preset.CharacterCreatorTag);
		Color[] overrideGlobalColors = new Color[0];
		ulong overrideGlobalColorTag = 0uL;
		if (tagByGUID != null && tagByGUID.ColorThumbnailWithSkinTone && Preset.SwatchToApply != 0L)
		{
			overrideGlobalColorTag = ((tagByGUID.GlobalColorReferenceOverride == 0L) ? tagByGUID.GUID : tagByGUID.GlobalColorReferenceOverride);
			Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(Preset.SwatchToApply);
			if (swatchByGUID != null)
			{
				overrideGlobalColors = swatchByGUID.GetColors();
			}
		}
		CharacterThumbnailManager.Instance.CreateRequest(0uL, 0uL, Preset.GUID, 0uL, OnThumbnailCreated, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, overrideGlobalColorTag, overrideGlobalColors);
	}

	private void OnThumbnailCreated(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture)
	{
		_iconSet = false;
	}

	private void RefreshItemVisual()
	{
		bool flag = AssetCharacter.GetCurrentCharacterModel().SavedPresetActivation.Where((PresetActivation x) => x.PresetGUID == Preset.GUID).Any();
		ImageBorder.color = (flag ? ColorIsEquipped : ColorIsNotEquipped);
		if (!_iconSet)
		{
			_iconSet = true;
			if (Preset.ThumbnailGUID != 0L)
			{
				ImagePresetIcon.sprite = AssetManager.Instance.GetSprite(Preset.ThumbnailGUID);
			}
			else
			{
				Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetPresetThumbnailPath(Preset.GUID));
				if (thumbnailAtPath != null)
				{
					ImagePresetIcon.sprite = thumbnailAtPath;
				}
				else
				{
					ImagePresetIcon.sprite = null;
					RegenerateThumbnail();
				}
			}
		}
		ImagePresetIcon.gameObject.SetActive(ImagePresetIcon.sprite != null);
		LabelName.gameObject.SetActive(ImagePresetIcon.sprite == null);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(Preset.GUID, base.OnF12SearchCompleted);
	}
}
