using UnityEngine;

public class UpdateDirtyItemEnabledBySize : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemCubeTransform dirtySize in ItemManager.Instance.DirtySizes)
		{
			if (dirtySize == null)
			{
				continue;
			}
			ItemEnabledBySize component = dirtySize.GetComponent<ItemEnabledBySize>();
			if (component != null)
			{
				ItemObjectRoot root = component.Item.Root;
				if (root == null)
				{
					break;
				}
				Vector3 size = root.CubeTransform.Size;
				bool active = ValidateSizeAxis(component.HasThresholds.x, size.x, component.ThresholdSizeMin.x, component.ThresholdSizeMax.x) && ValidateSizeAxis(component.HasThresholds.y, size.y, component.ThresholdSizeMin.y, component.ThresholdSizeMax.y) && ValidateSizeAxis(component.HasThresholds.z, size.z, component.ThresholdSizeMin.z, component.ThresholdSizeMax.z);
				dirtySize.gameObject.SetActive(active);
			}
		}
	}

	private bool ValidateSizeAxis(bool usesAxis, float currentValue, float min, float max)
	{
		if (!usesAxis)
		{
			return true;
		}
		if (currentValue >= min)
		{
			return currentValue <= max;
		}
		return false;
	}
}
