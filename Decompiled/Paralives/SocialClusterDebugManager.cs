using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class SocialClusterDebugManager : MonoBehaviour
{
	public ulong DisplayedSocialClusterGuid;

	public ulong DisplayedSocialGroupGuid;

	private bool _placementGizmosCreated;

	private LineRenderer _roomPolygoneLineRenderer;

	private LineRenderer _socialTargetLineRenderer;

	public List<SocialClusterDebugPositionGizmos> _gizmos = new List<SocialClusterDebugPositionGizmos>();

	public static SocialClusterDebugManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public void ClearGizmos()
	{
		ClearPlacementGizmos();
		ClearRoomPolygoneAndTargetGizmos();
	}

	public void ClearPlacementGizmos()
	{
		_placementGizmosCreated = false;
		foreach (SocialClusterDebugPositionGizmos gizmo in _gizmos)
		{
			Object.Destroy(gizmo._meshRenderer.sharedMaterial);
			Object.Destroy(gizmo.gameObject);
		}
		_gizmos.Clear();
	}

	public void ClearRoomPolygoneAndTargetGizmos()
	{
		if (_roomPolygoneLineRenderer != null)
		{
			Object.Destroy(_roomPolygoneLineRenderer);
		}
		if (_socialTargetLineRenderer != null)
		{
			Object.Destroy(_socialTargetLineRenderer);
		}
		_roomPolygoneLineRenderer = null;
		_socialTargetLineRenderer = null;
	}

	public void ShowGizmos(SocialGroup displayedSocialGroup, SocialGroup.SocialGroupCluster socialGroupCluster)
	{
		DisplayedSocialClusterGuid = socialGroupCluster.GUID;
		DisplayedSocialGroupGuid = displayedSocialGroup.GUID;
		ClearGizmos();
		UpdateGizmos();
	}

	public void UpdateGizmos()
	{
		SocialClusters socialClusters = Settings.Get<SocialClusters>();
		if (_placementGizmosCreated && !socialClusters.EnableSocialClusterDebug)
		{
			ClearPlacementGizmos();
		}
		if (!socialClusters.EnableSocialClusterDebug)
		{
			ClearRoomPolygoneAndTargetGizmos();
		}
		var (socialGroup, socialGroupCluster) = SocialGroupManager.Instance.GetSocialGroupCluster(DisplayedSocialGroupGuid, DisplayedSocialClusterGuid);
		if (socialGroupCluster == null || socialGroup == null)
		{
			ClearGizmos();
		}
		else
		{
			if ((socialGroupCluster.CurrentStatus != SocialGroup.ClusterStatus.Forming && socialGroupCluster.CurrentStatus != SocialGroup.ClusterStatus.Active) || !SocialGroupManager.SocialClusterOutputs.TryGetValue(DisplayedSocialClusterGuid, out var socialClusterOutput))
			{
				return;
			}
			if (_roomPolygoneLineRenderer == null && socialClusters.EnableSocialClusterDebug)
			{
				List<Vector3> points = socialClusterOutput.Environment.RoomPolygon.Select((Vector2 p) => new Vector3(p.x, socialClusterOutput.Environment.SocialTargetPosition.y + 1.7f, p.y)).ToList();
				_roomPolygoneLineRenderer = GizmosManager.Instance.DrawPoints(points, Color.green, loop: true);
				_socialTargetLineRenderer = GizmosManager.Instance.DrawLineAndReturn(socialClusterOutput.Environment.SocialTargetPosition + Vector3.up * 0.1f, socialClusterOutput.Environment.SocialTargetPosition + Vector3.up * 2f, Color.cyan, 0.1f);
			}
			if (_placementGizmosCreated || !socialClusters.EnableSocialClusterDebug)
			{
				return;
			}
			_placementGizmosCreated = true;
			foreach (SocialClusterPositionScores item in socialClusterOutput.CandidateScored)
			{
				SocialClusterDebugPositionGizmos socialClusterDebugPositionGizmos = SocialClusterDebugPositionGizmos.CreateGizmos(item, socialClusterOutput.Parameters);
				socialClusterDebugPositionGizmos.transform.SetParent(base.transform);
				_gizmos.Add(socialClusterDebugPositionGizmos);
			}
		}
	}

	public void OnMouseButtonDown()
	{
		UnityLayersManager.GameObjectsLayers gameObjects = UnityLayersManager.Instance.GameObjects;
		foreach (SocialClusterDebugPositionGizmos gizmo in _gizmos)
		{
			gizmo.gameObject.layer = gameObjects.SuperRaycast;
		}
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo, 100f, 1 << gameObjects.SuperRaycast))
		{
			SocialClusterDebugPositionGizmos socialClusterDebugPositionGizmos = _gizmos.FirstOrDefault((SocialClusterDebugPositionGizmos g) => g.gameObject == hitInfo.collider.gameObject);
			if (socialClusterDebugPositionGizmos != null)
			{
				socialClusterDebugPositionGizmos.LogScore();
			}
		}
		foreach (SocialClusterDebugPositionGizmos gizmo2 in _gizmos)
		{
			gizmo2.gameObject.layer = gameObjects.IgnoreRaycast;
		}
	}
}
