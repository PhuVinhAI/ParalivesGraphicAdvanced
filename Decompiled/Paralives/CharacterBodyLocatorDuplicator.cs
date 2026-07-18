using Setting;

public class CharacterBodyLocatorDuplicator
{
	public static void Duplicate(CharacterBodyLocator item)
	{
		int num = Settings.Get<CharacterBodyLocators>().BodyLocators.Length;
		Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.CharacterModel != 0L)
		{
			Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetCharacterModel(item.CharacterModel);
		}
		if (item.BoneName != null)
		{
			Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetBoneName(item.BoneName);
		}
		_ = item.PositionOffset;
		Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetPositionOffset(item.PositionOffset);
		_ = item.RotationOffset;
		Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetRotationOffset(item.RotationOffset);
		if (item.IsSelfLocator)
		{
			Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetIsSelfLocator(item.IsSelfLocator);
		}
		if (item.UsesDeformations)
		{
			Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetUsesDeformations(item.UsesDeformations);
		}
		_ = item.UVCoordinates;
		Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetUVCoordinates(item.UVCoordinates);
		if (item.AppliesDeformation)
		{
			Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetAppliesDeformation(item.AppliesDeformation);
		}
		if (item.ViewThisLocator)
		{
			Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetViewThisLocator(item.ViewThisLocator);
		}
		if (item.OverrideWidgetColor)
		{
			Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetOverrideWidgetColor(item.OverrideWidgetColor);
		}
		_ = item.WidgetColor;
		Settings.CharacterBodyLocatorsSetterAPI.BodyLocators_GetArrayElement(num, newGUID).SetWidgetColor(item.WidgetColor);
	}
}
