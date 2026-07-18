using System.Collections.Generic;
using UnityEngine;

public class UpdateDrawSelectionBox : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.LiveMode)
		{
			return;
		}
		InputManager instance = InputManager.Instance;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		UIForm orNull = UI.GetOrNull<UIForm>(player.PlayerIndex);
		if ((orNull != null && orNull.IsVisible) || hybridPlayer.HasInputFieldFocused)
		{
			return;
		}
		bool flag = instance.IsPointerOverUI(player.PlayerIndex);
		float scaleFactor = hybridPlayer.UIManager.Canvas.scaleFactor;
		if (!player.IsDrawingSelectionBox)
		{
			if (!player.IsStartingToDrawSelectionBox)
			{
				if (hybridPlayer.ButtonConfirm.Down && !flag)
				{
					player.SelectionBox.min = Input.mousePosition / scaleFactor;
					player.SelectionBox.max = player.SelectionBox.min;
					player.IsStartingToDrawSelectionBox = true;
				}
			}
			else if (hybridPlayer.ButtonConfirm.Pressed)
			{
				player.SelectionBox.max = Input.mousePosition / scaleFactor;
				(float minX, float minY, float maxX, float maxY) selectionBoxBounds = player.GetSelectionBoxBounds();
				float item = selectionBoxBounds.minX;
				float item2 = selectionBoxBounds.minY;
				float item3 = selectionBoxBounds.maxX;
				float item4 = selectionBoxBounds.maxY;
				Rect rect = new Rect(item, item2, item3 - item, item4 - item2);
				if (rect.size.x + rect.size.y > 10f)
				{
					player.IsDrawingSelectionBox = true;
				}
			}
			else
			{
				player.IsStartingToDrawSelectionBox = false;
			}
		}
		else if (hybridPlayer.ButtonConfirm.Pressed)
		{
			player.SelectionBox.max = Input.mousePosition / scaleFactor;
		}
		else
		{
			player.IsDrawingSelectionBox = false;
			int num = 0;
			List<ulong> list = new List<ulong>();
			(float minX, float minY, float maxX, float maxY) selectionBoxBounds2 = player.GetSelectionBoxBounds();
			float item5 = selectionBoxBounds2.minX;
			float item6 = selectionBoxBounds2.minY;
			float item7 = selectionBoxBounds2.maxX;
			float item8 = selectionBoxBounds2.maxY;
			Rect rect2 = new Rect(item5, item6, item7 - item5, item8 - item6);
			foreach (KeyValuePair<ulong, CharacterVisual> loadedCharacterVisual in CharacterManager.Instance.LoadedCharacterVisuals)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(loadedCharacterVisual.Key);
				if (!loadedCharacterVisual.Value.IsVisible || characterByGUID.Data.IsDead || !characterByGUID.IsVisualLoaded)
				{
					continue;
				}
				if (rect2.Contains(Camera.main.WorldToScreenPoint(loadedCharacterVisual.Value.transform.position) / scaleFactor))
				{
					HouseholdManager instance2 = HouseholdManager.Instance;
					if (instance2.HasCurrentHousehold && instance2.CurrentHousehold.Data.Characters.Contains(loadedCharacterVisual.Key))
					{
						if (num == 0 && !InputManager.Shift)
						{
							CharacterManager.Instance.ClearCharacterSelection(player.PlayerIndex);
						}
						CharacterManager.Instance.AddSelectedCharacter(loadedCharacterVisual.Key, player.PlayerIndex);
						num++;
					}
					else if (player.IsInIntro)
					{
						AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(loadedCharacterVisual.Key);
						if (characterByGUID2 != null && characterByGUID2.IsPartOfTutorialHousehold)
						{
							list.Add(loadedCharacterVisual.Key);
						}
					}
					else
					{
						list.Add(loadedCharacterVisual.Key);
					}
				}
				if (list.Count <= 0 || (num <= 0 && !InputManager.Shift))
				{
					continue;
				}
				foreach (ulong item9 in list)
				{
					CharacterManager.Instance.AddSelectedCharacter(item9, player.PlayerIndex);
				}
			}
		}
		UISelectionBox uISelectionBox = UI.Get<UISelectionBox>(player.PlayerIndex);
		uISelectionBox.IsVisible = player.IsDrawingSelectionBox;
		if (player.IsDrawingSelectionBox)
		{
			var (num2, num3, num4, num5) = player.GetSelectionBoxBounds();
			uISelectionBox.SelectionBox.anchoredPosition = new Vector2(num2, num3);
			uISelectionBox.SelectionBox.sizeDelta = new Vector2(num4 - num2, num5 - num3);
		}
	}
}
