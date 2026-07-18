using UnityEngine;

public class UpdateDirtyItemFlips : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemObjectRoot dirtyFlip in ItemManager.Instance.DirtyFlips)
		{
			if (!dirtyFlip.FlipSpecificTransforms)
			{
				Vector3 localScale = dirtyFlip.transform.localScale;
				Vector3 vector = new Vector3(1f, 1f, 1f);
				if (dirtyFlip.IsFlipped)
				{
					if (dirtyFlip.ItemIsFlippable.x)
					{
						vector.x = -1f;
					}
					if (dirtyFlip.ItemIsFlippable.y)
					{
						vector.y = -1f;
					}
					if (dirtyFlip.ItemIsFlippable.z)
					{
						vector.z = -1f;
					}
				}
				dirtyFlip.transform.localScale = new Vector3(Mathf.Abs(localScale.x) * vector.x, Mathf.Abs(localScale.y) * vector.y, Mathf.Abs(localScale.z) * vector.z);
				continue;
			}
			foreach (ItemCubeTransform child in dirtyFlip.GetChildren<ItemCubeTransform>())
			{
				ItemManager.Instance.DirtyCubeTransforms.Add(child);
			}
		}
		ItemManager.Instance.DirtyFlips.Clear();
	}
}
