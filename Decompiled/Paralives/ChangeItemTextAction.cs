public class ChangeItemTextAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public ulong TextGUID;

	public string OldText;

	public string NewText;

	public override void Undo()
	{
		SetText(OldText);
	}

	public override void Redo()
	{
		SetText(NewText);
	}

	private void SetText(string text)
	{
		Item.ItemTexts[TextGUID].Value = text;
		foreach (ItemObjectText child in Item.GetChildren<ItemObjectText>())
		{
			if (child.Item.GUID == TextGUID)
			{
				ItemManager.Instance.DirtyTexts.AddUnique(child);
			}
		}
	}
}
