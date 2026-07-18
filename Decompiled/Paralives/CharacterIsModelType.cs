using Setting;

public class CharacterIsModelType : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		return character.Data.CurrentCharacterModelGUID == requirement.ModelType;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(requirement.ModelType);
		if (modelByGUID == null)
		{
			return "Character is model type [null]";
		}
		return "Character is model type " + modelByGUID.DisplayName;
	}
}
