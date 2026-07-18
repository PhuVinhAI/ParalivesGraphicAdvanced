using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterLifeStageSelectionItem : UIListItemBase
{
	[Header("References")]
	public Image ImageIcon;

	public TooltipOpenerSimple Tooltip;

	private bool _isGreyedOut;

	private UICharacterCreator _uiCharacterCreator;

	private LifeStage _lifeStage;

	public void Refresh(LifeStage lifeStage, UICharacterCreator uiCharacterCreator, bool isGrayedOut = false)
	{
		_uiCharacterCreator = uiCharacterCreator;
		_isGreyedOut = isGrayedOut;
		if (_isGreyedOut)
		{
			ImageIcon.color = Color.red;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(_uiCharacterCreator.PlayerOwner.Player.GetSelectedCharacterGUID());
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
		if (lifeStage != _lifeStage)
		{
			_lifeStage = lifeStage;
			ImageIcon.sprite = AssetManager.Instance.GetSprite(lifeStage.Icon);
		}
		Tooltip.TextToShow = TranslationManager.Get("LifeStage_" + _lifeStage.DisplayName, PersonalityManager.Instance.GetGenderFromPronouns(character));
		base.IsOn = _lifeStage == currentLifeStageOfCharacter;
	}

	protected override void OnClick()
	{
		if (!_isGreyedOut)
		{
			base.OnClick();
			AssetCharacter character = AssetManager.Instance.GetCharacter(_uiCharacterCreator.PlayerOwner.Player.GetSelectedCharacterGUID());
			UndoRedoManager.Instance.AddAction(new SetLifestageAction
			{
				Character = character,
				PreviousAge = character.Data.Age,
				NewAge = _lifeStage.StartAge
			}, _uiCharacterCreator.PlayerOwnerIndex);
			character.Data.Age = _lifeStage.StartAge;
			character.IsSaveDirty = true;
			CharacterManager.Instance.RefreshCharacterLifestage(character);
			PersonalityManager.Instance.RefreshLifestagePersonality(character);
			RelationshipManager.Instance.CleanRelationshipLabelsForLifestage(character);
			_uiCharacterCreator.UpdateUI(character);
			_uiCharacterCreator.UpdateUILifeStageChange();
		}
	}
}
