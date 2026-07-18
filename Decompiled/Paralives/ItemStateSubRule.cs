using Setting;
using UnityEngine;

[ArrayItemNameBasedOnItemStateSubRule]
[ClassGUID("GUID", "DisplayName", "")]
public class ItemStateSubRule
{
	[AlwaysHidden]
	public ulong GUID;

	[ItemObjectInspector(false, null)]
	[Tooltip("Leaving it empty will take the root of the object as the target object")]
	public ulong TargetObject;

	[Tooltip("Enables the visitibilty of extra settings. Comparaison Threshold, default value = \"Equal\", State Event, default value = \"On Enter\", Value, default value = 1")]
	public bool ExtraSettings;

	[Header("State Settings")]
	public ComparaisonOperator ComparaisonThreshold = ComparaisonOperator.Equal;

	public ItemStateEvent StateEvent;

	public float Value = 1f;

	public bool Skinnable;

	[VisibilityBasedOnBoolField("Skinnable", true)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinTagGUID;

	public virtual void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtyLot = true)
	{
	}
}
