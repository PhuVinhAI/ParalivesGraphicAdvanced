using System;
using System.Collections.Generic;
using System.Text;
using Setting;
using UnityEngine;

public abstract class ItemObjectComponent : MonoBehaviour
{
	[Header("Skinning")]
	public bool Skinnable;

	[VisibilityBasedOnBoolField("Skinnable", true)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinTagGUID;

	public ItemObject Item { get; set; }

	public ItemCubeTransform CubeTransform { get; set; }

	protected string Value { get; set; }

	public abstract void SerializeComponentData(StringBuilder yaml);

	public abstract void DeserializeComponentData(List<(string, string)> lines);

	public void Put<T>(ref T value)
	{
		value = Parse<T>(Value);
	}

	public T Parse<T>(string v)
	{
		return AssetPrefabUtils.Parse<T>(v);
	}

	public UlongAndGuid ParsePrimitive(List<(string, string)> lines, ref int i, int keyIndentation, bool debug = false)
	{
		ulong num = 0uL;
		ulong num2 = 0uL;
		string text = new string(' ', keyIndentation + 1) + "GUID";
		string text2 = new string(' ', keyIndentation + 1) + "Value";
		if (debug)
		{
			Debug.Log($"Parsing primitive with guidKey {text} and valueKey {text2} starting at line {i} with content {lines[i]}");
		}
		string item;
		do
		{
			i++;
			item = lines[i].Item1;
			Value = lines[i].Item2;
			if (debug)
			{
				Debug.Log($"Processing line {lines[i]} key '{item}' with value '{Value}'");
			}
			if (item == text)
			{
				num = ulong.Parse(Value);
			}
			else if (item == text2)
			{
				num2 = ulong.Parse(Value);
			}
		}
		while (item[keyIndentation] == ' ' && i < lines.Count - 1);
		i--;
		if (debug)
		{
			Debug.Log($"Finished parsing primitive with GUID {num} and Value {num2}");
		}
		return new UlongAndGuid
		{
			GUID = num,
			Value = num2
		};
	}

	public void PutPrimitiveList<T>(List<(string, string)> lines, List<T> listToAddTo, ref int i, string childKey, bool debug = false)
	{
		int num = 0;
		while (++num < childKey.Length && childKey[num] == ' ')
		{
		}
		if (debug)
		{
			Debug.Log($"----------------------------------- Putting primitive list for childKey {childKey} with indentation {num}");
		}
		string item;
		do
		{
			i++;
			item = lines[i].Item1;
			Value = lines[i].Item2;
			if (debug)
			{
				Debug.Log($"{i} Processing line {lines[i]} key '{item}' with value '{Value}'");
			}
			if (!(item == childKey))
			{
				continue;
			}
			Type typeFromHandle = typeof(T);
			if (typeFromHandle == typeof(UlongAndGuid))
			{
				listToAddTo.Add((T)(object)ParsePrimitive(lines, ref i, num, debug));
				continue;
			}
			i--;
			if (debug)
			{
				Debug.LogError($"Unsupported type {typeFromHandle} in PutPrimitiveList");
			}
			return;
		}
		while (item[num - 1] == ' ' && i < lines.Count - 1);
		i--;
	}

	public void AppendPrimitiveList(StringBuilder yaml, List<UlongAndGuid> source, string listName, string listElementName, int baseIndentation)
	{
		if (source == null || source.Count == 0)
		{
			return;
		}
		yaml.Append(new string(' ', baseIndentation));
		yaml.AppendLine(listName);
		string value = new string(' ', baseIndentation + 1);
		foreach (UlongAndGuid item in source)
		{
			yaml.Append(value);
			yaml.AppendLine(listElementName);
			yaml.Append(value);
			yaml.AppendLine(" GUID:" + item.GUID);
			yaml.Append(value);
			yaml.AppendLine(" Value:" + item.Value);
		}
	}

	public virtual void ProcessSkinProperty(SkinProperty property)
	{
	}

	public virtual bool HasSkinProperty(ulong skinTag)
	{
		if (!Skinnable)
		{
			return false;
		}
		return SkinTagGUID == skinTag;
	}

	public GameObject GetTargetObject(ItemObjectRoot root, ulong TargetObjectGUID)
	{
		foreach (ItemObject child in root.GetChildren<ItemObject>())
		{
			if (child.GUID == TargetObjectGUID)
			{
				return child.gameObject;
			}
		}
		return root.gameObject;
	}

	public GameObject GetTargetObject(ulong TargetObjectGUID)
	{
		foreach (ItemObject child in Item.Root.GetChildren<ItemObject>())
		{
			if (child.GUID == TargetObjectGUID)
			{
				return child.gameObject;
			}
		}
		return Item.Root.gameObject;
	}

	public ItemObject FindChildByName(string name)
	{
		foreach (Transform item in base.transform)
		{
			if (item.name == name)
			{
				return item.GetComponent<ItemObject>();
			}
		}
		return null;
	}
}
