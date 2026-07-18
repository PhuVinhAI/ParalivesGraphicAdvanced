using System.Collections.Generic;
using UnityEngine;

public class UpdateDirtyItemStates : ParaSystemBase
{
	public override void Update()
	{
		foreach (var dirtyState in ItemManager.Instance.DirtyStates)
		{
			var (itemObjectRoot, num, itemStateEvent, _, fromLoad, dirtyLot) = dirtyState;
			if (itemObjectRoot.StateValues.ContainsKey(num))
			{
				float value = ((itemStateEvent == ItemStateEvent.OnEnter) ? itemObjectRoot.StateValues[num] : dirtyState.value);
				if (HouseholdManager.Instance.HasCurrentHousehold && itemStateEvent == ItemStateEvent.OnEnter)
				{
					value = ItemManager.Instance.EvaluateItemStateOverride(value, num, itemObjectRoot);
				}
				Process<EnableGameObjectBasedOnState, EnableGameObjectStateRule, EnableGameObjectStateSubRule>(itemObjectRoot, num, value, itemStateEvent, fromLoad, dirtyLot);
				Process<ChangeMeshBasedOnState, ChangeMeshStateRule, ChangeMeshStateSubRule>(itemObjectRoot, num, value, itemStateEvent, fromLoad, dirtyLot);
				Process<PlayAudioBasedOnState, PlayAudioStateRule, PlayAudioStateSubRule>(itemObjectRoot, num, value, itemStateEvent, fromLoad, dirtyLot);
				Process<SpawnParticlesBasedOnState, SpawnParticlesStateRule, SpawnParticlesStateSubRule>(itemObjectRoot, num, value, itemStateEvent, fromLoad, dirtyLot);
				Process<LerpBasedOnState, LerpStateRule, LerpStateSubRule>(itemObjectRoot, num, value, itemStateEvent, fromLoad, dirtyLot);
				Process<AnimateBasedOnState, AnimateStateRule, AnimateStateSubRule>(itemObjectRoot, num, value, itemStateEvent, fromLoad, dirtyLot);
				Process<ChangeShaderValueBasedOnState, ChangeShaderValueStateRule, ChangeShaderValueStateSubRule>(itemObjectRoot, num, value, itemStateEvent, fromLoad, dirtyLot);
				Process<ChangeTexturesBasedOnState, ChangeTexturesStateRule, ChangeTexturesStateSubRule>(itemObjectRoot, num, value, itemStateEvent, fromLoad, dirtyLot);
				Process<ChangeSurfacesBasedOnState, ChangeSurfacesStateRule, ChangeSurfacesStateSubRule>(itemObjectRoot, num, value, itemStateEvent, fromLoad, dirtyLot);
			}
		}
		ItemManager.Instance.DirtyStates.Clear();
	}

	private void Process<T, T2, T3>(ItemObjectRoot root, ulong stateGUID, float value, ItemStateEvent stateEvent = ItemStateEvent.OnEnter, bool fromLoad = false, bool dirtyLot = true) where T : ComponentBasedOnState<T2, T3> where T2 : ItemStateRule<T3> where T3 : ItemStateSubRule
	{
		List<Object> children = root.GetChildren<T>();
		if (children.Count == 0)
		{
			return;
		}
		foreach (ComponentBasedOnState<T2, T3> item in children)
		{
			item.Process(stateGUID, value, stateEvent, fromLoad, dirtyLot);
		}
	}
}
