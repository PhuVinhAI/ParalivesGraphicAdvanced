using UnityEngine;

public class CharacterMovedByStoryboard
{
	public bool IsCurrentlyMoved;

	public bool IsCurrentlyAnimated;

	public bool ShouldResetPositionIfCharacterIsNotAnimated;

	public bool IsOriginalPositionSet;

	public Vector3 OriginalPosition;

	public Quaternion OriginalRotation;
}
