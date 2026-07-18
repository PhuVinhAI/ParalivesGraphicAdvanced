using Setting;

public class UpdateCharacterMemories : ParaSystemBase
{
	public override void LateUpdate()
	{
		if (ParaTime.IsPaused || PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
		{
			return;
		}
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		MemoryManager instance = MemoryManager.Instance;
		BrainLogicManager instance2 = BrainLogicManager.Instance;
		for (int num = CharacterManager.Instance.Characters.Count - 1; num >= 0; num--)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[num];
			if (!assetCharacter.IsDummy && !assetCharacter.DoNotLoadVisual && !assetCharacter.Data.IsDeadOrTakenAway && (assetCharacter.IsInHousehold || assetCharacter.IsVisualLoaded))
			{
				AssetCharacterData data = assetCharacter.Data;
				int count = data.MemoryLogSaveData.Count;
				for (int i = 0; i < count; i++)
				{
					AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = data.MemoryLogSaveData[i];
					if (!(assetCharacterMemoryLogSaveData.EndTime < ParaTime.LastTotalMinutes))
					{
						ProcessMemory(brainLogic, instance2, assetCharacter, assetCharacterMemoryLogSaveData, instance);
					}
				}
				foreach (BrainTriggerAndLogic item in brainLogic.LogicsByMemoryType[MemoryLogType.TimeInterval])
				{
					if (item.Enabled && (item.RunOn == BrainLogicRunTypes.Everyone || ((!assetCharacter.IsInHousehold || item.RunOn != BrainLogicRunTypes.NPC) && (assetCharacter.IsInHousehold || item.RunOn != BrainLogicRunTypes.Player))) && instance2.CheckTriggersTime(item))
					{
						instance2.Process(item, assetCharacter, null);
					}
				}
				foreach (BrainTriggerAndLogic item2 in brainLogic.LogicsByMemoryType[MemoryLogType.TimeOfDay])
				{
					if (item2.Enabled && (item2.RunOn == BrainLogicRunTypes.Everyone || ((!assetCharacter.IsInHousehold || item2.RunOn != BrainLogicRunTypes.NPC) && (assetCharacter.IsInHousehold || item2.RunOn != BrainLogicRunTypes.Player))) && instance2.CheckTriggersTime(item2))
					{
						instance2.Process(item2, assetCharacter, null);
					}
				}
				foreach (BrainTriggerAndLogic item3 in brainLogic.LogicsByMemoryType[MemoryLogType.Always])
				{
					if (item3.Enabled && (item3.RunOn == BrainLogicRunTypes.Everyone || ((!assetCharacter.IsInHousehold || item3.RunOn != BrainLogicRunTypes.NPC) && (assetCharacter.IsInHousehold || item3.RunOn != BrainLogicRunTypes.Player))))
					{
						instance2.Process(item3, assetCharacter, null);
					}
				}
				int count2 = data.MemoryLogSaveData.Count;
				for (int j = count; j < count2; j++)
				{
					AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData2 = data.MemoryLogSaveData[j];
					if (!(assetCharacterMemoryLogSaveData2.EndTime < ParaTime.LastTotalMinutes))
					{
						ProcessMemory(brainLogic, instance2, assetCharacter, assetCharacterMemoryLogSaveData2, instance);
					}
				}
			}
		}
	}

	private void ProcessMemory(BrainLogic setting, BrainLogicManager brainLogicManager, AssetCharacter character, AssetCharacterMemoryLogSaveData memory, MemoryManager memoryManager)
	{
		bool isInHousehold = character.IsInHousehold;
		if (memory.MemoryLogType == MemoryLogType.Action || memory.MemoryLogType == MemoryLogType.Want)
		{
			if (memory.StartTime == ParaTime.TotalMinutes && !memory.DidStart)
			{
				memory.DidStart = true;
				memoryManager.ExecuteBrainLogicAction(setting, brainLogicManager, character, memory, MemoryLogTriggerWithCancelAndComplete.OnStart, isInHousehold);
			}
			if (memory.EndTime == ParaTime.TotalMinutes)
			{
				memoryManager.ExecuteBrainLogicAction(setting, brainLogicManager, character, memory, MemoryLogTriggerWithCancelAndComplete.While, isInHousehold);
			}
			if (memory.EndTime == ParaTime.LastTotalMinutes && !memory.DidEnd)
			{
				memory.DidEnd = true;
				if (memory.WasCancelled)
				{
					memoryManager.ExecuteBrainLogicAction(setting, brainLogicManager, character, memory, MemoryLogTriggerWithCancelAndComplete.OnCancelled, isInHousehold);
				}
				else
				{
					memoryManager.ExecuteBrainLogicAction(setting, brainLogicManager, character, memory, MemoryLogTriggerWithCancelAndComplete.OnComplete, isInHousehold);
				}
				memoryManager.ExecuteBrainLogicAction(setting, brainLogicManager, character, memory, MemoryLogTriggerWithCancelAndComplete.OnEnd, isInHousehold);
			}
		}
		else
		{
			if (memory.StartTime == ParaTime.TotalMinutes && !memory.DidStart)
			{
				memoryManager.ExecuteBrainLogic(setting, brainLogicManager, character, memory, MemoryLogTrigger.OnStart, isInHousehold);
				memory.DidStart = true;
			}
			if (memory.EndTime == ParaTime.TotalMinutes)
			{
				memoryManager.ExecuteBrainLogic(setting, brainLogicManager, character, memory, MemoryLogTrigger.While, isInHousehold);
			}
			if (memory.EndTime == ParaTime.LastTotalMinutes && !memory.DidEnd)
			{
				memory.DidEnd = true;
				memoryManager.ExecuteBrainLogic(setting, brainLogicManager, character, memory, MemoryLogTrigger.OnEnd, isInHousehold);
			}
		}
	}
}
