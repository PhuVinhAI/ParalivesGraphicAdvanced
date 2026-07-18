using System.Collections.Generic;
using UnityEngine;

public class MovementRotationScaleWidget : WidgetVisual
{
	public AssetCharacterData CharacterData;

	public CharacterVisual CharacterVisual;

	public Transform AttachedTransform;

	public ItemCubeTransform CubeTransform;

	public ItemObjectRoot CurrentItemObjectRoot;

	public AssetLotData LotToChangeImpostorEntrance;

	public ItemObjectRoot ItemToChangeFastTravelDestination;

	public Transform TranslationTransform { get; set; }

	public Transform TranslationPlaneTransform { get; set; }

	public Transform RotationTransform { get; set; }

	public Transform ScaleTransform { get; set; }

	public List<MovementRotationScaleWidgetPart> WidgetParts { get; set; } = new List<MovementRotationScaleWidgetPart>();

	public Vector3 TranslationDirection { get; set; }

	public bool MovingOnPlane { get; set; }

	public Vector3 PlaneNormal { get; set; }

	public Vector3 PlaneNormalAlternate { get; set; }

	public Vector3 StartingPositionOnAxisLine { get; set; }

	public Vector3 AttachedScale { get; set; }

	public Vector3 InitialAttachedScale { get; set; }

	public Vector3 InitialPosition { get; set; }

	public Vector3 InitialLocalPosition { get; set; }

	public Quaternion InitialRotation { get; set; }

	public ZoneWallPlatformObject InitialFloorPlacedOn { get; set; }

	public bool InitialPlacedOnTerrain { get; set; }

	public bool IsMoving { get; set; }

	public bool IsRotating { get; set; }

	public bool IsScaling { get; set; }

	public Vector3 RotationMouseCursorPosition { get; set; }

	public Plane RotationPlane { get; set; }

	public WidgetAxes CurrentAxis { get; set; }

	public float AddedRotation { get; set; }

	public bool JustCreated { get; set; } = true;

	public bool IsHiddenUntilItemInPlacementNull { get; set; }

	public bool IsPlayerActivelyUsed
	{
		get
		{
			if (!IsMoving && !IsRotating)
			{
				return IsScaling;
			}
			return true;
		}
	}

	public override void ChangeVisibility(bool show)
	{
		Renderer[] componentsInChildren = TranslationTransform.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = show;
		}
		componentsInChildren = TranslationPlaneTransform.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = show;
		}
		componentsInChildren = RotationTransform.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = show;
		}
		componentsInChildren = ScaleTransform.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = show;
		}
	}
}
