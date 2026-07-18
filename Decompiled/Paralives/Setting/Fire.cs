using UnityEngine;

namespace Setting;

public class Fire : SettingBase
{
	public float RadiusOfSpread;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong FireItemGUID;

	[Header("Characters")]
	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public ulong OnFireStatus;

	[SettingItemReference(typeof(Needs), "AllNeeds", true)]
	public ulong GetAwayFromFireNeed;

	[Minutes(false)]
	public float CharacterTimeForSpreadInMinutes;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong CharacterRequirement;

	[Header("Items")]
	[Tooltip("Maximum amount items that can be set on fire per lot")]
	public int MaximumNumberOfItemsOnFire;

	public int MaximumFiresOnItems;

	[Tooltip("Maximum amount of fires objects that spawn on the ground at a time")]
	public int MaximumFireObjects;

	[Minutes(false)]
	public float ItemTimeForSpreadInMinutes;

	[Minutes(false)]
	public float TimeToBurnInMinutes;

	[AssetInspector(AssetType.Texture)]
	public ulong BurntOverlayTexture;

	[Tooltip("These item state will not get reseted when the item is burnt")]
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public UlongAndGuid[] StatesToResetOnBurn;

	[Header("Fire Placement on Items")]
	public float AreaInSquareMetersPerFireOnItem;

	[Tooltip("The minimum distance in percentage which the fire can spawn from the center to the circumference of the objet")]
	public float MinimumPositionFromCenter;

	[Tooltip("The maximum distance in percentage which the fire can spawn from the center to the circumference of the objet")]
	public float MaximumPositionFromCenter;

	public float MinimumFireSize;

	public float MaximumFireSize;

	[Tooltip("The area which an item has to be in order to be affected by the resize of the fire, smaller items will resize using its size")]
	public float ItemAreaSquaredToResizeFire;

	[Tooltip("The minimum size of a fire for smaller items")]
	public float MinimumFireSizeForSmallItems;
}
