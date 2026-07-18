using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class BrainLogicManager
{
	private static readonly Lazy<BrainLogicManager> lazy = new Lazy<BrainLogicManager>(() => new BrainLogicManager());

	private bool _forceReturn;

	private bool _printSteps;

	private CharacterManager _characterManager;

	private MemoryManager _memoryManager;

	public static BrainLogicManager Instance => lazy.Value;

	private BrainLogicManager()
	{
		_characterManager = CharacterManager.Instance;
		_memoryManager = MemoryManager.Instance;
	}

	public bool CheckTriggers(BrainTriggerAndLogic triggerAndLogic, AssetCharacterMemoryLogSaveData memory, MemoryLogTrigger logTrigger)
	{
		if (triggerAndLogic.Triggers == null || triggerAndLogic.Triggers.Length == 0)
		{
			return false;
		}
		BrainTrigger[] triggers = triggerAndLogic.Triggers;
		foreach (BrainTrigger trigger in triggers)
		{
			if (CheckOneTrigger(trigger, memory, logTrigger))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckOneTrigger(BrainTrigger trigger, AssetCharacterMemoryLogSaveData memory, MemoryLogTrigger logTrigger)
	{
		if (memory.MemoryLogType != trigger.MemoryLogType)
		{
			return false;
		}
		if (!_memoryManager.IsMemoryTriggerMet(trigger, logTrigger, memory.Data))
		{
			return false;
		}
		return _memoryManager.IsValueTriggerMet(trigger, logTrigger, memory.Data);
	}

	public bool CheckTriggersActions(BrainTriggerAndLogic triggerAndLogic, AssetCharacterMemoryLogSaveData memory, MemoryLogTriggerWithCancelAndComplete logTrigger)
	{
		if (triggerAndLogic.Triggers == null || triggerAndLogic.Triggers.Length == 0)
		{
			return false;
		}
		BrainTrigger[] triggers = triggerAndLogic.Triggers;
		foreach (BrainTrigger trigger in triggers)
		{
			if (CheckOneTriggerAction(trigger, memory, logTrigger))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckOneTriggerAction(BrainTrigger trigger, AssetCharacterMemoryLogSaveData memory, MemoryLogTriggerWithCancelAndComplete logTrigger)
	{
		if (memory.MemoryLogType != trigger.MemoryLogType)
		{
			return false;
		}
		return _memoryManager.IsActionTriggerMet(trigger, logTrigger, memory.Data);
	}

	public bool CheckAlwaysTrigger(BrainTriggerAndLogic triggerAndLogic)
	{
		if (triggerAndLogic.Triggers == null || triggerAndLogic.Triggers.Length == 0)
		{
			return false;
		}
		BrainTrigger[] triggers = triggerAndLogic.Triggers;
		for (int i = 0; i < triggers.Length; i++)
		{
			if (triggers[i].MemoryLogType == MemoryLogType.Always)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckTriggersTime(BrainTriggerAndLogic triggerAndLogic)
	{
		if (triggerAndLogic.Triggers == null || triggerAndLogic.Triggers.Length == 0)
		{
			return false;
		}
		BrainTrigger[] triggers = triggerAndLogic.Triggers;
		foreach (BrainTrigger trigger in triggers)
		{
			if (CheckOneTimeTrigger(trigger))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckOneTimeTrigger(BrainTrigger trigger)
	{
		int lastTotalMinutes = (int)(ParaTime.LastTotalMinutes % 1440f);
		int totalMinutes = (int)(ParaTime.TotalMinutes % 1440f);
		return _memoryManager.IsTimeTriggerMet(trigger, lastTotalMinutes, totalMinutes);
	}

	public void Process(BrainTriggerAndLogic triggerAndLogic, AssetCharacter character, AssetCharacterMemoryLogSaveData memory)
	{
		if (triggerAndLogic.Logic == null || triggerAndLogic.Logic.Length == 0)
		{
			return;
		}
		MemoryData memoryData = new MemoryData();
		if (memory != null)
		{
			memoryData = memory.Data;
		}
		_printSteps = triggerAndLogic.PrintSteps;
		if (_printSteps)
		{
			Logger<BrainLogicManager>.GetLogger()?.LogCharacter(character, "============" + triggerAndLogic.DisplayName + "=============", "Process", 121, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\BrainLogicManager.cs");
		}
		_forceReturn = false;
		List<BrainLogicLine> list = new List<BrainLogicLine>();
		list.AddRange(triggerAndLogic.Logic);
		if (triggerAndLogic.ExecuteLogicOn == ExecuteBrainLogicOn.Self || triggerAndLogic.ExecuteLogicOn == ExecuteBrainLogicOn.All)
		{
			List<Outcome> processedOutcomes = GetProcessedOutcomes(list, new ContextData
			{
				CharacterGUID = character.GUID,
				ItemInstanceID = memoryData.ItemInstanceID,
				OccupationIndex = memoryData.OccupationIndex,
				SkinGUID = memoryData.ItemSkinGUID,
				OtherCharacterGUID = memoryData.OtherCharacterGUID
			}, character);
			int count = processedOutcomes.Count;
			for (int i = 0; i < count; i++)
			{
				processedOutcomes[i].Processor.Process(processedOutcomes[i], new OutcomeData
				{
					CharacterGUID = character.GUID,
					BrainLogicGUID = triggerAndLogic.GUID,
					Memory = memoryData,
					ItemInstanceID = memoryData.ItemInstanceID,
					OccupationIndex = memoryData.OccupationIndex,
					SkinGUID = memoryData.ItemSkinGUID,
					OtherCharacterGUID = memoryData.OtherCharacterGUID
				});
			}
		}
		if (triggerAndLogic.ExecuteLogicOn == ExecuteBrainLogicOn.Others || triggerAndLogic.ExecuteLogicOn == ExecuteBrainLogicOn.All)
		{
			AssetCharacterData data = character.Data;
			ulong characterLot = ((data.OnLotPerimeterZone == null) ? 0 : data.OnLotPerimeterZone.RealLotGUID);
			int characterFloor = ((!(data.OnZoneWallPlatformObject == null)) ? data.OnZoneWallPlatformObject.WallZone.Layer : 0);
			int characterZone = ((data.OnZoneWallPlatformObject == null) ? (-1) : data.OnZoneWallPlatformObject.WallZone.InstanceID);
			if (triggerAndLogic.OtherCharactersMustBeInTheSameHousehold)
			{
				ExecuteLogicOnHouseholdMembers(triggerAndLogic, character, characterLot, characterFloor, characterZone, list, memoryData);
			}
			else
			{
				ExecuteLogicOnOtherCharacters(triggerAndLogic, character, characterLot, characterFloor, characterZone, list, memoryData);
			}
		}
	}

	private void ExecuteLogicOnOtherCharacter(AssetCharacter otherCharacter, BrainTriggerAndLogic triggerAndLogic, AssetCharacter character, ulong characterLot, int characterFloor, int characterZone, List<BrainLogicLine> lines, MemoryData data)
	{
		AssetCharacterData data2 = otherCharacter.Data;
		if (otherCharacter.GUID == character.GUID || otherCharacter.IsDummy || data2.IsDeadOrTakenAway || otherCharacter.DoNotLoadVisual)
		{
			return;
		}
		ulong num = ((data2.OnLotPerimeterZone == null) ? 0 : data2.OnLotPerimeterZone.RealLotGUID);
		int num2 = ((!(data2.OnZoneWallPlatformObject == null)) ? data2.OnZoneWallPlatformObject.WallZone.Layer : 0);
		int num3 = ((data2.OnZoneWallPlatformObject == null) ? (-1) : data2.OnZoneWallPlatformObject.WallZone.InstanceID);
		if ((triggerAndLogic.OtherCharacterTargetLocationType != BrainLogicOtherCharacterTargetLocationTypes.SameLot || characterLot == num) && (triggerAndLogic.OtherCharacterTargetLocationType != BrainLogicOtherCharacterTargetLocationTypes.SameFloor || characterFloor == num2) && (triggerAndLogic.OtherCharacterTargetLocationType != BrainLogicOtherCharacterTargetLocationTypes.SameWallZone || characterZone == num3))
		{
			List<Outcome> processedOutcomes = GetProcessedOutcomes(lines, new ContextData
			{
				CharacterGUID = otherCharacter.GUID,
				ItemInstanceID = data.ItemInstanceID,
				OtherCharacterGUID = character.GUID
			}, otherCharacter);
			int count = processedOutcomes.Count;
			for (int i = 0; i < count; i++)
			{
				processedOutcomes[i].Processor.Process(processedOutcomes[i], new OutcomeData
				{
					CharacterGUID = otherCharacter.GUID,
					OtherCharacterGUID = character.GUID,
					BrainLogicGUID = triggerAndLogic.GUID,
					Memory = data
				});
			}
		}
	}

	private void ExecuteLogicOnHouseholdMembers(BrainTriggerAndLogic triggerAndLogic, AssetCharacter character, ulong characterLot, int characterFloor, int characterZone, List<BrainLogicLine> lines, MemoryData data)
	{
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		for (int i = 0; i < characters.Count; i++)
		{
			ExecuteLogicOnOtherCharacter(CharacterManager.Instance.GetCharacterByGUID(characters[i]), triggerAndLogic, character, characterLot, characterFloor, characterZone, lines, data);
		}
	}

	private void ExecuteLogicOnOtherCharacters(BrainTriggerAndLogic triggerAndLogic, AssetCharacter character, ulong characterLot, int characterFloor, int characterZone, List<BrainLogicLine> lines, MemoryData data)
	{
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			ExecuteLogicOnOtherCharacter(CharacterManager.Instance.Characters[i], triggerAndLogic, character, characterLot, characterFloor, characterZone, lines, data);
		}
	}

	public List<Outcome> GetAllOutcomes(BrainTriggerAndLogic triggerAndLogic)
	{
		List<Outcome> list = new List<Outcome>();
		if (triggerAndLogic.Logic == null || triggerAndLogic.Logic.Length == 0)
		{
			return list;
		}
		BrainLogicLine[] logic = triggerAndLogic.Logic;
		foreach (BrainLogicLine brainLogicLine in logic)
		{
			if (brainLogicLine.LogicType == BrainLogicType.DO)
			{
				list.Add(brainLogicLine.Outcome);
			}
		}
		return list;
	}

	private (int, int) GetBlockEndAndStop(List<BrainLogicLine> lines, int begin, int indentation)
	{
		int count = lines.Count;
		int num = count - 1;
		int num2 = count - 1;
		for (int i = begin + 1; i < count; i++)
		{
			BrainLogicLine brainLogicLine = lines[i];
			if (brainLogicLine.Indentation == indentation)
			{
				if (i < num && (brainLogicLine.LogicType == BrainLogicType.ELSE || brainLogicLine.LogicType == BrainLogicType.ELSEIF))
				{
					num = i;
				}
				if (i < num2 && brainLogicLine.LogicType == BrainLogicType.ENDIF)
				{
					num2 = i;
				}
			}
		}
		if (num > num2)
		{
			num = num2;
		}
		return (num, num2);
	}

	public List<Outcome> GetProcessedOutcomes(List<BrainLogicLine> lines, ContextData contextData, AssetCharacter character = null)
	{
		List<Outcome> list = new List<Outcome>();
		if (lines == null || lines.Count == 0)
		{
			return list;
		}
		if (character == null)
		{
			character = _characterManager.GetCharacterByGUID(contextData.CharacterGUID);
		}
		int count = lines.Count;
		for (int i = 0; i < count; i++)
		{
			BrainLogicLine brainLogicLine = lines[i];
			if (_printSteps)
			{
				Logger<BrainLogicManager>.GetLogger()?.LogCharacter(character, i + ":" + brainLogicLine.LogicType, "GetProcessedOutcomes", 240, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\BrainLogicManager.cs");
			}
			if (brainLogicLine.LogicType == BrainLogicType.IF || brainLogicLine.LogicType == BrainLogicType.ELSEIF)
			{
				bool flag = false;
				var (num, num2) = GetBlockEndAndStop(lines, i, brainLogicLine.Indentation);
				if (brainLogicLine.ContextRequirementEvaluation == ConditionEvaluation.All)
				{
					flag = true;
				}
				ContextRequirement[] contextRequirement = brainLogicLine.ContextRequirement;
				foreach (ContextRequirement contextRequirement2 in contextRequirement)
				{
					bool flag2 = contextRequirement2.Evaluator.Evaluate(contextRequirement2, contextData) == contextRequirement2.MustBeTrue;
					if (_printSteps)
					{
						Logger<BrainLogicManager>.GetLogger()?.LogCharacter(character, contextRequirement2.Evaluator.GetControlPanelDisplayName(contextRequirement2) + " " + flag2, "GetProcessedOutcomes", 256, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\BrainLogicManager.cs");
					}
					if (!flag2 && brainLogicLine.ContextRequirementEvaluation == ConditionEvaluation.All)
					{
						flag = false;
						break;
					}
					if (flag2 && brainLogicLine.ContextRequirementEvaluation == ConditionEvaluation.Any)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					list.AddRange(GetProcessedOutcomes(lines.GetRange(i + 1, num - i), contextData, character));
					if (_forceReturn)
					{
						return list;
					}
					if (num2 >= i)
					{
						i = num2;
					}
					else if (_printSteps)
					{
						Logger<BrainLogicManager>.GetLogger()?.LogCharacter(character, num2 + " smallerThan " + i, "GetProcessedOutcomes", 279, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\BrainLogicManager.cs");
					}
				}
				else if (lines[num].LogicType == BrainLogicType.ELSEIF)
				{
					if (num - 1 >= i)
					{
						i = num - 1;
					}
					else if (_printSteps)
					{
						Logger<BrainLogicManager>.GetLogger()?.LogCharacter(character, num - 1 + " smallerThan " + i, "GetProcessedOutcomes", 288, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\BrainLogicManager.cs");
					}
				}
				else if (lines[num].LogicType == BrainLogicType.ELSE)
				{
					list.AddRange(GetProcessedOutcomes(lines.GetRange(num + 1, num2 - num), contextData, character));
					if (_forceReturn)
					{
						return list;
					}
					if (num2 >= i)
					{
						i = num2;
					}
					else if (_printSteps)
					{
						Logger<BrainLogicManager>.GetLogger()?.LogCharacter(character, num2 + " smallerThan " + i, "GetProcessedOutcomes", 299, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\BrainLogicManager.cs");
					}
				}
				else if (num2 >= i)
				{
					i = num2;
				}
				else if (_printSteps)
				{
					Logger<BrainLogicManager>.GetLogger()?.LogCharacter(character, num2 + " smallerThan " + i, "GetProcessedOutcomes", 306, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\BrainLogicManager.cs");
				}
			}
			if (brainLogicLine.LogicType == BrainLogicType.DO)
			{
				if (_printSteps)
				{
					Logger<BrainLogicManager>.GetLogger()?.LogCharacter(character, brainLogicLine.Outcome.Processor.GetControlPanelDisplayName(brainLogicLine.Outcome), "GetProcessedOutcomes", 314, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\BrainLogicManager.cs");
				}
				list.Add(brainLogicLine.Outcome);
				if (_forceReturn)
				{
					return list;
				}
			}
			if (brainLogicLine.LogicType == BrainLogicType.RETURN)
			{
				_forceReturn = true;
				return list;
			}
			if (brainLogicLine.LogicType != BrainLogicType.PICK)
			{
				continue;
			}
			int num3 = lines.Count - 1;
			for (int k = i + 1; k < lines.Count; k++)
			{
				if (brainLogicLine.Indentation + 1 == lines[k].Indentation && lines[k].LogicType == BrainLogicType.ENDPICK)
				{
					num3 = k;
					break;
				}
			}
			List<BrainLogicLine> range = lines.GetRange(i + 1, num3 - i);
			List<Outcome> processedOutcomes = GetProcessedOutcomes(range, contextData, character);
			int a = brainLogicLine.PickAmount;
			if (WantsManager.Instance.AlwaysShowAllAvailableWants)
			{
				a = processedOutcomes.Count;
			}
			UnityEngine.Random.InitState(character.Data.GetRandomSeed(brainLogicLine.SeedType));
			for (int num4 = Mathf.Min(a, processedOutcomes.Count); num4 > 0; num4--)
			{
				int index = UnityEngine.Random.Range(0, processedOutcomes.Count);
				Outcome item = processedOutcomes[index];
				processedOutcomes.RemoveAt(index);
				list.Add(item);
			}
			UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
			i = num3;
		}
		return list;
	}

	public string GetControlPanelDisplayName(BrainLogicLine logicLine)
	{
		BrainLogicType logicType = logicLine.LogicType;
		switch (logicType)
		{
		case BrainLogicType.DO:
			if (logicLine.Outcome == null || logicLine.Outcome.Processor == null)
			{
				return "Do ...";
			}
			return "Do " + logicLine.Outcome.Processor.GetControlPanelDisplayName(logicLine.Outcome);
		case BrainLogicType.IF:
		case BrainLogicType.ELSEIF:
		{
			string text = ((logicType == BrainLogicType.IF) ? "If" : "ElseIf");
			if (logicLine.ContextRequirement == null || logicLine.ContextRequirement.Length == 0)
			{
				return text + "...";
			}
			string text2 = "";
			ContextRequirement[] contextRequirement = logicLine.ContextRequirement;
			foreach (ContextRequirement contextRequirement2 in contextRequirement)
			{
				if (contextRequirement2.Evaluator != null)
				{
					text2 = text2 + contextRequirement2.Evaluator.GetControlPanelDisplayName(contextRequirement2) + (contextRequirement2.MustBeTrue ? "" : " = FALSE") + ((logicLine.ContextRequirementEvaluation == ConditionEvaluation.Any) ? " || " : " && ");
				}
			}
			if (text2 != "")
			{
				text2 = text2.Substring(0, text2.Length - 3);
			}
			return text + " " + text2;
		}
		case BrainLogicType.ENDIF:
			return "End If";
		case BrainLogicType.RETURN:
			return "Return";
		case BrainLogicType.ELSE:
			return "Else";
		case BrainLogicType.PICK:
			if (logicLine.SeedType == PickSeedType.DailyFixedCharacterBasedSeed)
			{
				return "Pick " + logicLine.PickAmount + " Based On Daily Fixed Character Seed";
			}
			if (logicLine.SeedType == PickSeedType.DayIndexSeed)
			{
				return "Pick " + logicLine.PickAmount + " Based On Day Index Seed";
			}
			if (logicLine.SeedType == PickSeedType.PureRandom)
			{
				return "Pick " + logicLine.PickAmount + " Based On Pure Randomness";
			}
			break;
		}
		if (logicLine.LogicType == BrainLogicType.ENDPICK)
		{
			return "End Pick";
		}
		return "No Brain Logic Type Set";
	}

	public void IndentLines(BrainLogicLine[] lines)
	{
		if (lines == null || lines.Length == 0)
		{
			return;
		}
		int num = 0;
		foreach (BrainLogicLine brainLogicLine in lines)
		{
			BrainLogicType logicType = brainLogicLine.LogicType;
			if (logicType == BrainLogicType.IF || logicType == BrainLogicType.PICK)
			{
				brainLogicLine.Indentation = num;
				num++;
			}
			if (logicType == BrainLogicType.ELSE || logicType == BrainLogicType.ELSEIF)
			{
				num = (brainLogicLine.Indentation = num - 1) + 1;
			}
			if (logicType == BrainLogicType.ENDIF || logicType == BrainLogicType.ENDPICK)
			{
				num = (brainLogicLine.Indentation = num - 1);
			}
			if (logicType == BrainLogicType.RETURN || logicType == BrainLogicType.DO)
			{
				brainLogicLine.Indentation = num;
			}
		}
	}
}
