using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class CharacterCarrying : SettingBase
{
	[ClassGUID("GUID", "DisplayName", "")]
	public class ItemCarryCharacter
	{
		public ulong GUID;

		public string DisplayName;

		[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
		public ulong BuildModeCatalogTag;

		[SettingItemReference(typeof(Actions), "AllActions", true)]
		public ulong PickUpCharacterAction;

		[SettingItemReference(typeof(Actions), "AllActions", true)]
		public ulong DropCharacterAction;

		[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
		public ulong DefaultInteractionWhileUsing;
	}

	[ClassGUID("GUID", "DisplayName", "")]
	public class CharacterCarryingAnimation
	{
		public ulong GUID;

		public string DisplayName;

		public ContextRequirement[] ContextRequirements;

		[SettingItemReference(typeof(Animations), "AllAnimations", true)]
		[IgnoreGenerateSettingAPI]
		public ulong CarryCharacterAnimation;
	}

	[Header("Character Carrying")]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[IgnoreGenerateSettingAPI]
	public ulong PickupCharacter;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[IgnoreGenerateSettingAPI]
	public ulong DropCharacter;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[IgnoreGenerateSettingAPI]
	public ulong WaitForHoldingCharacterHasFinishedLocomotionAction;

	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	[IgnoreGenerateSettingAPI]
	public ulong DropCharacterInteraction;

	[IgnoreGenerateSettingAPI]
	public ItemCarryCharacter[] ItemCarryingCharacter;

	public CharacterCarryingAnimation[] CharacterCarryingAnimations;

	[SettingItemReference(typeof(Animations), "AllAnimations", true)]
	[IgnoreGenerateSettingAPI]
	public ulong CarriedCharacterAnimation;

	public float CarriedLocatorEasingDuration = 0.5f;

	public float CarriedLocatorDelayBeforeEasingDuration = 2f;

	[Header("Item Carrying")]
	[SettingItemReference(typeof(Animations), "AllAnimations", true)]
	[IgnoreGenerateSettingAPI]
	public ulong CarryingItemAnimation;

	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	[IgnoreGenerateSettingAPI]
	public ulong CarriedItemBodyLocatorGUID;

	[Header("Debug")]
	[IgnoreGenerateSettingAPI]
	[Dangerous(true, 0f)]
	public bool InvalidWatchdogEnabled;

	public ItemCarryCharacter GetItemCarryCharacterForItem(int itemInstanceId)
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceId);
		if (itemByInstanceID == null)
		{
			return null;
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemByInstanceID.CatalogueGUID);
		if (itemByGUID == null)
		{
			return null;
		}
		ItemCarryCharacter[] itemCarryingCharacter = ItemCarryingCharacter;
		foreach (ItemCarryCharacter itemCarryCharacter in itemCarryingCharacter)
		{
			if (itemByGUID.Tag.Contains(itemCarryCharacter.BuildModeCatalogTag))
			{
				return itemCarryCharacter;
			}
		}
		return null;
	}

	public CharacterCarryingAnimation GetCharacterCarryingAnimationForCarriedCharacter(ulong carrierCharacterGUID, ulong carriedCharacterGUID)
	{
		ContextData data = new ContextData
		{
			CharacterGUID = carrierCharacterGUID,
			OtherCharacterGUID = carriedCharacterGUID
		};
		CharacterCarryingAnimation[] characterCarryingAnimations = CharacterCarryingAnimations;
		foreach (CharacterCarryingAnimation characterCarryingAnimation in characterCarryingAnimations)
		{
			if (ContextEvaluationManager.Instance.Evaluate(characterCarryingAnimation.ContextRequirements, data))
			{
				return characterCarryingAnimation;
			}
		}
		return null;
	}
}
