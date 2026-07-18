public class MessageDeleteItem : MessageBase
{
	public bool CombineWithLastUndoRedo;

	public ItemObjectRoot ItemToDelete;

	public bool GiveMoney = true;

	public int UndoRedoActionId = -1;

	public bool GenerateUndoRedo = true;

	public bool WriteMemory = true;

	public bool PlayAudio = true;
}
