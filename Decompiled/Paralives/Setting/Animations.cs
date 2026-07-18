using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
[InspectorComponentHeader(true, "https://paralives.wiki.gg/wiki/Creating_Animation_Assets_Using_Blender")]
public class Animations : SettingBase
{
	[GenerateDuplicationAPI("")]
	public AnimationUnit[] AllAnimations;

	[IgnoreGenerateSettingAPI]
	public AnimationMaskSlot[] AnimationMaskSlots;

	[IgnoreGenerateSettingAPI]
	public AnimationSkinTag[] AnimationSkinTags;

	[IgnoreGenerateSettingAPI]
	public AnimationLocomotion[] AnimationLocomotions;

	[IgnoreGenerateSettingAPI]
	public AnimationMaskingGroup[] AnimationMaskingGroups;

	[SettingItemReference(typeof(AnimationProceduralConstraints), "AllConstraintGroups", true)]
	[IgnoreGenerateSettingAPI]
	public ulong LookAtConstraintGroup;

	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	[IgnoreGenerateSettingAPI]
	public ulong LookAtDefaultItemLocator;

	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	[IgnoreGenerateSettingAPI]
	public ulong LookAtDefaultBodyLocator;

	[IgnoreGenerateSettingAPI]
	public float LookAtPasserbyAngle;

	[IgnoreGenerateSettingAPI]
	public float LookAtMaxDistance;

	[IgnoreGenerateSettingAPI]
	public float LookAtMaxTime;

	[IgnoreGenerateSettingAPI]
	public float LookAtCooldownTime;

	[IgnoreGenerateSettingAPI]
	public float LookAtLerpDuration;

	[Header("Debug")]
	public bool DrawLocatorRange = true;

	public AnimationUnit GetAnimationByGUID(ulong GUID)
	{
		AnimationUnit[] allAnimations = AllAnimations;
		foreach (AnimationUnit animationUnit in allAnimations)
		{
			if (animationUnit.GUID == GUID)
			{
				return animationUnit;
			}
		}
		return null;
	}

	public AnimationMaskSlot GetAnimationMaskSlotByGUID(ulong GUID)
	{
		AnimationMaskSlot[] animationMaskSlots = AnimationMaskSlots;
		foreach (AnimationMaskSlot animationMaskSlot in animationMaskSlots)
		{
			if (animationMaskSlot.GUID == GUID)
			{
				return animationMaskSlot;
			}
		}
		return null;
	}

	public AnimationLocomotion GetAnimationLocomotionDataByGUID(ulong GUID)
	{
		AnimationLocomotion[] animationLocomotions = AnimationLocomotions;
		foreach (AnimationLocomotion animationLocomotion in animationLocomotions)
		{
			if (animationLocomotion.GUID == GUID)
			{
				return animationLocomotion;
			}
		}
		return null;
	}

	public AnimationMaskingGroup GetAnimationMaskingGroupByGUID(ulong GUID)
	{
		AnimationMaskingGroup[] animationMaskingGroups = AnimationMaskingGroups;
		foreach (AnimationMaskingGroup animationMaskingGroup in animationMaskingGroups)
		{
			if (animationMaskingGroup.GUID == GUID)
			{
				return animationMaskingGroup;
			}
		}
		return null;
	}

	public AnimationUnit GetChildAnimationUnit(ulong rootGUID, ulong targetGUID)
	{
		AnimationUnit animationByGUID = GetAnimationByGUID(rootGUID);
		if (animationByGUID == null)
		{
			return null;
		}
		if (targetGUID == rootGUID)
		{
			return animationByGUID;
		}
		AnimationUnit result = null;
		FindChild(animationByGUID);
		return result;
		void FindChild(AnimationUnit unit)
		{
			if (result == null && unit.Container != null && (unit.Type == AnimationUnitType.PlayMultipleInSequence || unit.Type == AnimationUnitType.PlayOneAtRandom || unit.Type == AnimationUnitType.PlayMultipleSimultaneously || unit.Type == AnimationUnitType.PlayBasedOnCondition))
			{
				AnimationUnit[] container = unit.Container;
				foreach (AnimationUnit animationUnit in container)
				{
					if (animationUnit.GUID == targetGUID)
					{
						result = animationUnit;
					}
					else
					{
						FindChild(animationUnit);
					}
				}
			}
		}
	}

	public override void Start()
	{
		SetCallbacks();
	}

	public override void UpdateWhenDirty()
	{
		SetCallbacks();
	}

	private void SetCallbacks()
	{
		AnimationUnit[] allAnimations = AllAnimations;
		foreach (AnimationUnit animationUnit in allAnimations)
		{
			animationUnit.ActionPlayOnSelectedCharacter = delegate
			{
				TestTheRootAnimationContainerOnCharacter(AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID()), animationUnit);
			};
			animationUnit.ActionPlayOnHouseholdCharacters = delegate
			{
				foreach (AssetCharacter character in CharacterManager.Instance.Characters)
				{
					TestTheRootAnimationContainerOnCharacter(character, animationUnit);
				}
			};
			animationUnit.ActionDuplicate = delegate
			{
				AnimationUnitDuplicator.Duplicate(animationUnit);
				UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
			};
			NavigateChildren(animationUnit);
		}
		static void NavigateChildren(AnimationUnit currentAnimationUnit)
		{
			if (currentAnimationUnit.Type != AnimationUnitType.PlaySingle && currentAnimationUnit.Container != null)
			{
				AnimationUnit[] container = currentAnimationUnit.Container;
				foreach (AnimationUnit animationUnitInContainer in container)
				{
					animationUnitInContainer.ActionPlayOnSelectedCharacter = delegate
					{
						TestASingleAnimation(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID(), animationUnitInContainer);
					};
					animationUnitInContainer.ActionPlayOnHouseholdCharacters = delegate
					{
						foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
						{
							TestASingleAnimation(character2.GUID, animationUnitInContainer);
						}
					};
					NavigateChildren(animationUnitInContainer);
				}
			}
		}
		static void TestASingleAnimation(ulong characterGUID, AnimationUnit animationUnit2)
		{
			if (animationUnit2.Type == AnimationUnitType.PlaySingle)
			{
				CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(characterGUID);
				if (loadedCharacterVisual != null)
				{
					loadedCharacterVisual.CharacterAnimator.PlayAnimation(animationUnit2.AnimationAsset);
				}
			}
			else
			{
				UI.Get<UIPrompt>().ShowErrorOk("UIPrompt_SingleAnimationTestLimitation", null, 0uL);
			}
		}
		static void TestTheRootAnimationContainerOnCharacter(AssetCharacter characterAsset, AnimationUnit animationUnit2)
		{
			if (characterAsset.IsVisualLoaded)
			{
				CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(characterAsset.GUID);
				if (!(loadedCharacterVisual == null) && !(loadedCharacterVisual.CharacterAnimator == null))
				{
					characterAsset.Data.AnimationContainerNotTiedToAnAction = new AnimationContainerPlayingData
					{
						RootAnimationUnitGUID = animationUnit2.GUID,
						IsFromControlPanel = true
					};
				}
			}
		}
	}
}
