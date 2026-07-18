using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyRebindingManager
{
	private static Dictionary<int, KeyRebindingManagerPlayerData> KeyRebindingManagerDataByPlayer = new Dictionary<int, KeyRebindingManagerPlayerData>();

	public static void StartKeyRebinding(int playerIndex, string ActionName, bool isGamepad, int bindingIndexer, Action<KeyRebindingManagerPlayerData> callback)
	{
		InputAction inputAction = PlayerManager.Instance.GetHybridPlayer(playerIndex).PlayerInput.actions[ActionName];
		if (inputAction == null)
		{
			Debug.LogError("Could not find action " + ActionName + ".");
			return;
		}
		int bindingIndex = GetBindingIndex(inputAction, isGamepad, bindingIndexer);
		if (bindingIndex == -1)
		{
			return;
		}
		bool isComposite = inputAction.bindings[bindingIndex].isComposite;
		KeyRebindingManagerPlayerData keyRebindingManagerPlayerData = new KeyRebindingManagerPlayerData
		{
			PlayerIndex = playerIndex,
			Action = inputAction,
			BindingIndex = bindingIndex,
			IsCompositeBinding = isComposite,
			IsGamepad = isGamepad,
			Callback = callback
		};
		KeyRebindingManagerDataByPlayer[playerIndex] = keyRebindingManagerPlayerData;
		if (isComposite)
		{
			int num = bindingIndex + 1;
			if (num < inputAction.bindings.Count && inputAction.bindings[num].isPartOfComposite)
			{
				keyRebindingManagerPlayerData.BindingIndex = num;
				keyRebindingManagerPlayerData.AllCompositeParts = true;
				PerformInteractiveRebind(keyRebindingManagerPlayerData);
			}
		}
		else
		{
			PerformInteractiveRebind(keyRebindingManagerPlayerData);
		}
	}

	private static void PerformInteractiveRebind(KeyRebindingManagerPlayerData data)
	{
		data.Action.Disable();
		data.RebindOperation?.Cancel();
		data.RebindOperation = data.Action.PerformInteractiveRebinding(data.BindingIndex).OnCancel(delegate
		{
			Done();
		}).OnComplete(delegate
		{
			if (!data.IsCompositeBinding)
			{
				bool flag = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand);
				bool flag2 = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
				bool flag3 = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
				DeleteAdHocCompositeBindings(data.Action);
				if (flag || flag2 || flag3)
				{
					data.SimpleToCompositeRebinding = new List<string>();
					if (flag)
					{
						data.SimpleToCompositeRebinding.Add("<Keyboard>/ctrl");
					}
					if (flag2)
					{
						data.SimpleToCompositeRebinding.Add("<Keyboard>/shift");
					}
					if (flag3)
					{
						data.SimpleToCompositeRebinding.Add("<Keyboard>/alt");
					}
					string overridePath = data.Action.bindings[data.BindingIndex].overridePath;
					data.SimpleToCompositeRebinding.Add(overridePath);
					data.Action.ApplyBindingOverride(data.BindingIndex, "");
					if (data.SimpleToCompositeRebinding.Count == 2)
					{
						data.Action.AddCompositeBinding("OneModifier").With("binding", overridePath).With("modifier", data.SimpleToCompositeRebinding[0]);
					}
					else if (data.SimpleToCompositeRebinding.Count >= 3)
					{
						data.Action.AddCompositeBinding("TwoModifiers").With("binding", overridePath).With("modifier1", data.SimpleToCompositeRebinding[0])
							.With("modifier2", data.SimpleToCompositeRebinding[1]);
					}
				}
			}
			Done();
			if (data.AllCompositeParts)
			{
				int num = data.BindingIndex + 1;
				if (num < data.Action.bindings.Count && data.Action.bindings[num].isPartOfComposite)
				{
					data.AllCompositeParts = true;
					data.BindingIndex = num;
					PerformInteractiveRebind(data);
				}
			}
		});
		string text = null;
		if (data.Action.bindings[data.BindingIndex].isPartOfComposite)
		{
			text = TranslationManager.Get("UIPrompt_KeyRebinding_Binding", data.Action.GetBindingDisplayString(data.BindingIndex, out var _, out var _));
		}
		string message = ((!string.IsNullOrEmpty(data.RebindOperation.expectedControlType)) ? "UIPrompt_KeyRebinding_WaitingForXInput" : "UIPrompt_KeyRebinding_WaitingForInput");
		UIPrompt uIPrompt = UI.Get<UIPrompt>(data.PlayerIndex);
		string title = "UIPrompt_KeyRebinding_Title";
		uIPrompt.Show(title, message, new UIPromptData
		{
			ButtonText = "UIPrompt_Cancel",
			IsDefaultSelected = true,
			CallbackAction = delegate
			{
				data.RebindOperation.Cancel();
			}
		});
		uIPrompt.AddMessageParameters(new string[2]
		{
			text,
			data.RebindOperation.expectedControlType
		});
		uIPrompt.ActionOnClickOut = delegate
		{
			data.RebindOperation.Cancel();
		};
		uIPrompt.CanHideWithEscapeButton = false;
		data.RebindOperation.WithCancelingThrough("<Keyboard>/escape");
		data.RebindOperation.WithControlsExcluding("<Mouse>/leftButton");
		data.RebindOperation.WithControlsExcluding("<Mouse>/press");
		if (!data.IsCompositeBinding)
		{
			data.RebindOperation.WithControlsExcluding("<Keyboard>/leftCtrl");
			data.RebindOperation.WithControlsExcluding("<Keyboard>/rightCtrl");
			data.RebindOperation.WithControlsExcluding("<Keyboard>/ctrl");
			data.RebindOperation.WithControlsExcluding("<Keyboard>/leftShift");
			data.RebindOperation.WithControlsExcluding("<Keyboard>/rightShift");
			data.RebindOperation.WithControlsExcluding("<Keyboard>/shift");
			data.RebindOperation.WithControlsExcluding("<Keyboard>/leftAlt");
			data.RebindOperation.WithControlsExcluding("<Keyboard>/rightAlt");
			data.RebindOperation.WithControlsExcluding("<Keyboard>/alt");
			data.RebindOperation.WithControlsExcluding("<Keyboard>/anyKey");
		}
		data.RebindOperation.Start();
		void Done()
		{
			data.RebindOperation?.Dispose();
			data.RebindOperation = null;
			data.Action.Enable();
			data.Callback?.Invoke(data);
			UI.Get<UIPrompt>(data.PlayerIndex).Hide();
		}
	}

	public static int GetBindingIndex(InputAction action, bool isGamepad, int bindingIndexer, bool showError = true)
	{
		int num = 0;
		int num2 = -1;
		string text = (isGamepad ? "Gamepad" : "Keyboard");
		for (int i = 0; i < action.bindings.Count; i++)
		{
			InputBinding inputBinding = action.bindings[i];
			if ((!inputBinding.isPartOfComposite || !(inputBinding.path != "OneModifier") || !(inputBinding.path != "TwoModifiers")) && ((inputBinding.isComposite ? action.bindings[i + 1].groups : inputBinding.groups) == text || inputBinding.path == "OneModifier" || inputBinding.path == "TwoModifiers"))
			{
				if (num == bindingIndexer)
				{
					num2 = i;
					break;
				}
				num++;
			}
		}
		if (num2 == -1 && showError)
		{
			Debug.LogError($"There is no {text} action binding at index {bindingIndexer} for the action {action.name}.");
		}
		return num2;
	}

	public static void DeleteAdHocCompositeBindings(InputAction action)
	{
		foreach (InputBinding binding in action.bindings)
		{
			if (binding.isComposite)
			{
				string name = binding.name;
				if (name == "OneModifier")
				{
					action.ChangeCompositeBinding("OneModifier").Erase();
					break;
				}
				if (name == "TwoModifiers")
				{
					action.ChangeCompositeBinding("TwoModifiers").Erase();
					break;
				}
			}
		}
	}
}
