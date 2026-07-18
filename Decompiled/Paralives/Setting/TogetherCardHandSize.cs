using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class TogetherCardHandSize
{
	public ulong GUID;

	public string DisplayName;

	public int HandSize;

	[Header("Rules")]
	public ComparaisonOperator Rule;

	public float Value;
}
