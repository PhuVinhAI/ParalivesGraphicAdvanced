using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ItemHole : ItemObjectComponent
{
	public bool WallHole;

	public bool FloorHole;

	public bool UsesMeshBounds;

	public bool UsesPadding;

	[VisibilityBasedOnBoolField("UsesPadding", true)]
	public Vector2 PaddingMin;

	[VisibilityBasedOnBoolField("UsesPadding", true)]
	public Vector2 PaddingMax;

	private void Start()
	{
		base.Item.Root.Hole = this;
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemHole:");
		if (WallHole)
		{
			yaml.AppendLine(" WallHole:" + WallHole);
		}
		if (FloorHole)
		{
			yaml.AppendLine(" FloorHole:" + FloorHole);
		}
		if (UsesMeshBounds)
		{
			yaml.AppendLine(" UsesMeshBounds:" + UsesMeshBounds);
		}
		if (UsesPadding)
		{
			yaml.AppendLine(" UsesPadding:" + UsesPadding);
		}
		if (PaddingMin != default(Vector2))
		{
			yaml.AppendLine("  PaddingMin:" + PaddingMin.ToString("F2"));
		}
		if (PaddingMax != default(Vector2))
		{
			yaml.AppendLine("  PaddingMax:" + PaddingMax.ToString("F2"));
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " WallHole")
			{
				Put(ref WallHole);
			}
			if (text == " FloorHole")
			{
				Put(ref FloorHole);
			}
			if (text == " UsesMeshBounds")
			{
				Put(ref UsesMeshBounds);
			}
			if (text == " UsesPadding")
			{
				Put(ref UsesPadding);
			}
			if (UsesPadding)
			{
				if (text == "  PaddingMin")
				{
					Put(ref PaddingMin);
				}
				if (text == "  PaddingMax")
				{
					Put(ref PaddingMax);
				}
			}
		}
	}
}
