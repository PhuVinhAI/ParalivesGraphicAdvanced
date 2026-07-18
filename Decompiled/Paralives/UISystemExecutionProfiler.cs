using System.Collections.Generic;
using UnityEngine;

public class UISystemExecutionProfiler : UIContainer
{
	[Header("References")]
	public UIDeveloperTools UIDeveloperTools;

	public UIList UIListSystemExecutionTime;

	private UILogsSortOrder _sortOrder;

	private float _lastRefreshTime;

	protected override void LateUpdate()
	{
		base.LateUpdate();
		SystemManager.Instance.CalculateSystemExecutionTimes = base.IsVisible;
		if (base.IsVisible && Time.unscaledTime - _lastRefreshTime > 1f)
		{
			_lastRefreshTime = Time.unscaledTime;
			UpdateSystemExecutionTimeList();
		}
	}

	private void UpdateSystemExecutionTimeList()
	{
		List<(string, float)> list = new List<(string, float)>();
		foreach (ParaSystemBase item in SystemManager.Instance.SystemsToUpdate)
		{
			list.Add((item.GetType().ToString(), SystemManager.Instance.GetExecutionTime(item.GetType())));
		}
		if (_sortOrder != UILogsSortOrder.ExecutionOrder)
		{
			list.Sort(((string, float) a, (string, float) b) => (_sortOrder == UILogsSortOrder.Alphabetical) ? a.Item1.CompareTo(b.Item1) : b.Item2.CompareTo(a.Item2));
		}
		int index = 0;
		foreach (var item2 in list)
		{
			UIListSystemExecutionTime.GetItemAtIndex<UISystemExecutionProfilerItem>(index++).Init(item2.Item1, SystemManager.Instance.GetFormattedExecutionTime(item2.Item2));
		}
		UIListSystemExecutionTime.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public override void Back()
	{
		Hide();
	}

	public void ChangedSortingMethod(int newMethod)
	{
		_sortOrder = (UILogsSortOrder)newMethod;
		UIListSystemExecutionTime.DeactivateAndPoolAllItems();
		_lastRefreshTime = 1f;
	}
}
