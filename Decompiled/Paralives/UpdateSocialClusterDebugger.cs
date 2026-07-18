using Setting;
using UnityEngine;

public class UpdateSocialClusterDebugger : ParaSystemBase
{
	public override void Update()
	{
		Player player = PlayerManager.Instance.HybridPlayer1.Player;
		SocialClusterDebugManager instance = SocialClusterDebugManager.Instance;
		SocialClusters socialClusters = Settings.Get<SocialClusters>();
		var (displayedSocialGroup, socialGroupCluster) = FindSelectedSocialClusterGuid();
		if (socialGroupCluster == null || !socialClusters.EnableSocialClusterDebug)
		{
			if (instance.DisplayedSocialClusterGuid != 0L)
			{
				instance.ClearGizmos();
			}
			instance.DisplayedSocialClusterGuid = 0uL;
			return;
		}
		if (instance.DisplayedSocialClusterGuid != socialGroupCluster.GUID)
		{
			instance.ShowGizmos(displayedSocialGroup, socialGroupCluster);
		}
		else
		{
			instance.UpdateGizmos();
		}
		if (!InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && Input.GetMouseButtonDown(0))
		{
			instance.OnMouseButtonDown();
		}
		float num = 0f;
		float num2 = float.MaxValue;
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[0].GetSelectedCharacterGUID();
		foreach (SocialClusterDebugPositionGizmos gizmo in SocialClusterDebugManager.Instance._gizmos)
		{
			float num3 = 0f;
			num3 = ((PlayerManager.Instance.Players[0].SelectedCharactersGUID.Count != 1) ? gizmo.GetScore(gizmo._scoredPosition.PositionScores, SocialClusterDebugPositionGizmos.CurrentShownPositionScore) : gizmo.GetScore(selectedCharacterGUID, SocialClusterDebugPositionGizmos.CurrentShownCharacterScore));
			if (num3 > num)
			{
				num = num3;
			}
			if (num3 < num2)
			{
				num2 = num3;
			}
		}
		foreach (SocialClusterDebugPositionGizmos gizmo2 in SocialClusterDebugManager.Instance._gizmos)
		{
			float num4 = 0f;
			num4 = ((PlayerManager.Instance.Players[0].SelectedCharactersGUID.Count != 1) ? gizmo2.GetScore(gizmo2._scoredPosition.PositionScores, SocialClusterDebugPositionGizmos.CurrentShownPositionScore) : gizmo2.GetScore(selectedCharacterGUID, SocialClusterDebugPositionGizmos.CurrentShownCharacterScore));
			float normalizedScore = (num4 - num2) / (num - num2);
			if (num2 == num)
			{
				normalizedScore = 0.5f;
			}
			gizmo2.ShowScore(normalizedScore);
		}
	}

	private (SocialGroup, SocialGroup.SocialGroupCluster) FindSelectedSocialClusterGuid()
	{
		foreach (ulong item in PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			if (characterByGUID == null)
			{
				continue;
			}
			foreach (AssetCharacterDataInteraction item2 in characterByGUID.Data.CurrentInteractionsInQueue)
			{
				if (item2.State == AssetCharacterDataInteractionState.Running)
				{
					var (socialGroup, socialGroupCluster) = SocialGroupManager.Instance.GetSocialGroupCluster(item2.SocialGroupGUID, item2.SocialGroupClusterGUID);
					if (socialGroup != null && socialGroupCluster != null)
					{
						return (socialGroup, socialGroupCluster);
					}
				}
			}
		}
		return (null, null);
	}
}
