using UnityEngine;

public struct AnimationItem(ulong bodyLocatorGUID, ulong itemCatalogueGUID, GameObject itemObject, Vector3 offsetTowardCharacterRotation, Vector3 rotationOffset)
{
	public ulong BodyLocatorGUID = bodyLocatorGUID;

	public ulong ItemCatalogueGUID = itemCatalogueGUID;

	public GameObject ItemObject = itemObject;

	public Vector3 OffsetTowardCharacterRotation = offsetTowardCharacterRotation;

	public Vector3 RotationOffset = rotationOffset;
}
