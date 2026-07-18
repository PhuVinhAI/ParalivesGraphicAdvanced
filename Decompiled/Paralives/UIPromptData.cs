using System;

[Serializable]
public class UIPromptData
{
	public string ButtonText;

	public Action CallbackAction;

	public bool IsDefaultSelected;

	public ulong OverrideClickSound;
}
