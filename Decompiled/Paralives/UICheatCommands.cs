using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UICheatCommands : UIContainer
{
	private class StoredCheatOutput
	{
		public string Text;

		public Texture2D Texture;

		public CheatCommandTextStyle TextStyle;

		public StoredCheatOutput(string text, Texture2D texture, CheatCommandTextStyle textStyle)
		{
			Text = text;
			Texture = texture;
			TextStyle = textStyle;
		}
	}

	private enum CurrentDisplayingCommands
	{
		CommandOutputs,
		Suggestions,
		Parameters
	}

	[Header("References")]
	public UIDeveloperTools UIDeveloperTools;

	public TMP_InputField InputCommand;

	public UIList UIListCommands;

	public ScrollRect ScrollRect;

	public ContentSizeFitter ContentSizeFitter;

	public TextMeshProUGUI LabelScheduledCheatResults;

	public RawImage ImageScheduledCheatResults;

	private int _commandID;

	private readonly List<string> _lastCommands = new List<string>();

	private int _lastCommandIndex = -1;

	private string _sheduledCommand = string.Empty;

	private int _lastScheduledCommandID;

	private float _lastTimeScheduledCommandLaunched;

	private int _selectedSuggestionIndex = -1;

	private string _selectedSuggestion = "";

	private CurrentDisplayingCommands _currentlyDisplaying;

	private readonly List<StoredCheatOutput> _storedCheatsOutput = new List<StoredCheatOutput>();

	public bool HasScheduledCommand => _sheduledCommand.Length > 0;

	private void Awake()
	{
		LabelScheduledCheatResults.gameObject.SetActive(value: false);
		ImageScheduledCheatResults.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (!base.IsVisible || EventSystem.current.currentSelectedGameObject != InputCommand.gameObject)
		{
			return;
		}
		if (_lastCommands.Count > 0)
		{
			int num = 0;
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				num++;
			}
			else if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				num--;
			}
			if (num != 0)
			{
				_lastCommandIndex = Mathf.Clamp(_lastCommandIndex + num, 0, _lastCommands.Count - 1);
				InputCommand.text = _lastCommands[_lastCommandIndex];
				InputCommand.Select();
				InputCommand.ActivateInputField();
				InputCommand.caretPosition = InputCommand.text.Length;
			}
		}
		if (Input.GetKeyDown(KeyCode.Tab))
		{
			_selectedSuggestionIndex++;
			if (_currentlyDisplaying != CurrentDisplayingCommands.Suggestions)
			{
				StoreCurrentOutput();
				_currentlyDisplaying = CurrentDisplayingCommands.Suggestions;
				_lastCommandIndex = -1;
			}
			UpdateSuggestion();
			InputCommand.Select();
		}
		if (Input.GetKeyDown(KeyCode.Space) && _selectedSuggestionIndex != -1 && _selectedSuggestion != "")
		{
			InputCommand.text = _selectedSuggestion + " ";
			InputCommand.Select();
			InputCommand.ActivateInputField();
			InputCommand.caretPosition = InputCommand.text.Length;
			_selectedSuggestionIndex = -1;
			_selectedSuggestion = "";
		}
	}

	public void UpdateScheduledCheatLabel()
	{
		LabelScheduledCheatResults.gameObject.SetActive(HasScheduledCommand);
		if (HasScheduledCommand && Time.unscaledTime - _lastTimeScheduledCommandLaunched > Settings.Get<Cheats>().ScheduledCheatsTimeInterval)
		{
			LabelScheduledCheatResults.text = "";
			ImageScheduledCheatResults.gameObject.SetActive(value: false);
			SendCheatCommandEvent(++_commandID, _sheduledCommand, isScheduledCommand: true);
			_lastTimeScheduledCommandLaunched = Time.unscaledTime;
		}
	}

	protected override void InternalOnShowOneFrameLater()
	{
		base.InternalOnShowOneFrameLater();
		SelectInputField();
	}

	private void OnEnable()
	{
		StartCoroutine(SelectInputFieldCoroutine());
	}

	private IEnumerator SelectInputFieldCoroutine()
	{
		yield return null;
		SelectInputField();
	}

	private void SelectInputField()
	{
		if (InputCommand.gameObject.activeInHierarchy)
		{
			InputCommand.Select();
			InputCommand.ActivateInputField();
			InputCommand.caretPosition = ((InputCommand != null && InputCommand.text != null) ? InputCommand.text.Length : 0);
		}
	}

	public void OnValidateInput()
	{
		string text = InputCommand.text.Trim();
		if (!(text == ""))
		{
			if (_selectedSuggestionIndex != -1 && _selectedSuggestion != "")
			{
				text = _selectedSuggestion;
				_selectedSuggestion = "";
				_selectedSuggestionIndex = -1;
			}
			if (InputManager.ControlOrCommand && !text.ToLower().CustomStartsWith("schedule "))
			{
				text = "schedule " + text;
			}
			int commandID = ++_commandID;
			SendCheatCommandEvent(commandID, text);
			_lastCommandIndex = -1;
			if (_lastCommands.Count == 0 || text != _lastCommands[0])
			{
				_lastCommands.Insert(0, text);
			}
			InputCommand.text = "";
			InputCommand.Select();
			InputCommand.ActivateInputField();
			InputCommand.caretPosition = InputCommand.text.Length;
			_currentlyDisplaying = CurrentDisplayingCommands.CommandOutputs;
			OnNewValue();
			AddText(commandID, text, CheatCommandTextStyle.InputCommand);
			StartCoroutine(ScrollToBottom());
		}
	}

	public void OnNewValue()
	{
		string text = InputCommand.text;
		if (text == "" || text.Contains(" ") || _lastCommandIndex != -1)
		{
			bool flag = true;
			if (text.Contains(" "))
			{
				flag = false;
				string[] array = text.Split(' ');
				string text2 = array[0].ToUpper();
				int num = array.Length - 2;
				if (typeof(ProcessCheatCommandEvent).GetMethod(text2) != null && num >= 0)
				{
					string text3 = "ParameterDescription_" + text2 + num;
					string text4 = TranslationManager.Get(text3);
					if (text4 == text3)
					{
						flag = true;
					}
					else
					{
						if (_currentlyDisplaying == CurrentDisplayingCommands.CommandOutputs)
						{
							StoreCurrentOutput();
						}
						flag = false;
						UIListCommands.DeactivateAndPoolAllItems();
						AddText(-1, text4, CheatCommandTextStyle.Parameter);
					}
				}
			}
			if (!flag && _currentlyDisplaying != CurrentDisplayingCommands.Parameters)
			{
				_currentlyDisplaying = CurrentDisplayingCommands.Parameters;
			}
			if (!(_currentlyDisplaying != CurrentDisplayingCommands.CommandOutputs && flag))
			{
				return;
			}
			UIListCommands.DeactivateAndPoolAllItems();
			foreach (StoredCheatOutput item in _storedCheatsOutput)
			{
				if (item.Texture != null)
				{
					AddImage(-1, item.Texture);
				}
				else
				{
					AddText(-1, item.Text, item.TextStyle, false);
				}
			}
			_currentlyDisplaying = CurrentDisplayingCommands.CommandOutputs;
			return;
		}
		if (_currentlyDisplaying != CurrentDisplayingCommands.Suggestions)
		{
			if (_currentlyDisplaying == CurrentDisplayingCommands.CommandOutputs)
			{
				StoreCurrentOutput();
			}
			_currentlyDisplaying = CurrentDisplayingCommands.Suggestions;
		}
		_selectedSuggestionIndex = -1;
		_selectedSuggestion = "";
		UpdateSuggestion();
	}

	private void StoreCurrentOutput()
	{
		_storedCheatsOutput.Clear();
		foreach (UIListItemBase currentItem in UIListCommands.CurrentItems)
		{
			if (currentItem.GetType() == typeof(UICheatCommandsImageItem))
			{
				UICheatCommandsImageItem uICheatCommandsImageItem = (UICheatCommandsImageItem)currentItem;
				_storedCheatsOutput.Add(new StoredCheatOutput(null, (Texture2D)uICheatCommandsImageItem.Image.mainTexture, CheatCommandTextStyle.Default));
			}
			else if (currentItem.GetType() == typeof(UICheatCommandsTextItem))
			{
				UICheatCommandsTextItem uICheatCommandsTextItem = (UICheatCommandsTextItem)currentItem;
				_storedCheatsOutput.Add(new StoredCheatOutput(uICheatCommandsTextItem.Text, null, uICheatCommandsTextItem.Style));
			}
		}
	}

	private void UpdateSuggestion()
	{
		string text = InputCommand.text;
		UIListCommands.DeactivateAndPoolAllItems();
		List<string> list = new List<string>();
		MethodInfo[] methods = typeof(ProcessCheatCommandEvent).GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.Name == methodInfo.Name.ToUpper())
			{
				list.Add(methodInfo.Name);
			}
		}
		CheatCommandAlias[] aliases = Settings.Get<Cheats>().Aliases;
		foreach (CheatCommandAlias cheatCommandAlias in aliases)
		{
			list.Add(cheatCommandAlias.Alias.ToUpper());
		}
		List<(string, int)> list2 = new List<(string, int)>();
		text = text.ToUpper();
		foreach (string item in list)
		{
			if (item.Contains(text))
			{
				if (item.CustomStartsWith(text))
				{
					list2.Add((item, 2));
				}
				else
				{
					list2.Add((item, 1));
				}
			}
		}
		list2.Sort(((string, int) x, (string, int) y) => x.Item2.CompareTo(y.Item2));
		if (_selectedSuggestionIndex == list2.Count)
		{
			_selectedSuggestionIndex = 0;
		}
		int num = list2.Count - 1;
		foreach (var item2 in list2)
		{
			if (_selectedSuggestionIndex == num)
			{
				AddText(-1, item2.Item1, CheatCommandTextStyle.SelectedSuggestion);
				(_selectedSuggestion, _) = item2;
			}
			else
			{
				AddText(-1, item2.Item1, CheatCommandTextStyle.Suggestion);
			}
			num--;
		}
	}

	public void SendCheatCommand(string command)
	{
		SendCheatCommandEvent(++_commandID, command);
	}

	private void SendCheatCommandEvent(int commandID, string command, bool isScheduledCommand = false)
	{
		if (isScheduledCommand)
		{
			_lastScheduledCommandID = commandID;
		}
		SystemManager.Instance.RegisterMessage(new MessageProcessCheatCommand
		{
			Command = command,
			CommandID = commandID,
			PlayerIndex = UIDeveloperTools.PlayerOwnerIndex
		});
	}

	public void AddText(int commandID, string text, CheatCommandTextStyle style, bool? overrideAnimation = null)
	{
		if (commandID == _lastScheduledCommandID && style != CheatCommandTextStyle.InputCommand)
		{
			LabelScheduledCheatResults.text += text;
			return;
		}
		UIListCommands.CreateItem<UICheatCommandsTextItem>().Init(this, text, style, overrideAnimation);
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine(ScrollToBottom());
		}
	}

	public void AddImage(int commandID, Texture2D texture)
	{
		if (commandID == _lastScheduledCommandID)
		{
			texture.filterMode = FilterMode.Point;
			if (!ImageScheduledCheatResults.gameObject.activeInHierarchy)
			{
				ImageScheduledCheatResults.gameObject.SetActive(value: true);
			}
			ImageScheduledCheatResults.texture = texture;
		}
		else
		{
			UIListCommands.CreateItem<UICheatCommandsImageItem>().Init(this, texture);
		}
	}

	public void ClearAll()
	{
		UIListCommands.DeactivateAndPoolAllItems();
		_lastCommands.Clear();
		_lastCommandIndex = -1;
		SetScheduledCommand("");
	}

	public void SetScheduledCommand(string command)
	{
		_sheduledCommand = command;
	}

	private IEnumerator ScrollToBottom()
	{
		yield return new WaitForEndOfFrame();
		ContentSizeFitter.SetLayoutVertical();
		ScrollRect.verticalNormalizedPosition = 0f;
	}

	protected override void OnHidden()
	{
		base.OnHidden();
		InputCommand.text = "";
	}

	private void OnDisable()
	{
		InputCommand.text = "";
	}
}
