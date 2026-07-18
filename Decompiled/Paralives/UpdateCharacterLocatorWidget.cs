using Setting;
using UnityEngine;

public class UpdateCharacterLocatorWidget : ParaSystemBase
{
	public override void LateUpdate()
	{
		ulong gUID = Settings.Get<Widgets>().WidgetCharacterLocator.GUID;
		bool flag = false;
		CharacterBodyLocators characterBodyLocators = Settings.Get<CharacterBodyLocators>();
		int num = 1;
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsVisualLoaded || character.IsDummy || character.DoNotLoadVisual)
			{
				continue;
			}
			CharacterVisual characterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(character.GUID);
			if (PlayerManager.Instance.Players[0].State == GameStates.CharacterCreator)
			{
				characterVisual = CharacterManager.Instance.GetCharacterCreatorVisual(character.GUID);
			}
			if (characterVisual == null)
			{
				continue;
			}
			CharacterBodyLocator[] bodyLocators = characterBodyLocators.BodyLocators;
			foreach (CharacterBodyLocator characterBodyLocator in bodyLocators)
			{
				if ((!characterBodyLocators.ViewAllLocators && !characterBodyLocator.ViewThisLocator && !characterBodyLocators.ViewAllDeformatorLocator) || (characterBodyLocators.ViewAllDeformatorLocator && !characterBodyLocator.AppliesDeformation && !characterBodyLocators.ViewAllLocators))
				{
					continue;
				}
				flag = true;
				if (characterBodyLocator.BoneName != "" && characterBodyLocator.CharacterModel == character.Data.CurrentCharacterModelGUID && characterVisual.BoneTransformByName != null && characterVisual.BoneTransformByName.ContainsKey(characterBodyLocator.BoneName) && !(characterVisual.BoneTransformByName[characterBodyLocator.BoneName].Transform == null))
				{
					(Vector3, Quaternion) locatorPositionAndRotation = CharacterBodyLocatorManager.Instance.GetLocatorPositionAndRotation(characterVisual, characterBodyLocator);
					if (WidgetManager.Instance.GetWidgets(0, gUID) == null || WidgetManager.Instance.GetWidgets(0, gUID).Count < num)
					{
						WidgetVisual widgetVisual = WidgetManager.Instance.CreateWidget(0, gUID);
						WidgetVisualData widgetVisualData = Settings.Get<Widgets>().WidgetCharacterLocator.WidgetVisuals[0];
						Color color = (characterBodyLocator.OverrideWidgetColor ? characterBodyLocator.WidgetColor : widgetVisualData.Color);
						widgetVisual.Transform.localScale = widgetVisualData.Scale;
						widgetVisual.MeshFilter.mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
						widgetVisual.MeshRenderer.material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(color)
							.BuildNew();
					}
					WidgetManager.Instance.GetWidgets(0, gUID)[num - 1].Transform.position = locatorPositionAndRotation.Item1;
					WidgetManager.Instance.GetWidgets(0, gUID)[num - 1].Transform.rotation = locatorPositionAndRotation.Item2;
					num++;
				}
			}
		}
		if (!characterBodyLocators.ViewAllLocators && !flag)
		{
			WidgetManager.Instance.DestroyWidgets(0, gUID);
		}
	}
}
