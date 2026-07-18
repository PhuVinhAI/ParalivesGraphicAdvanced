using UnityEngine;

public class UpdateOpenSettingReferenceSearchPopup : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		if (hybridPlayer.IsUsingGamePad || !Input.GetKeyDown(KeyCode.F12) || (!Application.isEditor && !InputManager.ControlOrCommand))
		{
			return;
		}
		UIListItemBase[] array = Object.FindObjectsOfType<UIListItemBase>(includeInactive: false);
		foreach (UIListItemBase uIListItemBase in array)
		{
			if (RectTransformUtility.RectangleContainsScreenPoint(uIListItemBase.GetComponent<RectTransform>(), Input.mousePosition, hybridPlayer.UIManager.GetComponent<Canvas>().worldCamera))
			{
				uIListItemBase.OnF12SearchReferences();
			}
		}
	}
}
