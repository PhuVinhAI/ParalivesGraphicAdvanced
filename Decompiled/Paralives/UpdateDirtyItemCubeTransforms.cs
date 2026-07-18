using UnityEngine;

public class UpdateDirtyItemCubeTransforms : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemCubeTransform dirtyCubeTransform in ItemManager.Instance.DirtyCubeTransforms)
		{
			if (dirtyCubeTransform == null)
			{
				continue;
			}
			float num = ((dirtyCubeTransform.LocalScale.x == 0f) ? 1f : dirtyCubeTransform.LocalScale.x);
			float num2 = ((dirtyCubeTransform.LocalScale.y == 0f) ? 1f : dirtyCubeTransform.LocalScale.y);
			float num3 = ((dirtyCubeTransform.LocalScale.z == 0f) ? 1f : dirtyCubeTransform.LocalScale.z);
			ItemObjectRoot root = dirtyCubeTransform.Item.Root;
			if (root.IsFlipped)
			{
				bool flag = dirtyCubeTransform.Item.IsRoot();
				bool flipSpecificTransforms = root.FlipSpecificTransforms;
				bool isFlippable = dirtyCubeTransform.IsFlippable;
				if ((flag && (!flipSpecificTransforms || isFlippable)) || (!flag && flipSpecificTransforms && isFlippable))
				{
					if (root.ItemIsFlippable.x)
					{
						num *= -1f;
					}
					if (root.ItemIsFlippable.y)
					{
						num2 *= -1f;
					}
					if (root.ItemIsFlippable.z)
					{
						num3 *= -1f;
					}
				}
			}
			dirtyCubeTransform.transform.localScale = new Vector3(num, num2, num3);
			dirtyCubeTransform.transform.localPosition = CubeTransformService.GetAnchoredLocalPosition(dirtyCubeTransform.Item, dirtyCubeTransform);
			if (!dirtyCubeTransform.Item.IsRoot())
			{
				dirtyCubeTransform.transform.localEulerAngles = dirtyCubeTransform.LocalRotation;
			}
		}
		ItemManager.Instance.DirtyCubeTransforms.Clear();
	}
}
