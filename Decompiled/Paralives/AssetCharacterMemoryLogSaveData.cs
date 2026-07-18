using System;
using Setting;

[Serializable]
public class AssetCharacterMemoryLogSaveData
{
	public MemoryLogType MemoryLogType;

	public MemoryData Data = new MemoryData();

	public float StartTime;

	public float EndTime;

	public float FlagTime;

	public bool WasCancelled;

	public bool DidStart;

	public bool DidEnd;
}
