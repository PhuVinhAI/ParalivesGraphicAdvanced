using Setting;
using Unity.Mathematics;
using UnityEngine;

public class PlaneCastService
{
	public static float3 GetXZPlanePosition(int playerIndex, ulong lotGUID)
	{
		return GetXZPlanePosition(playerIndex, Input.mousePosition, lotGUID);
	}

	public static float3 GetXZPlanePosition(int playerIndex, Vector3 inputPosition, ulong lotGUID, int currentFloorLayer = 0, int currentCluster = -1)
	{
		return GetXZPlanePosition(playerIndex, inputPosition, Vector3.zero, lotGUID, currentFloorLayer, currentCluster);
	}

	public static float3 GetXZPlanePosition(int playerIndex, Vector3 inputPosition, Vector3 inPoint, ulong lotGUID, int currentFloorLayer = 0, int currentCluster = -1)
	{
		PlayerManager instance = PlayerManager.Instance;
		Plane plane = new Plane(Vector3.up, inPoint + new Vector3(0f, (float)WallHeightManager.Instance.GetFloorHeight(lotGUID, currentCluster, currentFloorLayer) * Settings.Get<Wall>().StepHeight, 0f));
		Ray ray = instance.GetHybridPlayer(playerIndex).HybridCamera.Camera.ScreenPointToRay(inputPosition);
		float enter = 0f;
		float3 result = default(float3);
		if (plane.Raycast(ray, out enter))
		{
			return ray.GetPoint(enter);
		}
		return result;
	}

	public static float3 GetPlanePosition(Plane plane, Vector3 rayOffset = default(Vector3))
	{
		return GetPlanePosition(plane, Input.mousePosition, rayOffset);
	}

	public static float3 GetPlanePosition(Plane plane, Vector3 point, Vector3 rayOffset = default(Vector3))
	{
		Ray ray = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.ScreenPointToRay(point);
		ray.origin += rayOffset;
		float enter = 0f;
		float3 result = default(float3);
		if (plane.Raycast(ray, out enter))
		{
			return ray.GetPoint(enter);
		}
		return result;
	}
}
