using System.Collections.Generic;
using Setting;

public class StartCharacterAnimationsBasedOnCurrentActions : ParaSystemBase
{
	public override void Update()
	{
		Actions actions = Settings.Get<Actions>();
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.IsVisualLoaded)
			{
				continue;
			}
			List<AssetCharacterDataInteraction> currentInteractionsInQueue = assetCharacter.Data.CurrentInteractionsInQueue;
			for (int j = 0; j < currentInteractionsInQueue.Count; j++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[j];
				if (assetCharacterDataInteraction.State != AssetCharacterDataInteractionState.Running || !assetCharacterDataInteraction.IsActionPerformedVisually || assetCharacterDataInteraction.CurrentActionList == null || assetCharacterDataInteraction.CurrentActionListIndex >= assetCharacterDataInteraction.CurrentActionList.Count)
				{
					continue;
				}
				CurrentAction currentAction = assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex];
				if (!currentAction.Data.AnimationWasInited && currentAction.State == AssetCharacterDataCurrentActionState.Running)
				{
					currentAction.Data.AnimationWasInited = true;
					ActionUnit actionByGUID = actions.GetActionByGUID(assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex].ActionSettingGUID);
					if (actionByGUID.Animation != 0)
					{
						assetCharacterDataInteraction.AnimationContainerPlayingData = new AnimationContainerPlayingData
						{
							RootAnimationUnitGUID = actionByGUID.Animation
						};
					}
				}
			}
		}
	}
}
