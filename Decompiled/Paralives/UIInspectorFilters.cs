using UnityEngine;

public class UIInspectorFilters : UIWindow
{
	[Header("References")]
	public UIInspector UIInspector;

	private UIInspector _inspectorToFilter;

	public void Show(UIInspector inspectorToFilter, InspectorFilterTypes[] inspectedFitlerTypes)
	{
		_inspectorToFilter = inspectorToFilter;
		InspectorFilterTypes inspectorFilterTypes = InspectorFilterTypes.None;
		foreach (InspectorFilterTypes inspectorFilterTypes2 in inspectedFitlerTypes)
		{
			inspectorFilterTypes |= inspectorFilterTypes2;
		}
		InspectorFilterManager.Instance.InspectorFilters.AppliedFilters = inspectorFilterTypes;
		Show();
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		UIInspector.CreateOrUpdateComponentVisualFromObject(InspectorFilterManager.Instance.InspectorFilters);
		if (UIInspector.ActionUserChangedAField == null)
		{
			UIInspector.ActionUserChangedAField = delegate
			{
				_inspectorToFilter.SetLayoutDirty();
				InspectorFilterManager.Instance.Save();
			};
		}
	}

	public override void Back()
	{
		Hide();
	}
}
