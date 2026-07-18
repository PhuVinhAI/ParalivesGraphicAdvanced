public class UpdateCharacterHeight : ParaSystemBase
{
	public override void Update()
	{
		foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(character2.GUID);
			if (character == null || character.IsDummy || character.DoNotLoadVisual || !character.IsVisualLoaded || character.Data.IsDeadOrTakenAway || character.Visual == null || character.Visual.Data == null)
			{
				continue;
			}
			AssetCharacterVisualData data = character.Visual.Data;
			if (!data.HasComputedCharacterHeightOnce)
			{
				CharacterHeightManager.Instance.ResetHeight(character.Visual.GUID);
				data.HasComputedCharacterHeightOnce = true;
				character.Visual.IsSaveDirty = true;
			}
			if (data.CharacterHeight == -1f)
			{
				data.CharacterHeight = 0f;
				if (!CharacterHeightManager.Instance.IsWaiting(character2.GUID))
				{
					CharacterHeightManager.Instance.ClearHeight(character2.GUID);
				}
			}
			if (CharacterHeightManager.Instance.GetHeight(character2.GUID) == 0f && data.CharacterHeight > 0f)
			{
				CharacterHeightManager.Instance.SetHeight(character2.GUID, data.CharacterHeight);
			}
			if (data.CharacterHeight == 0f)
			{
				float height = CharacterHeightManager.Instance.GetHeight(character2.GUID);
				if (height == 0f && !CharacterHeightManager.Instance.IsWaiting(character2.GUID))
				{
					CharacterHeightManager.Instance.StartGettingHeight(character2.GUID);
				}
				else
				{
					data.CharacterHeight = height;
				}
			}
		}
	}
}
