using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class KeyRebindingManagerPlayerData
{
	public int PlayerIndex;

	public InputActionRebindingExtensions.RebindingOperation RebindOperation;

	public InputAction Action;

	public bool IsGamepad;

	public int BindingIndex;

	public bool IsCompositeBinding;

	public bool AllCompositeParts;

	public Action<KeyRebindingManagerPlayerData> Callback;

	public List<string> SimpleToCompositeRebinding;
}
