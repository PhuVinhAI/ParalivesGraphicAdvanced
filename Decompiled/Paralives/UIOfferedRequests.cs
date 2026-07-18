using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIOfferedRequests : UIWindow
{
	[Header("References")]
	public UIList RequestList;

	public GameObject HasRequests;

	public GameObject HasNoRequests;

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
		bool flag = false;
		foreach (var currentRequest in GoalsManager.Instance.CurrentRequests)
		{
			if (!charactersInCurrentHousehold.Contains(currentRequest.requester))
			{
				flag = true;
			}
		}
		HasRequests.SetActive(flag);
		HasNoRequests.SetActive(!flag);
		if (!flag)
		{
			return;
		}
		int index = 0;
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		foreach (var currentRequest2 in GoalsManager.Instance.CurrentRequests)
		{
			if (!charactersInCurrentHousehold.Contains(currentRequest2.requester))
			{
				RequestList.GetOrReplaceItemAtIndex<UIGoalItem>(index++).InitOfferedRequest(currentRequest2.request, currentRequest2.requester, character);
			}
		}
		RequestList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		RefreshLayout();
	}

	public void RefreshLayout()
	{
		RectTransform[] componentsInChildren = GetComponentsInChildren<RectTransform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i]);
		}
	}

	public override void Back()
	{
		Hide();
	}
}
