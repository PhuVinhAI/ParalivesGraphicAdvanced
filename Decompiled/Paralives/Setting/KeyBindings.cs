using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Setting;

[TranslatedLabel("Settings_KeyBindings_")]
public class KeyBindings : SettingBase
{
	public Action ActionResetToDefault;

	[Header("Camera")]
	[InputKeybinding("", false, 0)]
	public string MoveCamera;

	[InputKeybinding("MoveCamera", false, 1)]
	public string MoveCameraAlternate;

	[InputKeybinding("", false, 0)]
	public string Pivot;

	[InputKeybinding("", false, 0)]
	public string Zoom;

	[InputKeybinding("Zoom", false, 1)]
	public string ZoomAlternate;

	[Header("Time")]
	[InputKeybinding("", false, 0)]
	public string PauseTime;

	[InputKeybinding("", false, 0)]
	public string TimeSpeed0;

	[InputKeybinding("", false, 0)]
	public string TimeSpeed1;

	[InputKeybinding("", false, 0)]
	public string TimeSpeed2;

	[Header("General")]
	[InputKeybinding("", false, 0)]
	public string Undo;

	[InputKeybinding("", false, 0)]
	public string Redo;

	[InputKeybinding("", false, 0)]
	public string FloorUp;

	[InputKeybinding("", false, 0)]
	public string FloorDown;

	[InputKeybinding("", false, 0)]
	public string MoveWallVisibilityStateForwards;

	[InputKeybinding("", false, 0)]
	public string MoveWallVisibilityStateBackwards;

	[InputKeybinding("", false, 0)]
	public string QuickSave;

	[Header("Modes")]
	[InputKeybinding("", false, 0)]
	public string ToggleParaBuild;

	[InputKeybinding("", false, 0)]
	public string TownMap;

	[InputKeybinding("", false, 0)]
	public string PhotoMode;

	[Header("BuildMode")]
	[InputKeybinding("", false, 0)]
	public string BuildWall;

	[InputKeybinding("", false, 0)]
	public string SearchBuildModeCatalogue;

	[InputKeybinding("", false, 0)]
	public string PipetteMode;

	[InputKeybinding("", false, 0)]
	public string SledgehammerMode;

	[InputKeybinding("", false, 0)]
	public string LotMode;

	[InputKeybinding("", false, 0)]
	public string Catalog;

	[InputKeybinding("", false, 0)]
	public string Delete;

	[InputKeybinding("", false, 0)]
	public string ToggleGrid;

	[InputKeybinding("", false, 0)]
	public string SmallRotateItemLeft;

	[InputKeybinding("", false, 0)]
	public string SmallRotateItemRight;

	[InputKeybinding("", false, 0)]
	public string LargeRotateItem;

	[Header("LiveMode")]
	[InputKeybinding("", false, 0)]
	public string SelectAllCharactersInHousehold;

	[InputKeybinding("", false, 0)]
	public string CenterCameraOnCharacter;

	public override void Start()
	{
		ActionResetToDefault = delegate
		{
			UI.Get<UIPrompt>(0).ShowOkCancel("UIPrompt_ResetToDefault", "UIPrompt_ResetToDefaultWarning", delegate
			{
				ResetAllKeybindings();
			}, defaultIsOK: true, null, 0uL, 0uL);
		};
	}

	public void ResetAllKeybindings()
	{
		foreach (InputAction action in PlayerManager.Instance.HybridPlayer1.GetComponent<PlayerInput>().actions)
		{
			action.RemoveAllBindingOverrides();
			KeyRebindingManager.DeleteAdHocCompositeBindings(action);
		}
		FieldInfo[] fields = GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.FieldType != typeof(string))
			{
				continue;
			}
			string text = (string)fieldInfo.GetValue(this);
			if (text != null && text.Length > 0)
			{
				object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(InputKeybindingAttribute), inherit: true);
				if (customAttributes != null && customAttributes.Length != 0)
				{
					fieldInfo.SetValue(this, "Reset");
				}
			}
		}
	}

	public override void OnCompiled()
	{
		LoadAndApplyKeyRebindings();
	}

	private void LoadAndApplyKeyRebindings()
	{
		InputActionAsset actions = PlayerManager.Instance.HybridPlayer1.GetComponent<PlayerInput>().actions;
		foreach (InputAction item in actions)
		{
			item.RemoveAllBindingOverrides();
			KeyRebindingManager.DeleteAdHocCompositeBindings(item);
		}
		FieldInfo[] fields = GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.FieldType != typeof(string))
			{
				continue;
			}
			string text = (string)fieldInfo.GetValue(this);
			if (text == null || text.Length <= 0)
			{
				continue;
			}
			object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(InputKeybindingAttribute), inherit: true);
			if (customAttributes == null || customAttributes.Length == 0)
			{
				continue;
			}
			InputKeybindingAttribute inputKeybindingAttribute = (InputKeybindingAttribute)customAttributes[0];
			string actionNameOrId = ((inputKeybindingAttribute.ActionName != null && inputKeybindingAttribute.ActionName.Length > 0) ? inputKeybindingAttribute.ActionName : fieldInfo.Name);
			InputAction inputAction = actions[actionNameOrId];
			int bindingIndex = KeyRebindingManager.GetBindingIndex(inputAction, inputKeybindingAttribute.IsGamepadBinding, inputKeybindingAttribute.BindingIndex);
			InputBinding inputBinding = inputAction.bindings[bindingIndex];
			bool flag = text.Contains("\t");
			if (inputBinding.isComposite && flag)
			{
				string[] array = text.Split('\t');
				int num = 0;
				for (int j = bindingIndex + 1; j < inputAction.bindings.Count; j++)
				{
					if (num >= array.Length)
					{
						break;
					}
					if (!inputAction.bindings[j].isPartOfComposite)
					{
						break;
					}
					inputAction.ApplyBindingOverride(j, array[num++]);
				}
			}
			else if (!inputBinding.isComposite && !flag)
			{
				KeyRebindingManager.DeleteAdHocCompositeBindings(inputAction);
				inputAction.ApplyBindingOverride(bindingIndex, text);
			}
			else if (!inputBinding.isComposite && flag)
			{
				KeyRebindingManager.DeleteAdHocCompositeBindings(inputAction);
				string[] array2 = text.Split('\t');
				inputAction.ApplyBindingOverride(bindingIndex, "");
				if (array2.Length == 2)
				{
					inputAction.AddCompositeBinding("OneModifier").With("binding", array2[1]).With("modifier", array2[0]);
				}
				else if (array2.Length == 3)
				{
					inputAction.AddCompositeBinding("TwoModifiers").With("binding", array2[2]).With("modifier1", array2[0])
						.With("modifier2", array2[1]);
				}
			}
		}
	}
}
