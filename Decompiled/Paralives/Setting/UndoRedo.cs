namespace Setting;

public class UndoRedo : SettingBase
{
	[Tooltip("The interval for undo/redo actions to trigger")]
	public float HeldKeyDelay;

	[Tooltip("The time before the first undo/redo action will trigger")]
	public float HeldKeyDelayStartOffset;

	[Tooltip("The maximum number of actions in the undo/redo stack")]
	public int MaxActionStored;
}
