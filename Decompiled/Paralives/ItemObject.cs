using System.Collections.Generic;
using System.Text;
using UnityEngine;

[LimitedInspectorVisibility]
[InspectorComponentHeader(false, "")]
public class ItemObject : ItemObjectComponent
{
	public ulong GUID;

	public ItemObjectRoot Root { get; set; }

	public bool IgnoresMaterialRefreshes { get; set; }

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObject:" + GUID);
		yaml.AppendLine(" Name:" + base.gameObject.name);
		if (base.transform.parent != null)
		{
			yaml.AppendLine(" ParentGUID:" + base.transform.parent.GetComponent<ItemObject>().GUID);
			yaml.AppendLine(" ChildIndex:" + base.transform.GetSiblingIndex());
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "ItemObject")
			{
				Put(ref GUID);
			}
			if (text == " Name")
			{
				base.gameObject.name = base.Value;
			}
			if (text == " ParentGUID")
			{
				base.transform.SetParent(AssetPrefabUtils.CurrentlyDeserializedGameObjects[Parse<ulong>(base.Value)].transform);
			}
			if (text == " ChildIndex")
			{
				base.transform.SetSiblingIndex(Parse<int>(base.Value));
			}
		}
	}

	public bool IsRoot()
	{
		return Root.gameObject == base.gameObject;
	}

	public bool IsRepeated()
	{
		if (!(GetComponent<ItemRepeated>() != null))
		{
			return GetComponentInParent<ItemRepeated>() != null;
		}
		return true;
	}

	public T GetTargetItemObjectComponent<T>(ulong targetObjectGUID, bool includeSelf = false) where T : ItemObjectComponent
	{
		if (includeSelf && GUID == targetObjectGUID)
		{
			return GetComponent<T>();
		}
		foreach (Transform item in base.transform)
		{
			ItemObject component = item.GetComponent<ItemObject>();
			if (component != null && component.GUID == targetObjectGUID)
			{
				return component.GetComponent<T>();
			}
		}
		return null;
	}
}
