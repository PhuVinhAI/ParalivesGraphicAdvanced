using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class BrainLogic : SettingBase
{
	[GenerateDuplicationAPI("")]
	public BrainTriggerAndLogic[] BrainTriggersAndLogics;

	[Header("Memories")]
	[Minutes(true)]
	public float MaximumMemoryLifetime = 1440f;

	[Minutes(true)]
	public float RequirementMemoryRefreshDuration = 1440f;

	[Dangerous(true, 0f)]
	[IgnoreGenerateSettingAPI]
	public bool EnableMemoryUIForPlayers;

	[IgnoreGenerateSettingAPI]
	public bool ShowAllMemoryTypes;

	[VisibilityBasedOnBoolField("ShowAllMemoryTypes", false)]
	[IgnoreGenerateSettingAPI]
	public EnumAndGuid<MemoryLogType>[] PlayerVisibleMemoryTypes;

	[IgnoreGenerateSettingAPI]
	public MemoryIcon[] DefaultIconsForMemories;

	[Header("Indentation Settings")]
	[IgnoreGenerateSettingAPI]
	public int MaxIndentation = 10;

	[IgnoreGenerateSettingAPI]
	public Color MinColor = new Color(0f, 0f, 1f);

	[IgnoreGenerateSettingAPI]
	public Color MaxColor = new Color(0f, 0f, 0.25f);

	public Dictionary<MemoryLogType, List<BrainTriggerAndLogic>> LogicsByMemoryType { get; set; } = new Dictionary<MemoryLogType, List<BrainTriggerAndLogic>>();

	public BrainTriggerAndLogic GetBrainTriggerAndLogicByGUID(ulong GUID)
	{
		BrainTriggerAndLogic[] brainTriggersAndLogics = BrainTriggersAndLogics;
		foreach (BrainTriggerAndLogic brainTriggerAndLogic in brainTriggersAndLogics)
		{
			if (brainTriggerAndLogic.GUID == GUID)
			{
				return brainTriggerAndLogic;
			}
		}
		return null;
	}

	public Sprite GetDefaultIconForMemoryType(MemoryLogType type)
	{
		if (DefaultIconsForMemories == null)
		{
			return null;
		}
		MemoryIcon[] defaultIconsForMemories = DefaultIconsForMemories;
		foreach (MemoryIcon memoryIcon in defaultIconsForMemories)
		{
			if (memoryIcon.MemoryType == type)
			{
				return AssetManager.Instance.GetSprite(memoryIcon.Icon);
			}
		}
		return null;
	}

	public override void Start()
	{
		SetLogicLineIndentationsAndDuplicate();
		RefreshDictionaryAndData();
	}

	public override void UpdateWhenDirty()
	{
		SetLogicLineIndentationsAndDuplicate();
		RefreshDictionaryAndData();
	}

	private void RefreshDictionaryAndData()
	{
		if (BrainTriggersAndLogics == null)
		{
			return;
		}
		BrainTriggerAndLogic[] brainTriggersAndLogics = BrainTriggersAndLogics;
		foreach (BrainTriggerAndLogic brainTriggerAndLogic in brainTriggersAndLogics)
		{
			if (brainTriggerAndLogic.Triggers != null)
			{
				BrainTrigger[] triggers = brainTriggerAndLogic.Triggers;
				foreach (BrainTrigger brainTrigger in triggers)
				{
					if (!LogicsByMemoryType.ContainsKey(brainTrigger.MemoryLogType))
					{
						LogicsByMemoryType.Add(brainTrigger.MemoryLogType, new List<BrainTriggerAndLogic>());
					}
					LogicsByMemoryType[brainTrigger.MemoryLogType].AddUnique(brainTriggerAndLogic);
					brainTrigger.MemoryLogic = MemoryManager.Instance.GetMemoryLogLogic(brainTrigger.MemoryLogType);
				}
			}
			if (brainTriggerAndLogic.Logic == null)
			{
				continue;
			}
			BrainLogicLine[] logic = brainTriggerAndLogic.Logic;
			foreach (BrainLogicLine brainLogicLine in logic)
			{
				if (brainLogicLine.Outcome != null)
				{
					brainLogicLine.Outcome.Processor = OutcomeManager.Instance.GetProcessor(brainLogicLine.Outcome);
				}
				if (brainLogicLine.ContextRequirement != null)
				{
					ContextRequirement[] contextRequirement = brainLogicLine.ContextRequirement;
					foreach (ContextRequirement contextRequirement2 in contextRequirement)
					{
						contextRequirement2.Evaluator = ContextEvaluationManager.Instance.GetEvaluator(contextRequirement2);
					}
				}
			}
		}
	}

	private void SetLogicLineIndentationsAndDuplicate()
	{
		if (BrainTriggersAndLogics == null)
		{
			return;
		}
		BrainTriggerAndLogic[] brainTriggersAndLogics = BrainTriggersAndLogics;
		foreach (BrainTriggerAndLogic brainTriggerAndLogic in brainTriggersAndLogics)
		{
			if (brainTriggerAndLogic.Logic == null)
			{
				continue;
			}
			brainTriggerAndLogic.ActionDuplicate = delegate
			{
				BrainTriggerAndLogicDuplicator.Duplicate(brainTriggerAndLogic);
				UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
			};
			BrainLogicManager.Instance.IndentLines(brainTriggerAndLogic.Logic);
		}
	}
}
