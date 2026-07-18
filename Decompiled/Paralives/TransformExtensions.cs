using UnityEngine;

public static class TransformExtensions
{
	public static Transform FindGrandChild(this Transform subject, string name)
	{
		Transform transform = subject.Find(name);
		if (transform == null)
		{
			foreach (Transform item in subject)
			{
				transform = item.FindGrandChild(name);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return transform;
	}

	public static int GetChildCountRecursively(this Transform parent)
	{
		int num = parent.childCount;
		for (int i = 0; i < parent.childCount; i++)
		{
			num += parent.GetChild(i).GetChildCountRecursively();
		}
		return num;
	}
}
