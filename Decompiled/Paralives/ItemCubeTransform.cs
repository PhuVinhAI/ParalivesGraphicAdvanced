using System.Collections.Generic;
using System.Text;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class ItemCubeTransform : ItemObjectComponent
{
	public Vector3 LocalPosition;

	public Vector3 LocalRotation;

	public Vector3 LocalScale = Vector3.one;

	public Vector3 MinAnchor;

	public Vector3 MaxAnchor;

	public Vector3 MinAnchorPos;

	public Vector3 MaxAnchorPos;

	public Vector3 Pivot;

	public Vector3 Size;

	public bool IsFlippable;

	public Vector3 FinalSize
	{
		get
		{
			Vector3 size = Size;
			size.x *= LocalScale.x;
			size.y *= LocalScale.y;
			size.z *= LocalScale.z;
			return size;
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		if ((bool)base.gameObject.GetComponent<ItemObjectRoot>())
		{
			LocalPosition = Vector3.zero;
		}
		yaml.AppendLine("ItemCubeTransform:");
		if (LocalPosition != default(Vector3))
		{
			yaml.AppendLine(" LocalPosition:" + LocalPosition.ToString("F4"));
		}
		if (LocalRotation != default(Vector3))
		{
			yaml.AppendLine(" LocalRotation:" + LocalRotation.ToString("F4"));
		}
		if (LocalScale != Vector3.one)
		{
			yaml.AppendLine(" LocalScale:" + LocalScale.ToString("F4"));
		}
		if (MinAnchor != default(Vector3))
		{
			yaml.AppendLine(" MinAnchor:" + MinAnchor.ToString("F4"));
		}
		if (MaxAnchor != default(Vector3))
		{
			yaml.AppendLine(" MaxAnchor:" + MaxAnchor.ToString("F4"));
		}
		if (MinAnchorPos != default(Vector3))
		{
			yaml.AppendLine(" MinAnchorPos:" + MinAnchorPos.ToString("F4"));
		}
		if (MaxAnchorPos != default(Vector3))
		{
			yaml.AppendLine(" MaxAnchorPos:" + MaxAnchorPos.ToString("F4"));
		}
		if (Pivot != default(Vector3))
		{
			yaml.AppendLine(" Pivot:" + Pivot.ToString("F4"));
		}
		if (Size != default(Vector3))
		{
			yaml.AppendLine(" Size:" + Size.ToString("F4"));
		}
		if (Skinnable)
		{
			yaml.AppendLine(" Skinnable:" + Skinnable);
			if (SkinTagGUID != 0L)
			{
				yaml.AppendLine("  SkinTagGUID: " + SkinTagGUID);
			}
		}
		if (IsFlippable)
		{
			yaml.AppendLine(" IsFlippable:" + IsFlippable);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " LocalPosition")
			{
				Put(ref LocalPosition);
			}
			if (text == " LocalRotation")
			{
				Put(ref LocalRotation);
			}
			if (text == " LocalScale")
			{
				Put(ref LocalScale);
			}
			if (text == " MinAnchor")
			{
				Put(ref MinAnchor);
			}
			if (text == " MaxAnchor")
			{
				Put(ref MaxAnchor);
			}
			if (text == " MinAnchorPos")
			{
				Put(ref MinAnchorPos);
			}
			if (text == " MaxAnchorPos")
			{
				Put(ref MaxAnchorPos);
			}
			if (text == " Pivot")
			{
				Put(ref Pivot);
			}
			if (text == " Size")
			{
				Put(ref Size);
			}
			if (text == " Skinnable")
			{
				Put(ref Skinnable);
			}
			if (Skinnable && text == "  SkinTagGUID")
			{
				Put(ref SkinTagGUID);
			}
			if (text == " IsFlippable")
			{
				Put(ref IsFlippable);
			}
		}
	}

	public override void ProcessSkinProperty(SkinProperty property)
	{
		if (!Skinnable || SkinTagGUID != property.Tag)
		{
			return;
		}
		if (property.SizeXY != Vector2.zero)
		{
			Size = new Vector3(property.SizeXY.x, property.SizeXY.y, Size.z);
			ItemManager.Instance.DirtySizes.Add(this);
		}
		if (property.SizeXYZ != Vector3.zero)
		{
			Size = property.SizeXYZ;
			ItemManager.Instance.DirtySizes.Add(this);
		}
		foreach (ItemCubeTransform child in base.Item.Root.GetChildren<ItemCubeTransform>())
		{
			ItemManager.Instance.DirtySizes.Add(child);
		}
	}

	public List<Vector3> GetItemPoints(Quaternion rotation)
	{
		Vector3 vector = new Vector3(FinalSize.x * 0.5f, 0f, 0f);
		Vector3 vector2 = new Vector3(0f, 0f, FinalSize.z * 0.5f);
		float3 float5 = MathService.RotatePointAroundPivot(LocalPosition - vector + vector2, LocalPosition, rotation);
		float3 float6 = MathService.RotatePointAroundPivot(LocalPosition + vector + vector2, LocalPosition, rotation);
		float3 float7 = MathService.RotatePointAroundPivot(LocalPosition + vector - vector2, LocalPosition, rotation);
		float3 float8 = MathService.RotatePointAroundPivot(LocalPosition - vector - vector2, LocalPosition, rotation);
		return new List<Vector3> { float5, float6, float7, float8, float5 };
	}
}
