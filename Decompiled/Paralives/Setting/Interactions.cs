using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Interactions : SettingBase
{
	[GenerateDuplicationAPI("")]
	public InteractionUnit[] AllInteractions;

	public InteractionGroup[] InteractionGroups;

	[Header("Interactions other than those on items")]
	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong FloorInteractions;

	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong SelfCharacterInteractions;

	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong OtherCharacterInteractions;

	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong GroupOf2InsideCharacterInteractions;

	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong GroupInsideCharacterInteractions;

	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong GroupOutsideCharacterInteractions;

	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong DefaultHangoutInteraction;

	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong SitHereInteraction;

	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong GoHomeInteraction;

	[Header("UI")]
	[AssetInspector(AssetType.Texture)]
	public ulong DefaultInteractionQueueIcon;

	[Header("Interaction Usability Rules")]
	public bool EnableGlobalInteractionUsabilityRules = true;

	[Tooltip("These will only be taken into account if they apply")]
	[IgnoreGenerateSettingAPI]
	public GlobalUsabilityRule[] GlobalUsabilityRules;

	public bool EnableNeedsCriticalUsabilityRule = true;

	[Tooltip("This is taken into account if CanPerformIfNeedsAreCritical is unchecked on interactions")]
	public InteractionUsabilityRule NeedsCriticalUsabilityRule;

	[Header("Global Interactions")]
	[Tooltip("Global Interaction that will be injected to any item that complies with their context requirement")]
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public UlongAndGuid[] GlobalInteractions;

	[Header("Debug")]
	public bool EnableFeatureCheckRequirementsOnStartInteraction;

	public bool EnableFeatureCheckRequirementsOnRunningInteraction;

	public InteractionUnit GetInteractionByGUID(ulong interactionGUID)
	{
		InteractionUnit[] allInteractions = AllInteractions;
		foreach (InteractionUnit interactionUnit in allInteractions)
		{
			if (interactionUnit.GUID == interactionGUID)
			{
				return interactionUnit;
			}
		}
		return null;
	}

	public InteractionGroup GetInteractionGroupByGUID(ulong interactionGroupGUID)
	{
		InteractionGroup[] interactionGroups = InteractionGroups;
		foreach (InteractionGroup interactionGroup in interactionGroups)
		{
			if (interactionGroup.GUID == interactionGroupGUID)
			{
				return interactionGroup;
			}
		}
		return null;
	}

	public void GetAllChildrenInteractionsOfGroup(List<ulong> interactionList, ulong groupGUID)
	{
		InteractionGroup interactionGroupByGUID = GetInteractionGroupByGUID(groupGUID);
		if (interactionGroupByGUID == null)
		{
			return;
		}
		InteractionGroupItem[] childrenInteractionAndGroups = interactionGroupByGUID.ChildrenInteractionAndGroups;
		foreach (InteractionGroupItem interactionGroupItem in childrenInteractionAndGroups)
		{
			if (interactionGroupItem.Type == InteractionItemType.Interaction)
			{
				interactionList.Add(interactionGroupItem.Interaction);
			}
			else if (interactionGroupItem.Type == InteractionItemType.Group)
			{
				GetAllChildrenInteractionsOfGroup(interactionList, interactionGroupItem.Group);
			}
		}
	}

	public override void Start()
	{
		SetCallbacks();
	}

	public override void UpdateWhenDirty()
	{
		SetCallbacks();
	}

	private void SetCallbacks()
	{
		InteractionUnit[] allInteractions = AllInteractions;
		foreach (InteractionUnit interaction in allInteractions)
		{
			interaction.ActionDuplicate = delegate
			{
				InteractionUnitDuplicator.Duplicate(interaction);
				UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
			};
		}
	}
}
