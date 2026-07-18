using UnityEngine;

namespace Setting;

public class CharacterCreatorAudio
{
	[Header("Misc")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCharacterCreatorEnter;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCreateCreatorRandomize;

	[Header("Outfit")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOutfitCategory;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOutfitSelect;

	[Header("Personality")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPersonalityPointAdd;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPersonalityPointRemove;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPersonalityTraitMenuOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPersonalityTraitSelect;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioPersonalityTraitCheckbox;

	[Header("Equipment")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioEquipHair;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioUnequipHair;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioEquipClothing;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioUnequipClothing;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioEquipAccessory;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioUnequipAccessory;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioEquipMakeup;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioUnequipMakeup;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioEquipGeneralItem;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioUnequipGeneralItem;

	[Header("Equipment customization")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioMatchHairToggleON;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioMatchHairToggleOFF;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOpenSecondaryItemMenu;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCloseSecondaryItemMenu;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioOpenVariantsItemMenu;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCloseVariantsItemMenu;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemAsymmetricOpen;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemAsymmetricLeft;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemAsymmetricRight;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemAsymmetricBoth;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioItemTagHover;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioRandomizeEquipment;

	[Header("Presets")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioActivatePreset;

	[Header("Character management")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCharacterPopup;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCharacterCreate;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDeletePara;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCharacterConfirm;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioCharacterCancelChanges;

	[Header("Deformation sliders")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioClickDownSlider;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDragClassicSlider;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDragFaceSlider;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDragBodySlider;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioReachSliderLimit;

	[Header("Swatches")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSwitchCharacterLiveMode;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSwitchCharacterCreator;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioHighlightZone;

	[Header("Highlight zones")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSelectHighlight;

	[Header("Tags and categories")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSelectItemTag;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSelectItemSubTag;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioSelectMainTag;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioHoverMainTag;

	[Header("Decals")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDecalOpenUI;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDecalCancel;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDecalConfirm;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDecalDrag;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDecalRotate;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDecalScale;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioDecalZoneSelect;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioFlipDecal;
}
