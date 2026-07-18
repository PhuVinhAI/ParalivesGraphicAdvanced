using UnityEngine;
using UnityEngine.InputSystem;

public class UIFieldKeyBinding : UIField
{
	private GameObject _imageWarningDuplicateBinding;

	private string _lastValue;

	public string ActionName { get; set; }

	public bool IsGamepad { get; set; }

	public int BindingIndex { get; set; }

	public InputAction Action => PlayerManager.Instance.GetHybridPlayer(base.ComponentVisual.UIInspector.PlayerOwnerIndex).PlayerInput.actions[ActionName];

	public override void SetValue(object fieldObject)
	{
		int siblingIndex = UIFieldGameObject.transform.GetSiblingIndex();
		int childCount = UIFieldGameObject.transform.parent.childCount;
		if (Time.frameCount % childCount == siblingIndex)
		{
			RefreshIsDuplicateBindingWarningVisible();
		}
		string text = (string)fieldObject;
		if (text != _lastValue)
		{
			_lastValue = text;
			if (text == "Reset")
			{
				SetFieldValue("");
				RefreshCurrentKeyBindingName();
				RefreshIsResetButtonVisible();
			}
		}
	}

	public override void Init()
	{
		RefreshCurrentKeyBindingName();
		RefreshIsResetButtonVisible();
		_imageWarningDuplicateBinding = UIFieldGameObject.transform.FindGrandChild("ImageWarningDuplicateBinding").gameObject;
		_imageWarningDuplicateBinding.SetActive(value: false);
	}

	public override void OnActionButtonClicked()
	{
		KeyRebindingManager.StartKeyRebinding(base.ComponentVisual.UIInspector.PlayerOwnerIndex, ActionName, IsGamepad, BindingIndex, OnRebindingOperationEnded);
	}

	private void OnRebindingOperationEnded(KeyRebindingManagerPlayerData data)
	{
		InputAction action = Action;
		int bindingIndex = KeyRebindingManager.GetBindingIndex(action, IsGamepad, BindingIndex);
		InputBinding inputBinding = action.bindings[bindingIndex];
		string text = "";
		if (inputBinding.isComposite)
		{
			for (int i = bindingIndex + 1; i < action.bindings.Count && action.bindings[i].isPartOfComposite; i++)
			{
				if (text.Length > 0)
				{
					text += "\t";
				}
				text += action.bindings[i].effectivePath;
			}
		}
		else if (data.SimpleToCompositeRebinding != null)
		{
			for (int j = 0; j < data.SimpleToCompositeRebinding.Count; j++)
			{
				if (j > 0)
				{
					text += "\t";
				}
				text += data.SimpleToCompositeRebinding[j];
			}
		}
		else
		{
			text = action.bindings[bindingIndex].effectivePath;
		}
		SetFieldValue(text);
		RefreshCurrentKeyBindingName();
		RefreshIsResetButtonVisible();
	}

	public override void OnButtonPressedAtIndex(int index)
	{
		if (index == 0)
		{
			ResetToDefault();
		}
	}

	public void ResetToDefault()
	{
		InputAction action = Action;
		int bindingIndex = KeyRebindingManager.GetBindingIndex(action, IsGamepad, BindingIndex);
		InputBinding inputBinding = action.bindings[bindingIndex];
		if (inputBinding.isComposite)
		{
			for (int i = bindingIndex + 1; i < action.bindings.Count && action.bindings[i].isPartOfComposite; i++)
			{
				action.RemoveBindingOverride(i);
			}
		}
		else
		{
			if (inputBinding.overridePath == "")
			{
				KeyRebindingManager.DeleteAdHocCompositeBindings(action);
			}
			action.RemoveBindingOverride(bindingIndex);
		}
		SetFieldValue("");
		RefreshCurrentKeyBindingName();
		RefreshIsResetButtonVisible();
	}

	private void RefreshCurrentKeyBindingName()
	{
		string text = string.Empty;
		InputAction action = Action;
		int bindingIndex = KeyRebindingManager.GetBindingIndex(action, IsGamepad, BindingIndex);
		if (bindingIndex != -1)
		{
			text = action.GetBindingDisplayString(bindingIndex, out var _, out var _);
		}
		if (text.Length == 0 && !action.bindings[bindingIndex].isComposite)
		{
			for (int i = 0; i < action.bindings.Count; i++)
			{
				InputBinding inputBinding = action.bindings[i];
				if (inputBinding.isComposite && (inputBinding.name == "OneModifier" || inputBinding.name == "TwoModifiers"))
				{
					text = action.GetBindingDisplayString(i, out var _, out var _);
					break;
				}
			}
		}
		UIFieldGameObject.ButtonActionLabel.text = text;
	}

	private void RefreshIsResetButtonVisible()
	{
		bool active = false;
		InputAction action = Action;
		int bindingIndex = KeyRebindingManager.GetBindingIndex(action, IsGamepad, BindingIndex);
		InputBinding inputBinding = action.bindings[bindingIndex];
		if (inputBinding.isComposite)
		{
			for (int i = bindingIndex + 1; i < action.bindings.Count; i++)
			{
				InputBinding inputBinding2 = action.bindings[i];
				if (!inputBinding2.isPartOfComposite)
				{
					break;
				}
				if (inputBinding2.overridePath != null && inputBinding2.overridePath.Length > 0)
				{
					active = true;
					break;
				}
			}
		}
		else
		{
			active = inputBinding.overridePath != null;
		}
		UIFieldGameObject.transform.FindGrandChild("ButtonResetKeyBinding").gameObject.SetActive(active);
	}

	private void RefreshIsDuplicateBindingWarningVisible()
	{
		bool hasBindingConflict = false;
		InputActionAsset allActions = PlayerManager.Instance.GetHybridPlayer(base.ComponentVisual.UIInspector.PlayerOwnerIndex).PlayerInput.actions;
		InputAction action = Action;
		int num = KeyRebindingManager.GetBindingIndex(action, IsGamepad, BindingIndex);
		InputBinding inputBinding = action.bindings[num];
		if (inputBinding.overridePath == "" && !action.bindings[num].isComposite)
		{
			for (int i = 0; i < action.bindings.Count; i++)
			{
				InputBinding inputBinding2 = action.bindings[i];
				if (inputBinding2.isComposite && (inputBinding2.name == "OneModifier" || inputBinding2.name == "TwoModifiers"))
				{
					num = i;
					inputBinding = action.bindings[num];
					break;
				}
			}
		}
		if (inputBinding.isComposite)
		{
			string nameOfComposite = inputBinding.GetNameOfComposite();
			if (nameOfComposite == "OneModifier" || nameOfComposite == "TwoModifiers")
			{
				CompareModifierBindingWithOtherModifierBindingsToFindConflict(inputBinding, num, action);
			}
			else
			{
				for (int j = num + 1; j < action.bindings.Count; j++)
				{
					InputBinding binding = action.bindings[j];
					if (!binding.isPartOfComposite)
					{
						break;
					}
					CompareBindingsToFindConflict(binding);
				}
			}
		}
		else
		{
			CompareBindingsToFindConflict(inputBinding);
		}
		_imageWarningDuplicateBinding.SetActive(hasBindingConflict);
		void CompareBindingsToFindConflict(InputBinding inputBinding3)
		{
			if (inputBinding3.effectivePath == null || inputBinding3.effectivePath.Length == 0)
			{
				return;
			}
			InputControl control = InputSystem.FindControl(inputBinding3.effectivePath);
			foreach (InputBinding binding2 in allActions.bindings)
			{
				if (!(inputBinding3 == binding2) && binding2.effectivePath != null && binding2.effectivePath.Length > 0 && InputControlPath.Matches(binding2.effectivePath, control) && (!binding2.isPartOfComposite || !(binding2.name == "binding")) && (!inputBinding3.isPartOfComposite || !(inputBinding3.name == "binding")) && (!inputBinding3.name.CustomStartsWith("modifier") || !binding2.name.CustomStartsWith("modifier")) && binding2.action != "InspectorNextField" && binding2.action != "InspectorPreviousField" && binding2.action != "InspectorFieldSubmit" && binding2.action != "IncreaseTerrainBrushIntensity" && binding2.action != "DecreaseTerrainBrushIntensity")
				{
					hasBindingConflict = true;
					break;
				}
			}
		}
		void CompareModifierBindingWithOtherModifierBindingsToFindConflict(InputBinding bindingWithModifier, int bindingIndex, InputAction currentAction)
		{
			InputControl inputCtrl = InputSystem.FindControl("<Keyboard>/ctrl");
			InputControl inputShift = InputSystem.FindControl("<Keyboard>/shift");
			InputControl inputAlt = InputSystem.FindControl("<Keyboard>/alt");
			string nameOfComposite2 = bindingWithModifier.GetNameOfComposite();
			int num2 = -1;
			GetAllCompositeBindingParts(currentAction, bindingIndex, out var control, out var shift, out var alt, out var inputControl);
			foreach (InputAction item in allActions)
			{
				num2++;
				for (int k = 0; k < item.bindings.Count; k++)
				{
					InputBinding inputBinding3 = item.bindings[k];
					if (inputBinding3.isComposite && !(inputBinding3.GetNameOfComposite() != nameOfComposite2) && !(bindingWithModifier == inputBinding3))
					{
						GetAllCompositeBindingParts(item, k, out var control2, out var shift2, out var alt2, out var inputControl2);
						if (control == control2 && shift == shift2 && alt == alt2 && inputControl != null && inputControl2 != null && InputControlPath.Matches(inputControl.path, inputControl2))
						{
							hasBindingConflict = true;
							return;
						}
					}
				}
			}
			void GetAllCompositeBindingParts(InputAction inputAction, int num3, out bool reference, out bool reference2, out bool reference3, out InputControl reference4)
			{
				reference = false;
				reference2 = false;
				reference3 = false;
				reference4 = null;
				for (int l = num3 + 1; l < inputAction.bindings.Count; l++)
				{
					InputBinding inputBinding4 = inputAction.bindings[l];
					if (!inputBinding4.isPartOfComposite)
					{
						break;
					}
					if (inputBinding4.name.CustomStartsWith("binding") || inputBinding4.name.CustomStartsWith("Binding"))
					{
						reference4 = InputSystem.FindControl(inputBinding4.effectivePath);
					}
					else if (InputControlPath.Matches(inputBinding4.effectivePath, inputCtrl))
					{
						reference = true;
					}
					else if (InputControlPath.Matches(inputBinding4.effectivePath, inputShift))
					{
						reference2 = true;
					}
					else if (InputControlPath.Matches(inputBinding4.effectivePath, inputAlt))
					{
						reference3 = true;
					}
				}
			}
		}
	}
}
