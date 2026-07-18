using System.Collections.Generic;
using Setting;
using UnityEngine;

public class HasBeenDoingAnyInteractionForTimeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		List<ulong> list = new List<ulong>();
		if (requirement.InteractionGroupToIgnore != 0L)
		{
			InteractionGroup interactionGroupByGUID = Settings.Get<Interactions>().GetInteractionGroupByGUID(requirement.InteractionGroupToIgnore);
			if (interactionGroupByGUID != null)
			{
				InteractionGroupItem[] childrenInteractionAndGroups = interactionGroupByGUID.ChildrenInteractionAndGroups;
				foreach (InteractionGroupItem interactionGroupItem in childrenInteractionAndGroups)
				{
					if (interactionGroupItem.Type == InteractionItemType.Interaction)
					{
						list.Add(interactionGroupItem.Interaction);
					}
				}
			}
		}
		Dictionary<ulong, float> dictionary = new Dictionary<ulong, float>();
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Interaction)
			{
				if (assetCharacterMemoryLogSaveData.EndTime < ParaTime.TotalMinutes - requirement.MinutesValue)
				{
					break;
				}
				if (!list.Contains(assetCharacterMemoryLogSaveData.Data.InteractionGUID))
				{
					if (!dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.InteractionGUID))
					{
						dictionary.Add(assetCharacterMemoryLogSaveData.Data.InteractionGUID, 0f);
					}
					dictionary[assetCharacterMemoryLogSaveData.Data.InteractionGUID] += assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(ParaTime.TotalMinutes - requirement.MinutesValue, assetCharacterMemoryLogSaveData.StartTime);
				}
			}
		}
		float num2 = 0f;
		foreach (KeyValuePair<ulong, float> item in dictionary)
		{
			if (item.Value > num2)
			{
				num2 = item.Value;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num2, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Has been doing the same interaction for " + requirement.Rule.ToString() + " " + FormatService.GetElapsedTimeFromMinutes(requirement.Value) + " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.MinutesValue);
	}
}
