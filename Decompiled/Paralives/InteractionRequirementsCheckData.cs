using System;

[Serializable]
public struct InteractionRequirementsCheckData
{
	public int ItemInstanceID;

	public ulong CharacterGUID;

	public ulong OtherCharactersGUID;

	public ulong LotGUID;

	public ulong OwnerCharacterGUID;

	public override string ToString()
	{
		return $"ItemInstanceID: {ItemInstanceID}\n" + $"CharacterGUID: {CharacterGUID}\n" + $"OtherCharactersGUID: {OtherCharactersGUID}\n" + $"LotGUID: {LotGUID}\n";
	}
}
