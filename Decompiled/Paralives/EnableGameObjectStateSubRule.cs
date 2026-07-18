using System;
using UnityEngine;

[Serializable]
public class EnableGameObjectStateSubRule : ItemStateSubRule
{
	public bool DoNotRefreshPathfinding;

	public override void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtiesLot = true)
	{
		if (!(targetObject == null) && targetObject.activeInHierarchy != meetsRule)
		{
			targetObject.SetActive(meetsRule);
		}
	}
}
