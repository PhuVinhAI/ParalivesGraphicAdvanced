using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.AI;

public class ItemObjectDoor : ItemObjectComponent
{
	[Tooltip("If true, the door will be a double door, otherwise it will be a single door")]
	public bool IsDoubleDoor;

	[Tooltip("The offset of the door from the center of the item.")]
	public float DoorCenterOffset;

	public float ClosingTime;

	private List<NavMeshLink> _links = new List<NavMeshLink>();

	public List<NavMeshLink> Links => _links;

	private void Awake()
	{
		base.CubeTransform = GetComponent<ItemCubeTransform>();
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
		ItemManager.Instance.Doors.Add(this);
	}

	private void OnDisable()
	{
		PathfindingManager.Instance.UnregisterDoorNavMeshLink(this);
		ItemManager.Instance.Doors.Remove(this);
	}

	private void OnDestroy()
	{
		ItemManager.Instance.Doors.Remove(this);
	}

	public void UpdateDoorNavmeshLink(bool debugLog = false)
	{
		int num = ((!IsDoubleDoor) ? 1 : 2);
		for (int i = _links.Count; i < num; i++)
		{
			NavMeshLink navMeshLink = base.gameObject.AddComponent<NavMeshLink>();
			navMeshLink.width = 0.001f;
			navMeshLink.autoUpdate = true;
			_links.Add(navMeshLink);
		}
		if (_links.Count > num)
		{
			for (int num2 = _links.Count - 1; num2 >= num; num2--)
			{
				Object.Destroy(_links[num2]);
				_links.RemoveAt(num2);
			}
		}
		float y = (0f - base.CubeTransform.FinalSize.y) / 2f;
		float num3 = base.CubeTransform.FinalSize.z / 2f;
		float num4 = 0.3f;
		float num5 = 0.3f;
		_ = base.Item.Root.WallSectionPlacedOn != null;
		float maxXZDistance = 0.3f;
		float maxYDistance = 0.1f;
		Quaternion.Inverse(base.transform.rotation);
		if (num == 1)
		{
			_links[0].bidirectional = true;
			Vector3 startPosition = base.Item.transform.position + base.transform.rotation * new Vector3(DoorCenterOffset, y, 0f - num3 - num4);
			Vector3 endPosition = base.Item.transform.position + base.transform.rotation * new Vector3(DoorCenterOffset, y, num3 + num5);
			SetUpDoorLink(_links[0], startPosition, endPosition, maxXZDistance, maxYDistance, debugLog);
		}
		else
		{
			float num6 = base.CubeTransform.FinalSize.x / 4f;
			_links[0].bidirectional = false;
			_links[1].bidirectional = false;
			Vector3 startPosition2 = base.Item.transform.position + base.transform.rotation * new Vector3(DoorCenterOffset - num6, y, num3 + num4);
			Vector3 endPosition2 = base.Item.transform.position + base.transform.rotation * new Vector3(DoorCenterOffset - num6, y, 0f - num3 - num5);
			SetUpDoorLink(_links[0], startPosition2, endPosition2, maxXZDistance, maxYDistance, debugLog);
			Vector3 startPosition3 = base.Item.transform.position + base.transform.rotation * new Vector3(DoorCenterOffset + num6, y, 0f - num3 - num5);
			Vector3 endPosition3 = base.Item.transform.position + base.transform.rotation * new Vector3(DoorCenterOffset + num6, y, num3 + num4);
			SetUpDoorLink(_links[1], startPosition3, endPosition3, maxXZDistance, maxYDistance, debugLog);
		}
		PathfindingManager.Instance.UnregisterDoorNavMeshLink(this);
		PathfindingManager.Instance.RegisterDoorNavMeshLink(this);
	}

	private void SetUpDoorLink(NavMeshLink navMeshLink, Vector3 startPosition, Vector3 endPosition, float maxXZDistance, float maxYDistance, bool debugLog)
	{
		var (flag, startPoint) = PathfindingManager.GetNearestPathableNavmeshLinkLocalPosition(base.transform, startPosition, maxXZDistance, maxYDistance, debugLog);
		if (flag)
		{
			navMeshLink.startPoint = startPoint;
			var (flag2, endPoint) = PathfindingManager.GetNearestPathableNavmeshLinkLocalPosition(base.transform, endPosition, maxXZDistance, maxYDistance, debugLog);
			if (flag2)
			{
				navMeshLink.endPoint = endPoint;
				return;
			}
			navMeshLink.enabled = false;
			if (debugLog)
			{
				Debug.Log(base.transform.name + " - Could not find valid end point", this);
			}
		}
		else
		{
			navMeshLink.enabled = false;
			if (debugLog)
			{
				Debug.Log(base.transform.name + " - Could not find valid start point", this);
			}
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectDoor:");
		yaml.AppendLine(" IsDoubleDoor: " + IsDoubleDoor);
		yaml.AppendLine(" DoorCenterOffset: " + DoorCenterOffset);
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " IsDoubleDoor")
			{
				Put(ref IsDoubleDoor);
			}
			else if (text == " DoorCenterOffset")
			{
				Put(ref DoorCenterOffset);
			}
		}
	}
}
