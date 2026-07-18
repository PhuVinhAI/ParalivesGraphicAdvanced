using System;

[Serializable]
public class CurrentAction
{
	public ulong ActionSettingGUID;

	public AssetCharacterDataCurrentActionState State;

	public float StartParaTimeMinutes;

	public bool HasDoneOnPreStart;

	public bool HasDoneOnStart;

	public Action OnPreStart;

	public Action OnStart;

	public CurrentActionData Data = new CurrentActionData();

	public CurrentAction(ulong actionGUID)
	{
		ActionSettingGUID = actionGUID;
	}
}
