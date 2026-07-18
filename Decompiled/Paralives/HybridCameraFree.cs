using Setting;
using UnityEngine;

public class HybridCameraFree : MonoBehaviour
{
	public Transform CameraContainer;

	public Transform LookTarget;

	public Transform CameraTransform;

	public float Distance;

	public float XAngleRatio;

	public float CurrentExtraLookUpRatio;

	[HideInInspector]
	public float TargetDistance;

	[HideInInspector]
	public float TargetDistanceSpeed;

	[HideInInspector]
	public bool IsMouseDraggingView;

	[HideInInspector]
	public Vector3 MouseDragStartPosition;

	[HideInInspector]
	public Vector3 MouseDragStartLookTargetHeight;

	[HideInInspector]
	public Vector2 CurrentEdgeScrollingMovement;

	public float CurrentFieldOfView { get; set; }

	public Vector3 PositionBeforeSpecialLot { get; set; } = Vector3.zero;

	public float DistanceRatio
	{
		get
		{
			FreeCamera freeCamera = Settings.Get<FreeCamera>();
			return Distance.GetRatio(freeCamera.MinZoomDistance, freeCamera.MaxZoomDistance);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(LookTarget.position, 0.5f);
		Gizmos.DrawRay(LookTarget.position, LookTarget.position - (LookTarget.position - new Vector3(0f, -1000f, 0f)));
	}

	public void ConvertRatio(bool toPhotoMode)
	{
		FreeCamera freeCamera = Settings.Get<FreeCamera>();
		float time = (Distance - freeCamera.MinZoomDistance) / (freeCamera.MaxZoomDistance - freeCamera.MinZoomDistance);
		float num = freeCamera.MinLookAngleByDistance.Evaluate(time) * (freeCamera.EndMinAnglePhotoMode - freeCamera.StartMinAnglePhotoMode);
		float num2 = freeCamera.MinLookAngleByDistance.Evaluate(time) * (freeCamera.EndMinAngle - freeCamera.StartMinAngle);
		float num3 = freeCamera.StartMinAnglePhotoMode + num;
		float num4 = freeCamera.StartMinAngle + num2;
		if (toPhotoMode)
		{
			float value = num4 + XAngleRatio * (freeCamera.MaxAngle - num4);
			XAngleRatio = Mathf.InverseLerp(num3, freeCamera.MaxAnglePhotoMode, value);
		}
		else
		{
			float value2 = num3 + XAngleRatio * (freeCamera.MaxAnglePhotoMode - num3);
			XAngleRatio = Mathf.InverseLerp(num4, freeCamera.MaxAngle, value2);
		}
	}

	public void ZoomTo(Vector3 position, float zoomRatioWanted = 0.0375f)
	{
		if (!float.IsNaN(position.x) && !float.IsNaN(position.y) && !float.IsNaN(position.z))
		{
			FreeCamera freeCamera = Settings.Get<FreeCamera>();
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
			hybridPlayer.Player.CameraCurrentCharacterFollowTarget = 0uL;
			hybridPlayer.HybridCamera.FreeCamera.LookTarget.position = position;
			hybridPlayer.HybridCamera.FreeCamera.TargetDistance = zoomRatioWanted * freeCamera.MaxZoomDistance + (1f - zoomRatioWanted) * freeCamera.MinZoomDistance;
		}
	}
}
