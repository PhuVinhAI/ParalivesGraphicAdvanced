using UnityEngine;

public class ParaToggleGroup : MonoBehaviour
{
	private ParaToggle[] _paraToggles;

	private bool _isParaTogglesSet;

	private int _lastChildCount;

	private void Update()
	{
		if (!_isParaTogglesSet || base.transform.childCount != _lastChildCount)
		{
			_isParaTogglesSet = true;
			_lastChildCount = base.transform.childCount;
			_paraToggles = GetComponentsInChildren<ParaToggle>();
		}
		ParaToggle paraToggle = null;
		int num = 0;
		ParaToggle[] paraToggles = _paraToggles;
		foreach (ParaToggle paraToggle2 in paraToggles)
		{
			if (paraToggle2.IsOn)
			{
				if (paraToggle == null || paraToggle2.IsOnStartTime > paraToggle.IsOnStartTime)
				{
					paraToggle = paraToggle2;
				}
				num++;
			}
		}
		if (num <= 1)
		{
			return;
		}
		paraToggles = _paraToggles;
		foreach (ParaToggle paraToggle3 in paraToggles)
		{
			if (paraToggle3.IsOn && paraToggle3 != paraToggle)
			{
				paraToggle3.SetIsOnNoCallback(value: false);
			}
		}
	}

	public void Clear()
	{
		_paraToggles = null;
		_isParaTogglesSet = false;
	}
}
