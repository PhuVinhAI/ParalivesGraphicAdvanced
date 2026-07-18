using System;
using System.Collections.Generic;

public class AuraManager
{
	private static readonly Lazy<AuraManager> lazy = new Lazy<AuraManager>(() => new AuraManager());

	public Dictionary<ItemObjectRoot, List<ulong>> ItemsWithActiveAuras = new Dictionary<ItemObjectRoot, List<ulong>>();

	public Dictionary<AssetCharacter, List<ulong>> CharactersWithActiveAuras = new Dictionary<AssetCharacter, List<ulong>>();

	public static AuraManager Instance => lazy.Value;

	public void OnUnloadGame()
	{
		ItemsWithActiveAuras.Clear();
		CharactersWithActiveAuras.Clear();
	}
}
