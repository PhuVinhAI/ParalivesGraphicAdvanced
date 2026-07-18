using System;
using UnityEngine;

[Serializable]
public class ChangeShaderValueStateSubRule : ItemStateSubRule
{
	public string ValueNameToChange;

	[Tooltip("If true, it will use the custom value instead of the value of the state")]
	public bool UseCustomValue;

	[VisibilityBasedOnBoolField("UseCustomValue", true)]
	public float CustomValue;

	public override void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtiesLot = true)
	{
		if (targetObject == null)
		{
			return;
		}
		ItemObjectRoot componentInParent = targetObject.GetComponentInParent<ItemObjectRoot>();
		if (componentInParent == null)
		{
			return;
		}
		componentInParent.CanSetAlphaDirty = meetsRule;
		if (!meetsRule)
		{
			return;
		}
		Material material = targetObject.GetComponent<MeshRenderer>().material;
		if (!UseCustomValue)
		{
			material.SetFloat(ValueNameToChange, componentInParent.StateValues[stateGUID]);
		}
		else
		{
			material.SetFloat(ValueNameToChange, CustomValue);
		}
		foreach (ItemMeshReference child in componentInParent.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.AddUnique(child);
		}
	}
}
