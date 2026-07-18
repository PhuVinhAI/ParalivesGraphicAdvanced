public class SetLifestageAction : UndoRedoAction
{
	public AssetCharacter Character;

	public float PreviousAge;

	public float NewAge;

	public override void Undo()
	{
		Character.Data.Age = PreviousAge;
		UpdateCharacter();
	}

	public override void Redo()
	{
		Character.Data.Age = NewAge;
		UpdateCharacter();
	}

	private void UpdateCharacter()
	{
		Character.IsSaveDirty = true;
		CharacterManager.Instance.RefreshCharacterLifestage(Character);
		PersonalityManager.Instance.RefreshLifestagePersonality(Character);
		UI.Get<UICharacterCreator>(0).UpdateUI(Character);
	}
}
