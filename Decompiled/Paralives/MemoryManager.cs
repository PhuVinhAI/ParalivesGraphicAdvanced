using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Setting;
using UnityEngine;

public class MemoryManager
{
	private static readonly Lazy<MemoryManager> lazy = new Lazy<MemoryManager>(() => new MemoryManager());

	private Dictionary<MemoryLogType, MemoryLogLogic> _memoryLogics = new Dictionary<MemoryLogType, MemoryLogLogic>();

	public static MemoryManager Instance => lazy.Value;

	private MemoryManager()
	{
		foreach (Type item in (from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where typeof(MemoryLogLogic).IsAssignableFrom(p)
			select p).ToList())
		{
			if (!(item == typeof(MemoryLogLogic)))
			{
				_memoryLogics.Add(EnumService.Parse<MemoryLogType>(item.ToString().Replace("MemoryLogLogic", "")), (MemoryLogLogic)Activator.CreateInstance(item));
			}
		}
	}

	public bool IsMemoryTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return GetMemoryLogLogicFromBrainTrigger(trigger)?.IsBaseTriggerMet(trigger, logTrigger, data) ?? false;
	}

	public bool IsValueTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		MemoryLogLogic memoryLogLogicFromBrainTrigger = GetMemoryLogLogicFromBrainTrigger(trigger);
		if (memoryLogLogicFromBrainTrigger == null)
		{
			return false;
		}
		if (!memoryLogLogicFromBrainTrigger.IsValueMemory)
		{
			return true;
		}
		return memoryLogLogicFromBrainTrigger.IsValueTriggerMet(trigger, logTrigger, data);
	}

	public bool IsActionTriggerMet(BrainTrigger trigger, MemoryLogTriggerWithCancelAndComplete actionTrigger, MemoryData data)
	{
		return GetMemoryLogLogicFromBrainTrigger(trigger)?.IsActionTriggerMet(trigger, actionTrigger, data) ?? false;
	}

	public bool IsTimeTriggerMet(BrainTrigger trigger, int lastTotalMinutes, int totalMinutes)
	{
		MemoryLogLogic memoryLogLogicFromBrainTrigger = GetMemoryLogLogicFromBrainTrigger(trigger);
		if (memoryLogLogicFromBrainTrigger == null)
		{
			return false;
		}
		if (!memoryLogLogicFromBrainTrigger.IsTimeMemory)
		{
			return false;
		}
		return memoryLogLogicFromBrainTrigger.IsTimeTriggerMet(trigger, lastTotalMinutes, totalMinutes);
	}

	public (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		return GetMemoryLogLogic(memory.MemoryLogType)?.GetUIMemoriesItem(memory, usesStartTime) ?? ("UIMemories_DefaultType", new List<string> { memory.MemoryLogType.ToString() }, null);
	}

	public string GetControlPanelString(BrainTrigger trigger)
	{
		MemoryLogLogic memoryLogLogic = GetMemoryLogLogic(trigger.MemoryLogType);
		if (memoryLogLogic == null)
		{
			return "...";
		}
		return memoryLogLogic.GetControlPanelString(trigger);
	}

	private MemoryLogLogic GetMemoryLogLogicFromBrainTrigger(BrainTrigger trigger)
	{
		if (trigger == null)
		{
			Debug.LogError("Brain trigger is null");
			return null;
		}
		return trigger.MemoryLogic;
	}

	public MemoryLogLogic GetMemoryLogLogic(MemoryLogType memoryLogType)
	{
		return _memoryLogics[memoryLogType];
	}

	public void WriteMemory(AssetCharacter character, MemoryLogType memoryType, MemoryData memoryData, bool forceEvenPaused = false)
	{
		if ((ParaTime.IsPaused && !forceEvenPaused) || character == null)
		{
			return;
		}
		bool isInHousehold = character.IsInHousehold;
		if (!character.IsVisualLoaded && !isInHousehold)
		{
			return;
		}
		AssetCharacterData data = character.Data;
		for (int num = data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == memoryType)
			{
				MemoryLogLogic memoryLogLogic = GetMemoryLogLogic(assetCharacterMemoryLogSaveData.MemoryLogType);
				if (memoryLogLogic.IsSameMemory(assetCharacterMemoryLogSaveData.Data, memoryData) && memoryLogLogic.ShouldRefresh(assetCharacterMemoryLogSaveData))
				{
					memoryLogLogic.Refresh(assetCharacterMemoryLogSaveData);
					return;
				}
			}
		}
		data.MemoryLogSaveData.Add(new AssetCharacterMemoryLogSaveData
		{
			MemoryLogType = memoryType,
			Data = memoryData,
			StartTime = ParaTime.TotalMinutes,
			EndTime = ParaTime.TotalMinutes
		});
	}

	public void SetMemoryAsCancelled(AssetCharacter character, MemoryLogType memoryType, MemoryData memoryData)
	{
		bool isInHousehold = character.IsInHousehold;
		BrainLogic setting = Settings.Get<BrainLogic>();
		BrainLogicManager instance = BrainLogicManager.Instance;
		AssetCharacterData data = character.Data;
		for (int num = data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == memoryType && GetMemoryLogLogic(assetCharacterMemoryLogSaveData.MemoryLogType).IsSameMemory(assetCharacterMemoryLogSaveData.Data, memoryData))
			{
				assetCharacterMemoryLogSaveData.WasCancelled = true;
				ExecuteBrainLogicAction(setting, instance, character, assetCharacterMemoryLogSaveData, MemoryLogTriggerWithCancelAndComplete.OnCancelled, isInHousehold);
				break;
			}
		}
	}

	public void ExecuteBrainLogic(BrainLogic setting, BrainLogicManager brainLogicManager, AssetCharacter character, AssetCharacterMemoryLogSaveData memory, MemoryLogTrigger trigger, bool inHousehold)
	{
		if (!setting.LogicsByMemoryType.ContainsKey(memory.MemoryLogType))
		{
			return;
		}
		foreach (BrainTriggerAndLogic item in setting.LogicsByMemoryType[memory.MemoryLogType])
		{
			if (item.Enabled && (item.RunOn == BrainLogicRunTypes.Everyone || ((!inHousehold || item.RunOn != BrainLogicRunTypes.NPC) && (inHousehold || item.RunOn != BrainLogicRunTypes.Player))) && brainLogicManager.CheckTriggers(item, memory, trigger))
			{
				brainLogicManager.Process(item, character, memory);
			}
		}
	}

	public void ExecuteBrainLogicAction(BrainLogic setting, BrainLogicManager brainLogicManager, AssetCharacter character, AssetCharacterMemoryLogSaveData memory, MemoryLogTriggerWithCancelAndComplete trigger, bool inHousehold)
	{
		if (!setting.LogicsByMemoryType.ContainsKey(memory.MemoryLogType))
		{
			return;
		}
		foreach (BrainTriggerAndLogic item in setting.LogicsByMemoryType[memory.MemoryLogType])
		{
			if (item.Enabled && (item.RunOn == BrainLogicRunTypes.Everyone || ((!inHousehold || item.RunOn != BrainLogicRunTypes.NPC) && (inHousehold || item.RunOn != BrainLogicRunTypes.Player))) && brainLogicManager.CheckTriggersActions(item, memory, trigger))
			{
				brainLogicManager.Process(item, character, memory);
			}
		}
	}
}
