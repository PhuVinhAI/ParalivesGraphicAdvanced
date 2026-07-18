using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIConsole : UIContainer
{
	[Header("References")]
	public UIDeveloperTools UIDeveloperTools;

	public UIList UIList;

	public ParaToggle ToggleCollapse;

	public ParaToggle ToggleLogs;

	public TextMeshProUGUI LabelLogCount;

	public ParaToggle ToggleWarnings;

	public TextMeshProUGUI LabelWarningCount;

	public ParaToggle ToggleExceptions;

	public TextMeshProUGUI LabelExceptionCount;

	public RectTransform[] RectTransformLayoutToRebuildWhenLogCountChanged;

	private int _lastLogCount = -1;

	public bool Collapse { get; private set; }

	public bool ShowLogs { get; private set; } = true;

	public bool ShowWarnings { get; private set; } = true;

	public bool ShowExceptions { get; private set; } = true;

	private void Awake()
	{
		Collapse = PlayerPrefs.GetInt("UIConsole_Collapse", 0) >= 1;
		ShowLogs = PlayerPrefs.GetInt("UIConsole_ShowLogs", 1) >= 1;
		ShowWarnings = PlayerPrefs.GetInt("UIConsole_ShowWarnings", 1) >= 1;
		ShowExceptions = PlayerPrefs.GetInt("UIConsole_ShowExceptions", 1) >= 1;
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			ToggleCollapse.IsOn = Collapse;
			UpdateConsoleItemList();
			UpdateLogCountLabels();
		}
	}

	private void UpdateConsoleItemList()
	{
		int index = 0;
		foreach (ConsoleLogItemData item in Collapse ? ConsoleManager.Instance.CollapsedLogs : ConsoleManager.Instance.Logs)
		{
			if ((item.Type == LogType.Log) ? ShowLogs : ((item.Type == LogType.Warning) ? ShowWarnings : ShowExceptions))
			{
				UIList.GetItemAtIndex<UIConsoleItem>(index++).Init(this, item);
			}
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	private void UpdateLogCountLabels()
	{
		ToggleLogs.IsOn = ShowLogs;
		ToggleWarnings.IsOn = ShowWarnings;
		ToggleExceptions.IsOn = ShowExceptions;
		if (ConsoleManager.Instance.Logs.Count == _lastLogCount)
		{
			return;
		}
		_lastLogCount = ConsoleManager.Instance.Logs.Count;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (ConsoleLogItemData log in ConsoleManager.Instance.Logs)
		{
			if (log.Type == LogType.Log)
			{
				num++;
			}
			else if (log.Type == LogType.Warning)
			{
				num2++;
			}
			else
			{
				num3++;
			}
		}
		LabelLogCount.text = num.ToString();
		LabelWarningCount.text = num2.ToString();
		LabelExceptionCount.text = num3.ToString();
		RectTransform[] rectTransformLayoutToRebuildWhenLogCountChanged = RectTransformLayoutToRebuildWhenLogCountChanged;
		for (int i = 0; i < rectTransformLayoutToRebuildWhenLogCountChanged.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransformLayoutToRebuildWhenLogCountChanged[i]);
		}
	}

	public void OnButtonClearClicked()
	{
		ConsoleManager.Instance.Logs.Clear();
		ConsoleManager.Instance.CollapsedLogs.Clear();
	}

	public void OnButtonCollapseClicked()
	{
		Collapse = !Collapse;
		PlayerPrefs.SetInt("UIConsole_Collapse", Collapse ? 1 : 0);
	}

	public void OnButtonShowLogsClicked()
	{
		ShowLogs = !ShowLogs;
		PlayerPrefs.SetInt("UIConsole_ShowLogs", ShowLogs ? 1 : 0);
	}

	public void OnButtonShowWarningsClicked()
	{
		ShowWarnings = !ShowWarnings;
		PlayerPrefs.SetInt("UIConsole_ShowWarnings", ShowWarnings ? 1 : 0);
	}

	public void OnButtonShowExceptionsClicked()
	{
		ShowExceptions = !ShowExceptions;
		PlayerPrefs.SetInt("UIConsole_ShowExceptions", ShowExceptions ? 1 : 0);
	}
}
