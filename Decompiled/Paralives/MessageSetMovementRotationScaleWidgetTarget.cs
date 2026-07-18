using UnityEngine;

public class MessageSetMovementRotationScaleWidgetTarget : MessageBase
{
	public ItemObjectRoot OnTargetObject;

	public (Transform TargetTransform, ulong TargetCharacterGUID) OnTargetCharacter;

	public (Transform TargetTransform, CharacterVisual CharacterVisual) OnTargetCharacterVisual;

	public ItemCubeTransform OnItemCubeTransform;

	public AssetLotData LotToChangeImpostorEntrance;

	public ItemObjectRoot ItemToChangeFastTravelDestination;
}
