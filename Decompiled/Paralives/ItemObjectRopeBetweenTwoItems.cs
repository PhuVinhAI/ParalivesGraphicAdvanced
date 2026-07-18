using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ItemObjectRopeBetweenTwoItems : ItemObjectComponent
{
	public Vector3 LastItemAPosition { get; set; }

	public Vector3 LastItemBPosition { get; set; }

	public Quaternion LastItemARotation { get; set; }

	public Quaternion LastItemBRotation { get; set; }

	public ItemObjectRoot CachedItemA { get; set; }

	public ItemObjectRoot CachedItemB { get; set; }

	private void Start()
	{
		ItemManager.Instance.RopeBetweenTwoItems.Add(this);
	}

	private void OnDestroy()
	{
		ItemManager.Instance.RopeBetweenTwoItems.Remove(this);
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectRopeBetweenTwoItems:");
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
	}
}
