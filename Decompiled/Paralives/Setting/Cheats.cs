using UnityEngine;

namespace Setting;

public class Cheats : SettingBase
{
	public float ScheduledCheatsTimeInterval;

	[Header("Aliases")]
	[Tooltip("Create aliases to other cheat commands.")]
	public CheatCommandAlias[] Aliases;

	[Header("UI Cheat Commands Styling")]
	public Color ColorDefault;

	public Color ColorResults;

	public Color ColorError;

	public Color ColorSuggestion;

	public Color ColorSelectedSuggestion;

	public Color ColorParameterInfo;

	[Header("Keyboard shortcut")]
	[Tooltip("Pressing F8 will perform this cheat")]
	public string ExpressKeyboardShortcutCheat;
}
