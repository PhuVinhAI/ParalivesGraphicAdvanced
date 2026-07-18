using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class StoryboardCharacter
{
	public ulong GUID;

	public ulong Character;

	public Vector3 CharacterPosition;

	public Quaternion CharacterRotation = Quaternion.identity;
}
