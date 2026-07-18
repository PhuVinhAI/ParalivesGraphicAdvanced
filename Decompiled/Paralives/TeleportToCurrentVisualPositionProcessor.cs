using Setting;
using UnityEngine;

public class TeleportToCurrentVisualPositionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(data.CharacterGUID);
		if (loadedCharacterVisual == null)
		{
			return _errorResult;
		}
		CharacterBodyLocators characterBodyLocators = Settings.Get<CharacterBodyLocators>();
		CharacterBodyLocator locatorByGUID = characterBodyLocators.GetLocatorByGUID(characterBodyLocators.LocatorRoot);
		if (locatorByGUID == null)
		{
			return _errorResult;
		}
		CharacterBodyLocator locatorByGUID2 = characterBodyLocators.GetLocatorByGUID(characterBodyLocators.LocatorHips);
		if (locatorByGUID2 == null)
		{
			return _errorResult;
		}
		Vector3 item = CharacterBodyLocatorManager.Instance.GetLocatorPositionAndRotation(loadedCharacterVisual, locatorByGUID).Item1;
		Vector3 item2 = CharacterBodyLocatorManager.Instance.GetLocatorPositionAndRotation(loadedCharacterVisual, locatorByGUID2).Item1;
		float num = item2.y - item.y;
		character.Data.Position = new Vector3(item2.x, item2.y - num, item2.z);
		return _normalResult;
	}
}
