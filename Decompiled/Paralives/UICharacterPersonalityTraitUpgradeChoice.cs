using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterPersonalityTraitUpgradeChoice : UIListItemBase
{
	[Header("References")]
	public Image TraitIcon;

	public TranslatedText NameLabel;

	public TranslatedText DescriptionLabel;

	private PersonalityTrait _traitToEvolve;

	private PersonalityTrait _evolution;

	private AssetCharacter _character;

	private UICharacterPersonalityTraitUpgrade _ui;

	public void Init(UICharacterPersonalityTraitUpgrade ui, PersonalityTrait traitToEvolve, PersonalityTrait evolution, AssetCharacter character)
	{
		_ui = ui;
		_traitToEvolve = traitToEvolve;
		_evolution = evolution;
		_character = character;
		TraitIcon.sprite = AssetManager.Instance.GetSprite(evolution.Icon);
		NameLabel.Key = "Trait_" + evolution.DisplayName;
		DescriptionLabel.Key = TranslationManager.GetKeyOfTranslationItemByGUID(evolution.Description);
		DescriptionLabel.SetBaseParameters(evolution.DescriptionParameters);
	}

	protected override void OnClick()
	{
		PersonalityManager.Instance.AddEvolutionTraitToCharacter(_character, _traitToEvolve.GUID, _evolution.GUID);
		_character.Data.PersonalityLevel++;
		_character.IsSaveDirty = true;
		Settings.Get<Audio>().LiveMode.AudioPersonalityUpgradePicked.Play();
		_ui.Hide();
	}
}
