using Setting;

public class StartAudioContainerBasedOnSkinProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		AssetCharacterDataInteraction interaction = data.Interaction;
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(interaction.SkinGUID);
		if (skinByGUID == null)
		{
			return _errorResult;
		}
		ulong audioToPlay = skinByGUID.GetProperty(outcome.AudioContainerSkinTag).AudioToPlay;
		interaction.AudioToStopIfInteractionEnds.Add(audioToPlay);
		audioToPlay.PlayAt(character.Data.Position, new AudioUserActionData
		{
			ActorIdentifier = VoiceOverManager.Instance.GetCharacterVoiceActorOrDefault(character).ActorIdentifier
		}, null, character.GUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.AudioContainerSkinTag == 0L)
		{
			return "Start audio container based on skin tag [...]";
		}
		SkinPropertyTag skinPropertyTagByGUID = Settings.Get<Skins>().GetSkinPropertyTagByGUID(outcome.AudioContainerSkinTag);
		if (skinPropertyTagByGUID == null)
		{
			return "Start audio container based on skin tag [null]";
		}
		return "Start audio container based on skin tag " + skinPropertyTagByGUID.DisplayName;
	}
}
