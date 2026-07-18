using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class InputKeybindingAttribute : Attribute
{
	public string ActionName;

	public bool IsGamepadBinding;

	public int BindingIndex;

	public InputKeybindingAttribute(string actionName = "", bool isGamepadBinding = false, int bindingIndex = 0)
	{
		ActionName = actionName;
		IsGamepadBinding = isGamepadBinding;
		BindingIndex = bindingIndex;
	}
}
