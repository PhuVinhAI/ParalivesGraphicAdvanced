using System.Collections.Generic;
using System.Text;
using Setting;
using UnityEngine;
using UnityEngine.AI;

public class ItemObjectNavMeshLink : ItemObjectComponent
{
	public string StartPointName;

	public string EndPointName;

	public bool IsBidirectional;

	public NavMeshLinkType NavMeshLinkType;

	private bool _isDirty;

	public ItemObject EndPoint { get; private set; }

	public ItemObject StartPoint { get; private set; }

	public NavMeshLink Link { get; private set; }

	public void SetDirty()
	{
		_isDirty = true;
	}

	private void Awake()
	{
		base.CubeTransform = GetComponent<ItemCubeTransform>();
		Link = base.gameObject.GetOrAddComponent<NavMeshLink>();
	}

	private void OnDisable()
	{
		PathfindingManager.Instance.UnregisterNavMeshLink(this);
	}

	private void Start()
	{
		PathfindingManager.Instance.RegisterNavMeshLink(this);
		StartPoint = base.Item.FindChildByName(StartPointName);
		EndPoint = base.Item.FindChildByName(EndPointName);
		Link.width = 0.0001f;
		Link.bidirectional = IsBidirectional;
		Link.area = UnityLayersManager.Instance.NavmeshArea.Stairs;
	}

	private void Update()
	{
		if (_isDirty)
		{
			_isDirty = false;
		}
	}

	public void UpdateLink(bool debugLog = false)
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		if (StartPoint == null || EndPoint == null)
		{
			Link.startPoint = Vector3.zero;
			Link.endPoint = Vector3.zero;
			Link.enabled = false;
			if (debugLog)
			{
				Debug.Log("Cannot update NavMeshLink on item " + base.Item.name + " because StartPoint or EndPoint is null.", this);
			}
			return;
		}
		Link.enabled = true;
		Quaternion quaternion = Quaternion.Inverse(base.transform.rotation);
		Link.startPoint = quaternion * (StartPoint.transform.position - base.transform.position);
		Link.endPoint = quaternion * (EndPoint.transform.position - base.transform.position);
		Vector3 vector;
		Vector3 vector2;
		if (Mathf.Abs(StartPoint.transform.position.DistanceXZ(EndPoint.transform.position)) < 0.001f)
		{
			vector = base.transform.forward;
			vector2 = -base.transform.forward;
		}
		else
		{
			vector = Link.startPoint;
			vector.y = 0f;
			vector.Normalize();
			vector2 = Link.endPoint;
			vector2.y = 0f;
			vector2.Normalize();
		}
		NavMeshBuildSettings settingsByIndex = NavMesh.GetSettingsByIndex(0);
		float maxDistanceXZ = 0.3f;
		float maxYDistance = 0.25f;
		switch (NavMeshLinkType)
		{
		case NavMeshLinkType.Ladder:
			Link.startPoint += vector * characterLocomotion.DistanceFromLadderBottom;
			Link.endPoint += vector2 * characterLocomotion.DistanceFromLadderTop;
			break;
		case NavMeshLinkType.Stairs:
		{
			Vector3 testWorldPosition = StartPoint.transform.position + base.transform.rotation * vector * 2.5f * settingsByIndex.agentRadius;
			var (flag, startPoint) = PathfindingManager.GetNearestPathableNavmeshLinkLocalPosition(base.transform, testWorldPosition, maxDistanceXZ, maxYDistance, debugLog);
			if (flag)
			{
				Link.startPoint = startPoint - base.transform.rotation * vector * 0.25f * settingsByIndex.agentRadius;
				Vector3 testWorldPosition2 = EndPoint.transform.position + base.transform.rotation * vector2 * 2.5f * settingsByIndex.agentRadius;
				var (flag2, endPoint) = PathfindingManager.GetNearestPathableNavmeshLinkLocalPosition(base.transform, testWorldPosition2, maxDistanceXZ, maxYDistance, debugLog);
				if (flag2)
				{
					Link.endPoint = endPoint - base.transform.rotation * vector2 * 0.25f * settingsByIndex.agentRadius;
					if (flag && flag2)
					{
						Link.UpdateLink();
						if (debugLog)
						{
							Debug.Log(base.transform.name + " - Link start point adjusted", this);
						}
					}
					break;
				}
				Link.enabled = false;
				if (debugLog)
				{
					Debug.Log(base.transform.name + " - Could not find valid end point", this);
				}
				return;
			}
			Link.enabled = false;
			if (debugLog)
			{
				Debug.Log(base.transform.name + " - Could not find valid start point", this);
			}
			return;
		}
		case NavMeshLinkType.WalkSpecial:
			var (flag, startPoint) = PathfindingManager.GetNearestPathableNavmeshLinkLocalPosition(base.transform, StartPoint.transform.position, maxDistanceXZ, maxYDistance, debugLog);
			if (flag)
			{
				Link.startPoint = startPoint;
				var (flag2, endPoint) = PathfindingManager.GetNearestPathableNavmeshLinkLocalPosition(base.transform, EndPoint.transform.position, maxDistanceXZ, maxYDistance, debugLog);
				if (flag2)
				{
					Link.endPoint = endPoint;
					break;
				}
				Link.enabled = false;
				if (debugLog)
				{
					Debug.Log(base.transform.name + " - Could not find valid end point", this);
				}
				return;
			}
			Link.enabled = false;
			if (debugLog)
			{
				Debug.Log(base.transform.name + " - Could not find valid start point", this);
			}
			return;
		}
		Link.UpdateLink();
	}

	private void OnDrawGizmos()
	{
		if (!(StartPoint == null) && !(EndPoint == null))
		{
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(StartPoint.transform.position, 0.1f);
			Gizmos.color = Color.blue;
			Gizmos.DrawSphere(EndPoint.transform.position, 0.1f);
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectNavMeshLink:");
		yaml.AppendLine(" StartPointName:" + StartPointName);
		yaml.AppendLine(" EndPointName:" + EndPointName);
		yaml.AppendLine(" IsBidirectional:" + IsBidirectional);
		yaml.AppendLine(" NavMeshLinkType:" + NavMeshLinkType);
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			switch (text)
			{
			case " StartPointName":
				Put(ref StartPointName);
				break;
			case " EndPointName":
				Put(ref EndPointName);
				break;
			case " IsBidirectional":
				Put(ref IsBidirectional);
				break;
			case " NavMeshLinkType":
				NavMeshLinkType = EnumService.Parse<NavMeshLinkType>(base.Value);
				break;
			}
		}
	}
}
