using Setting;
using UnityEngine;

public class UpdateItemsTransparentVisualWidgets : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if ((player.State != GameStates.BuildMode && player.State != GameStates.Bulldozer && player.State != GameStates.LiveMode) || !ItemTransparentVisualManager.Instance.ShowTransparentItems)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		WidgetProfile widgetTransparentCube = Settings.Get<Widgets>().WidgetTransparentCube;
		ItemTransparentVisualManager instance = ItemTransparentVisualManager.Instance;
		if (hybridPlayer.ButtonConfirm.Down)
		{
			hybridPlayer.StartClickPosition = Input.mousePosition;
		}
		GameObject item = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true).gameObject;
		for (int num = instance.TransparentItems.Count - 1; num >= 0; num--)
		{
			ItemObjectRoot itemObjectRoot = instance.TransparentItems[num];
			if (itemObjectRoot == null)
			{
				instance.TransparentItems.RemoveAt(num);
			}
			else
			{
				WidgetVisual widgetVisual = null;
				if (instance.WidgetItemReference.ContainsKey(itemObjectRoot.InstanceID) && instance.WidgetItemReference[itemObjectRoot.InstanceID] != null)
				{
					widgetVisual = instance.WidgetItemReference[itemObjectRoot.InstanceID];
					widgetVisual?.gameObject.SetActive(itemObjectRoot.isActiveAndEnabled && player.State != GameStates.LiveMode);
					widgetVisual.GetComponent<MeshCollider>().enabled = itemObjectRoot.isActiveAndEnabled && player.State != GameStates.LiveMode;
				}
				else
				{
					widgetVisual = instance.CreateWidget(player.PlayerIndex, itemObjectRoot, widgetTransparentCube);
				}
				if (!(widgetVisual == null) && itemObjectRoot.isActiveAndEnabled && player.State != GameStates.LiveMode)
				{
					if (item == widgetVisual.gameObject && Vector2.Distance(hybridPlayer.StartClickPosition, Input.mousePosition) <= Settings.Get<FreeCamera>().MaxDistanceForClickThreshold)
					{
						if (player.State == GameStates.BuildMode)
						{
							if (player.ItemSelected == itemObjectRoot && hybridPlayer.ButtonConfirm.Down)
							{
								player.ItemStartingPlacement = itemObjectRoot;
							}
							else if (hybridPlayer.ButtonConfirm.Up)
							{
								player.ItemSelected = itemObjectRoot;
							}
						}
						else if (player.State == GameStates.Bulldozer)
						{
							SystemManager.Instance.RegisterMessage(new MessageDeleteItem
							{
								ItemToDelete = itemObjectRoot,
								PlayerIndex = player.PlayerIndex
							});
						}
					}
					if (widgetVisual.transform.position != itemObjectRoot.transform.position || widgetVisual.transform.eulerAngles != itemObjectRoot.transform.eulerAngles || widgetVisual.transform.localScale != itemObjectRoot.CubeTransform.FinalSize)
					{
						widgetVisual.transform.position = itemObjectRoot.transform.position;
						widgetVisual.transform.localScale = itemObjectRoot.CubeTransform.FinalSize;
						widgetVisual.transform.localEulerAngles = itemObjectRoot.transform.eulerAngles;
					}
				}
			}
		}
	}
}
