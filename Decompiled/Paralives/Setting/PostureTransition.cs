using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PostureTransition
{
	public ulong GUID;

	public string DisplayName;

	public int DijkstraDistance = 1;

	[SettingItemReference(typeof(Actions), "AllPostures", true)]
	public ulong PostureA;

	[SettingItemReference(typeof(Actions), "AllPostures", true)]
	public ulong PostureB;

	[Header("From A to B")]
	public bool CanGoFromAToB = true;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[VisibilityBasedOnBoolField("CanGoFromAToB", true)]
	public ulong ActionFromAToB;

	[Header("From B to A")]
	public bool CanGoFromBToA = true;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[VisibilityBasedOnBoolField("CanGoFromBToA", true)]
	public ulong ActionFromBToA;
}
