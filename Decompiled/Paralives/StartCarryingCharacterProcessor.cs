using UnityEngine;

public class StartCarryingCharacterProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(data.OtherCharacterGUID);
		if (character == null || character2 == null)
		{
			return _errorResult;
		}
		Logger<OutcomeManager>.GetLogger()?.LogOutcome(outcome, data, character.Data.FullName + " is now carrying " + character2.Data.FullName, "Process", 4465, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs");
		character.Data.CarryingCharacterGUID = data.OtherCharacterGUID;
		character2.Data.CarriedByCharacterGUID = data.CharacterGUID;
		character2.Data.CarriedState = CharacterCarriedStates.Picking_DelayBeforeEasingToLocator;
		character2.Data.CarriedLocatorStateStartTime = Time.time;
		return _normalResult;
	}
}
