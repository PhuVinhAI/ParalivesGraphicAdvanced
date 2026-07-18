using System.Collections.Generic;

public class UndoRedoManager
{
	private static UndoRedoManager _instance;

	public int LastActedPlayer { get; set; }

	public bool LastIsUndo { get; set; }

	public bool HasUndo { get; set; }

	public static UndoRedoManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UndoRedoManager();
			}
			return _instance;
		}
	}

	public List<UndoRedoAction> Stack(int playerIndex)
	{
		return PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.UndoRedoStack;
	}

	public void AddAction(UndoRedoAction action, int playerIndex)
	{
		if (action.ActionID == -1)
		{
			action.ActionID = GenerateID(playerIndex);
		}
		action.SetPlayerIndex(playerIndex);
		Stack(playerIndex).Add(action);
		LastActedPlayer = playerIndex;
	}

	public void RemoveAction(UndoRedoAction action, int playerIndex)
	{
		Stack(playerIndex).Remove(action);
	}

	public void RemoveActionsByActionID<T>(int actionID, int playerIndex) where T : UndoRedoAction
	{
		List<UndoRedoAction> list = Stack(playerIndex);
		List<UndoRedoAction> list2 = new List<UndoRedoAction>();
		foreach (UndoRedoAction item in list)
		{
			if (item.ActionID == actionID && item.GetType() == typeof(T))
			{
				list2.Add(item);
			}
		}
		foreach (UndoRedoAction item2 in list2)
		{
			list.Remove(item2);
		}
	}

	public int GenerateID(int playerIndex)
	{
		UndoRedoConfiguration undoRedo = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.UndoRedo;
		undoRedo.LastCreatedID++;
		undoRedo.ClearActionsStartID = undoRedo.ActionCursor;
		undoRedo.ActionCursor = undoRedo.LastCreatedID + 1;
		undoRedo.ClearActionsEndID = undoRedo.LastCreatedID;
		return undoRedo.LastCreatedID;
	}

	public List<UndoRedoAction> GetActionsOfTypeByID<T>(int playerIndex, int actionID) where T : UndoRedoAction
	{
		List<UndoRedoAction> list = new List<UndoRedoAction>();
		foreach (UndoRedoAction item in Stack(playerIndex))
		{
			if (item.ActionID == actionID && item.GetType() == typeof(T))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public UndoRedoAction GetActionByID(int playerIndex, int actionID)
	{
		foreach (UndoRedoAction item in Stack(playerIndex))
		{
			if (item.ActionID == actionID)
			{
				return item;
			}
		}
		return null;
	}

	public int GetTargetActionID(int playerIndex, bool undo)
	{
		int actionCursor = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.UndoRedo.ActionCursor;
		int num = (undo ? int.MinValue : int.MaxValue);
		foreach (UndoRedoAction item in Stack(playerIndex))
		{
			if (undo)
			{
				if (item.ActionID > num && (actionCursor <= 0 || item.ActionID < actionCursor))
				{
					num = item.ActionID;
				}
			}
			else if (item.ActionID < num && actionCursor > 0 && item.ActionID >= actionCursor)
			{
				num = item.ActionID;
			}
		}
		return num;
	}

	public void UndoRedoActions(int playerIndex, int actionID, bool undo, bool changeMoney = true)
	{
		LastIsUndo = undo;
		HasUndo = true;
		foreach (UndoRedoAction item in Stack(playerIndex))
		{
			if (item.ActionID == actionID)
			{
				if (undo)
				{
					item.Undo();
				}
				else
				{
					item.Redo();
				}
				if (item.MoneyChange != 0 && changeMoney)
				{
					MoneyManager.Instance.ChangeMoney(item.MoneyChange * ((!undo) ? 1 : (-1)), playerIndex, "UndoRedoActions", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UndoRedo\\UndoRedoManager.cs", 116);
				}
			}
		}
	}

	public void ClearStackAfterID(int playerIndex, int cursorID)
	{
		UndoRedoConfiguration undoRedo = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.UndoRedo;
		undoRedo.ClearActionsEndID = undoRedo.LastCreatedID;
		undoRedo.ClearActionsStartID = cursorID;
	}

	public void ClearStack(int playerIndex)
	{
		UndoRedoConfiguration undoRedo = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.UndoRedo;
		Stack(playerIndex).Clear();
		undoRedo.ActionCursor = 0;
		undoRedo.ClearActionsEndID = 0;
		undoRedo.ClearActionsStartID = 0;
		undoRedo.LastCreatedID = 0;
	}

	public void CleanupActionsBetweenIDs(int playerIndex, int start, int end)
	{
		List<UndoRedoAction> list = new List<UndoRedoAction>();
		foreach (UndoRedoAction item in Stack(playerIndex))
		{
			if (item.ActionID >= start && item.ActionID < end)
			{
				item.Cleanup();
				list.Add(item);
			}
		}
		foreach (UndoRedoAction item2 in list)
		{
			Stack(playerIndex).Remove(item2);
		}
	}
}
