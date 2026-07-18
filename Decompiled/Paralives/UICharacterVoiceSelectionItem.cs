using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterVoiceSelectionItem : UIListItemBase
{
	[Header("References")]
	public Image ImageIcon;

	public TooltipOpenerSimple Tooltip;

	public UICharacterCreator UICharacterCreator;

	private Actor _actor;

	public void Refresh(Actor actor)
	{
		if (actor != _actor)
		{
			_actor = actor;
			ImageIcon.sprite = AssetManager.Instance.GetSprite(actor.ActorIcon);
			Tooltip.TranslationKeyOfTextToShow = "VoiceActor_" + _actor.DisplayName;
		}
		Actor characterVoiceActorOrDefault = VoiceOverManager.Instance.GetCharacterVoiceActorOrDefault(AssetManager.Instance.GetCharacter(UICharacterCreator.PlayerOwner.Player.GetSelectedCharacterGUID()));
		base.IsOn = _actor.GUID == characterVoiceActorOrDefault.GUID;
	}

	protected override void OnClick()
	{
		base.OnClick();
		Settings.Get<VoiceOvers>().DemoVoiceOverContainer.Stop();
		AssetCharacter character = AssetManager.Instance.GetCharacter(UICharacterCreator.PlayerOwner.Player.GetSelectedCharacterGUID());
		character.Data.VoiceActor = _actor.GUID;
		character.IsSaveDirty = true;
		Settings.Get<VoiceOvers>().DemoVoiceOverContainer.Play(new AudioUserActionData
		{
			ActorIdentifier = _actor.ActorIdentifier
		});
	}
}
