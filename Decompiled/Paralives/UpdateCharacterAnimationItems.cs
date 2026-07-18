using Setting;
using UnityEngine;

public class UpdateCharacterAnimationItems : ParaSystemBase
{
	public override void LateUpdate()
	{
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.IsVisualLoaded)
			{
				continue;
			}
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID);
			if (loadedCharacterVisual == null)
			{
				continue;
			}
			foreach (AnimationItem animationItem2 in ItemManager.Instance.GetAnimationItems(assetCharacter.GUID))
			{
				UpdateItemPosition(assetCharacter, loadedCharacterVisual, animationItem2);
			}
			if (assetCharacter.Data.CarriedItemInstanceID >= 0)
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacter.Data.CarriedItemInstanceID);
				if (itemByInstanceID != null)
				{
					AnimationItem animationItem = new AnimationItem
					{
						ItemObject = itemByInstanceID.gameObject,
						BodyLocatorGUID = Settings.Get<CharacterCarrying>().CarriedItemBodyLocatorGUID,
						OffsetTowardCharacterRotation = Vector3.zero,
						RotationOffset = Vector3.zero
					};
					UpdateItemPosition(assetCharacter, loadedCharacterVisual, animationItem);
				}
			}
		}
	}

	private static void UpdateItemPosition(AssetCharacter characterAsset, CharacterVisual visual, AnimationItem animationItem)
	{
		CharacterBodyLocator locatorByGUID = Settings.Get<CharacterBodyLocators>().GetLocatorByGUID(animationItem.BodyLocatorGUID);
		(Vector3, Quaternion) locatorPositionAndRotation = CharacterBodyLocatorManager.Instance.GetLocatorPositionAndRotation(visual, locatorByGUID);
		Transform transform = animationItem.ItemObject.transform;
		animationItem.ItemObject.GetComponent<ItemCubeTransform>().LocalPosition = locatorPositionAndRotation.Item1;
		transform.position = CubeTransformService.GetAnchoredLocalPosition(animationItem.ItemObject.GetComponent<ItemObject>(), animationItem.ItemObject.GetComponent<ItemCubeTransform>());
		transform.position += characterAsset.Data.Rotation * animationItem.OffsetTowardCharacterRotation;
		transform.rotation = locatorPositionAndRotation.Item2 * Quaternion.Euler(animationItem.RotationOffset);
		if (animationItem.ItemObject.GetComponent<ItemObjectRoot>().IsScaledToCharacterHeight)
		{
			transform.localScale = visual.CharacterAnimator.RigRoot.transform.localScale;
		}
	}
}
