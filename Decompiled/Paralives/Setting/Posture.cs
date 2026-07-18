using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Posture
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModel;

	[Header("Default Posture Animation")]
	[SettingItemReference(typeof(Animations), "AllAnimations", true)]
	public ulong DefaultAnimationToPlayInThisPosture;

	public int DijkstraTentativeDistance { get; set; }

	public bool DijkstraWasVisited { get; set; }

	public Posture DijkstraParentNode { get; set; }

	public ulong DijkstraEdgeActionGUID { get; set; }
}
