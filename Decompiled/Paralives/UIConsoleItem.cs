using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIConsoleItem : UIListItemBase
{
	[Header("References")]
	public TextMeshProUGUI LabelLog;

	public Image ImageIconLogType;

	public TooltipOpenerSimple TooltipOpenerSimple;

	public GameObject CollapseCount;

	public TextMeshProUGUI LabelCollapseCount;

	public GameObject ButtonSendReport;

	[Header("Style based on log type")]
	public Sprite SpriteLog;

	public Color ColorLog;

	public Sprite SpriteWarning;

	public Color ColorWarning;

	public Sprite SpriteException;

	public Color ColorException;

	private UIConsole _uiConsole;

	private ConsoleLogItemData _consoleLogItemData;

	private ulong _lastID;

	private int _lastCollapseCount;

	public void Init(UIConsole uiConsole, ConsoleLogItemData consoleLogItemData)
	{
		ButtonSendReport.SetActive(Application.isEditor);
		_uiConsole = uiConsole;
		_consoleLogItemData = consoleLogItemData;
		if (_consoleLogItemData.ID != _lastID || _lastCollapseCount != _consoleLogItemData.CollapsedCount)
		{
			_lastID = _consoleLogItemData.ID;
			LabelLog.text = "[" + _consoleLogItemData.RealLifeTimeOfDay.ToString("hh\\:mm\\:ss") + "] " + _consoleLogItemData.Log;
			ImageIconLogType.sprite = ((_consoleLogItemData.Type == LogType.Log) ? SpriteLog : ((_consoleLogItemData.Type == LogType.Warning) ? SpriteWarning : SpriteException));
			ImageIconLogType.color = ((_consoleLogItemData.Type == LogType.Log) ? ColorLog : ((_consoleLogItemData.Type == LogType.Warning) ? ColorWarning : ColorException));
			TooltipOpenerSimple.TextToShow = _consoleLogItemData.LogAndStrackTrace;
		}
		int num = ((!uiConsole.Collapse) ? 1 : _consoleLogItemData.CollapsedCount);
		CollapseCount.SetActive(_uiConsole.Collapse);
		if (_uiConsole.Collapse && _lastCollapseCount != num)
		{
			LabelCollapseCount.text = num.ToString();
		}
		_lastCollapseCount = num;
	}

	public void OnButtonSendInFeedbackReportClicked()
	{
		_uiConsole.UIDeveloperTools.Hide();
		UIFeedbackReport uIFeedbackReport = UI.Get<UIFeedbackReport>(_uiConsole.UIDeveloperTools.PlayerOwnerIndex);
		uIFeedbackReport.Show();
		uIFeedbackReport.AttachLogStackTrace(_consoleLogItemData.LogAndStrackTrace);
	}

	public void OnButtonCopyToClipboardClicked()
	{
		TextEditor textEditor = new TextEditor();
		textEditor.text = _consoleLogItemData.LogAndStrackTrace;
		textEditor.SelectAll();
		textEditor.Copy();
		UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGameSaved, TranslationManager.Get("UIPrompt_CopiedToClipboard"));
	}
}
