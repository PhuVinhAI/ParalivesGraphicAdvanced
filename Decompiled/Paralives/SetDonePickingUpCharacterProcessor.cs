using UnityEngine;

public class SetDonePickingUpCharacterProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(data.OtherCharacterGUID);
		if (character == null || character2 == null)
		{
			return _errorResult;
		}
		character2.Data.CarriedState = CharacterCarriedStates.Carrying;
		character2.Data.CarriedLocatorStateStartTime = Time.time;
		return _normalResult;
	}
}
