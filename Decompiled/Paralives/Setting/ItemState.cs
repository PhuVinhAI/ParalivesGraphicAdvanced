using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemState
{
	public ulong GUID;

	[TranslatedText("ItemState_", "")]
	public string DisplayName;

	[Tooltip("If true, this will be injected to the memories of characters interacting with items with this state")]
	public bool InjectToMemories;

	public ContextRequirement[] OverrideStateRequirements;

	[Header("Used for item prices")]
	public bool AffectsItemPrices;

	[VisibilityBasedOnBoolField("AffectsItemPrices", true)]
	public ComparaisonOperator ComparaisonThreshold = ComparaisonOperator.Equal;

	[VisibilityBasedOnBoolField("AffectsItemPrices", true)]
	public float Value = 1f;

	[VisibilityBasedOnBoolField("AffectsItemPrices", true)]
	public int PriceModifier;

	[VisibilityBasedOnBoolField("AffectsItemPrices", true)]
	public float PriceMultiplier = 1f;
}
