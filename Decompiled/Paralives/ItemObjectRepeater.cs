using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ItemObjectRepeater : ItemObjectComponent
{
	[ItemObjectInspector(true, null)]
	public ulong ObjectToRepeat;

	private List<GameObject> _repeatedObjects = new List<GameObject>();

	private Vector3 _lastItemSize = Vector3.zero;

	private Vector3 _lastItemRepeats = Vector3.one;

	private ulong _lastObjectToRepeatGUID;

	private GameObject _lastObjectToRepeat;

	[VisibilityBasedOnUndefinedUlongField("ObjectToRepeat", false)]
	public Vector3 RepeatingSize;

	[VisibilityBasedOnUndefinedUlongField("ObjectToRepeat", false)]
	public RepeatingPositioning RepeatingPositioning;

	[VisibilityBasedOnEnumField("RepeatingPositioning", 0, false, false)]
	public Vector3 PaddingMax;

	[VisibilityBasedOnEnumField("RepeatingPositioning", 0, false, false)]
	public Vector3 PaddingMin;

	[VisibilityBasedOnEnumField("RepeatingPositioning", 1, false, false)]
	public Vector3 Anchor = Vector3.zero;

	[VisibilityBasedOnEnumField("RepeatingPositioning", 2, false, false)]
	public bool AffectedByParentScale;

	[VisibilityBasedOnEnumField("RepeatingPositioning", 2, false, false)]
	public float AnchorToRadius = 1f;

	[VisibilityBasedOnEnumField("RepeatingPositioning", 2, false, false)]
	public float RepeatingAngleOffset;

	[VisibilityBasedOnEnumField("RepeatingPositioning", 2, false, false)]
	public float PointingAngleOffset;

	[VisibilityBasedOnEnumField("RepeatingPositioning", 2, false, false)]
	public Vector3 CircularPadding;

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectRepeater:");
		if (ObjectToRepeat != 0L)
		{
			yaml.AppendLine(" ObjectToRepeat:" + ObjectToRepeat);
			if (PaddingMin != default(Vector3))
			{
				yaml.AppendLine(" PaddingMin:" + PaddingMin.ToString("F4"));
			}
			if (PaddingMax != default(Vector3))
			{
				yaml.AppendLine(" PaddingMax:" + PaddingMax.ToString("F4"));
			}
			if (RepeatingSize != default(Vector3))
			{
				yaml.AppendLine(" RepeatingSize:" + RepeatingSize.ToString("F4"));
			}
			if (RepeatingPositioning != RepeatingPositioning.Popping)
			{
				yaml.AppendLine(" RepeatingPositioning:" + RepeatingPositioning);
			}
			if (RepeatingPositioning == RepeatingPositioning.Anchored)
			{
				yaml.AppendLine(" Anchor:" + Anchor.ToString("F4"));
			}
			if (RepeatingPositioning == RepeatingPositioning.Circular && AffectedByParentScale)
			{
				yaml.AppendLine(" AffectedByParentScale:" + AffectedByParentScale);
			}
			if (RepeatingPositioning == RepeatingPositioning.Circular)
			{
				yaml.AppendLine(" AnchorToRadius:" + AnchorToRadius.ToString("F4"));
			}
			if (RepeatingPositioning == RepeatingPositioning.Circular && CircularPadding != default(Vector3))
			{
				yaml.AppendLine(" CircularPadding:" + CircularPadding.ToString("F4"));
			}
			if (RepeatingPositioning == RepeatingPositioning.Circular && RepeatingAngleOffset != 0f)
			{
				yaml.AppendLine(" RepeatingAngleOffset:" + RepeatingAngleOffset.ToString("F4"));
			}
			if (RepeatingPositioning == RepeatingPositioning.Circular && PointingAngleOffset != 0f)
			{
				yaml.AppendLine(" PointingAngleOffset:" + PointingAngleOffset.ToString("F4"));
			}
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " ObjectToRepeat")
			{
				Put(ref ObjectToRepeat);
			}
			if (ObjectToRepeat != 0L)
			{
				if (text == " PaddingMin")
				{
					Put(ref PaddingMin);
				}
				if (text == " PaddingMax")
				{
					Put(ref PaddingMax);
				}
				if (text == " RepeatingSize")
				{
					Put(ref RepeatingSize);
				}
				if (text == " RepeatingPositioning")
				{
					RepeatingPositioning = EnumService.Parse<RepeatingPositioning>(base.Value);
				}
				if (text == " Anchor")
				{
					Put(ref Anchor);
				}
				if (text == " AffectedByParentScale")
				{
					Put(ref AffectedByParentScale);
				}
				if (text == " AnchorToRadius")
				{
					Put(ref AnchorToRadius);
				}
				if (text == " CircularPadding")
				{
					Put(ref CircularPadding);
				}
				if (text == " RepeatingAngleOffset")
				{
					Put(ref RepeatingAngleOffset);
				}
				if (text == " PointingAngleOffset")
				{
					Put(ref PointingAngleOffset);
				}
			}
		}
	}

	public bool HasSizeChanged(Vector3 itemSize)
	{
		if (ItemManager.Instance.ItemInEditionDirtyFrames != 0)
		{
			ItemManager.Instance.ItemInEditionDirtyFrames--;
			return true;
		}
		if (_lastItemSize == itemSize)
		{
			return false;
		}
		_lastItemSize = itemSize;
		return true;
	}

	public bool HasRepeatsChanged(Vector3 repeats)
	{
		if (ItemManager.Instance.ItemInEditionDirtyFrames != 0)
		{
			ItemManager.Instance.ItemInEditionDirtyFrames--;
			return true;
		}
		if (_lastItemRepeats == repeats)
		{
			return false;
		}
		_lastItemRepeats = repeats;
		return true;
	}

	public GameObject GetObjectToRepeat()
	{
		if (ObjectToRepeat != _lastObjectToRepeatGUID)
		{
			_lastObjectToRepeatGUID = ObjectToRepeat;
			foreach (ItemObject child in base.Item.Root.GetChildren<ItemObject>())
			{
				if (child.GUID == ObjectToRepeat)
				{
					_lastObjectToRepeat = child.gameObject;
					return _lastObjectToRepeat;
				}
			}
		}
		return _lastObjectToRepeat;
	}

	public void AddRepeatedObject(GameObject repeatedObject)
	{
		_repeatedObjects.Add(repeatedObject);
	}

	public void ClearRepeatedItems()
	{
		foreach (GameObject repeatedObject in _repeatedObjects)
		{
			ItemManager.Instance.DestroyObject(repeatedObject);
		}
		_repeatedObjects.Clear();
	}

	public List<GameObject> GetRepeatedObjects()
	{
		return _repeatedObjects;
	}

	public void GrabAllLooseRepeatedItems()
	{
		ItemRepeated[] componentsInChildren = GetComponentsInChildren<ItemRepeated>();
		foreach (ItemRepeated itemRepeated in componentsInChildren)
		{
			if (itemRepeated.GetComponent<ItemObject>().GUID == ObjectToRepeat)
			{
				_repeatedObjects.Add(itemRepeated.gameObject);
			}
		}
	}
}
