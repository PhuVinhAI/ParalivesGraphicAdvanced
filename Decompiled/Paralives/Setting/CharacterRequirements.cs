namespace Setting;

[GenerateSettingAPI]
public class CharacterRequirements : SettingBase
{
	public CharacterRequirement[] AllCharacterRequirements;

	public CharacterRequirement GetCharacterRequirementByGUID(ulong characterRequirementGUID)
	{
		CharacterRequirement[] allCharacterRequirements = AllCharacterRequirements;
		foreach (CharacterRequirement characterRequirement in allCharacterRequirements)
		{
			if (characterRequirement.GUID == characterRequirementGUID)
			{
				return characterRequirement;
			}
		}
		return null;
	}

	private void RefreshRequirementEvaluators()
	{
		if (AllCharacterRequirements == null)
		{
			return;
		}
		CharacterRequirement[] allCharacterRequirements = AllCharacterRequirements;
		foreach (CharacterRequirement characterRequirement in allCharacterRequirements)
		{
			if (characterRequirement.ContextRequirements != null)
			{
				ContextRequirement[] contextRequirements = characterRequirement.ContextRequirements;
				foreach (ContextRequirement contextRequirement in contextRequirements)
				{
					contextRequirement.Evaluator = ContextEvaluationManager.Instance.GetEvaluator(contextRequirement);
				}
			}
		}
	}

	public override void Start()
	{
		RefreshRequirementEvaluators();
	}

	public override void UpdateWhenDirty()
	{
		RefreshRequirementEvaluators();
	}
}
