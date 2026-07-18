using Setting;

public class SetOutfitAction : UndoRedoAction
{
	public AssetCharacter Character;

	public ulong PreviousOutfitGUID;

	public ulong NewOutfitGUID;

	public override void Undo()
	{
		ChangeOutfit(PreviousOutfitGUID);
	}

	public override void Redo()
	{
		ChangeOutfit(NewOutfitGUID);
	}

	private void ChangeOutfit(ulong outfit)
	{
		OutfitManager.Instance.ChangeCurrentOutfit(Character, outfit);
		Settings.Get<Audio>().CharacterCreator.AudioOutfitSelect.Play();
		UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterOutfits.RefreshUI();
	}
}
