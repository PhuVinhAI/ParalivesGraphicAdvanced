using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ItemMeshDeformation : ItemObjectComponent
{
	[ItemObjectInspector(false, null)]
	public ulong TargetObject;

	public VerticeData[] VerticeData { get; set; }

	public Vector3[] PreviousPosition { get; set; }

	public MeshFilter MeshFilter { get; set; }

	public Transform TargetObjectTransform { get; set; }

	public bool RequiresUpdate { get; set; }

	public Vector3 MaximumVector { get; set; }

	public Vector3 MinimumVector { get; set; }

	public List<Vector3> CharacterBodyLocatorsPositions { get; set; } = new List<Vector3>();

	public BedDeformationSlotData[] OccupiedItemSlotData { get; set; } = new BedDeformationSlotData[2];

	private void Awake()
	{
		for (int i = 0; i < OccupiedItemSlotData.Length; i++)
		{
			OccupiedItemSlotData[i] = new BedDeformationSlotData();
		}
	}

	private void Start()
	{
		GameObject gameObjectFromChildren = base.Item.Root.GetGameObjectFromChildren(TargetObject);
		if (!(gameObjectFromChildren == null))
		{
			TargetObjectTransform = gameObjectFromChildren.transform;
			MeshFilter = gameObjectFromChildren.GetComponent<MeshFilter>();
			ItemManager.Instance.DirtyMeshDeformationsWaitForFrames.Add(this, 3);
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemMeshDeformation:");
		yaml.AppendLine(" TargetObject:" + TargetObject);
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " TargetObject")
			{
				Put(ref TargetObject);
			}
		}
	}
}
