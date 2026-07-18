using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterMoveToItemLocator : ParaSystemBase
{
	public override void Update()
	{
		Actions actionSettings = Settings.Get<Actions>();
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.IsVisualLoaded)
			{
				continue;
			}
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID);
			if (!(loadedCharacterVisual == null) && !CharacterManager.Instance.IsCharacterInEdition(loadedCharacterVisual.CharacterGUID))
			{
				var (currentAction, currentInteraction) = FindRunningMoveToInteraction(assetCharacter.Data.CurrentInteractionsInQueue);
				if (currentAction != null)
				{
					DoMoveToForCharacter(assetCharacter, loadedCharacterVisual, currentInteraction, currentAction, actionSettings);
				}
			}
		}
	}

	public static (CurrentAction, AssetCharacterDataInteraction) FindRunningMoveToInteraction(List<AssetCharacterDataInteraction> interactions)
	{
		for (int i = 0; i < interactions.Count; i++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction = interactions[i];
			if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction.IsActionPerformedVisually && assetCharacterDataInteraction.MoveToItemLocatorData != null && assetCharacterDataInteraction.CurrentActionList != null && assetCharacterDataInteraction.CurrentActionListIndex < assetCharacterDataInteraction.CurrentActionList.Count)
			{
				CurrentAction currentAction = assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex];
				if (currentAction.Data.UpdatesMoveTo)
				{
					return (currentAction, assetCharacterDataInteraction);
				}
			}
		}
		return (null, null);
	}

	private void DoMoveToForCharacter(AssetCharacter characterAsset, CharacterVisual characterVisual, AssetCharacterDataInteraction currentInteraction, CurrentAction currentAction, Actions actionSettings)
	{
		MoveToItemLocatorData moveToItemLocatorData = currentInteraction.MoveToItemLocatorData;
		float num = (ParaTime.TotalMinutes - currentAction.StartParaTimeMinutes) / moveToItemLocatorData.Duration;
		if (num >= 1f)
		{
			currentInteraction.MoveToItemLocatorData = null;
			characterAsset.Data.Position = moveToItemLocatorData.TargetPosition;
		}
		else
		{
			Vector3 position = Vector3.Lerp(moveToItemLocatorData.StartPosition, moveToItemLocatorData.TargetPosition, num);
			characterAsset.Data.Position = position;
		}
	}
}
