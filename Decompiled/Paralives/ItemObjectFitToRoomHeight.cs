using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

public class ItemObjectFitToRoomHeight : ItemObjectComponent
{
	[Header("ExtraHeight")]
	public float ExtraHeight;

	[Header("Ratios")]
	public float XRatio;

	public float ZRatio;

	public bool RoundToStepHeight;

	[Header("Snap to adjacent platforms")]
	public bool3 AdjacentSnapMinus;

	public bool3 AdjacentSnapPlus;

	public ZoneWallPlatformObject PlacedOn { get; set; }

	public float PreviousHeight { get; set; }

	public Vector3 PreviousLocalMouseOffset { get; set; } = Vector3.zero;

	public ItemSnapLine AdjacentWallSnapLine { get; set; }

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectFitToRoomHeight:");
		if (ExtraHeight != 0f)
		{
			yaml.AppendLine(" ExtraHeight:" + ExtraHeight);
		}
		if (XRatio != 0f)
		{
			yaml.AppendLine(" XRatio:" + XRatio);
		}
		if (ZRatio != 0f)
		{
			yaml.AppendLine(" ZRatio:" + ZRatio);
		}
		if (RoundToStepHeight)
		{
			yaml.AppendLine(" RoundToStepHeight:" + RoundToStepHeight);
		}
		if (!AdjacentSnapMinus.Equals(default(bool3)))
		{
			bool3 adjacentSnapMinus = AdjacentSnapMinus;
			yaml.AppendLine("  AdjacentSnapMinus:" + adjacentSnapMinus.ToString());
		}
		if (!AdjacentSnapPlus.Equals(default(bool3)))
		{
			bool3 adjacentSnapMinus = AdjacentSnapPlus;
			yaml.AppendLine("  AdjacentSnapPlus:" + adjacentSnapMinus.ToString());
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " ExtraHeight")
			{
				Put(ref ExtraHeight);
			}
			if (text == " XRatio")
			{
				Put(ref XRatio);
			}
			if (text == " ZRatio")
			{
				Put(ref ZRatio);
			}
			if (text == " RoundToStepHeight")
			{
				Put(ref RoundToStepHeight);
			}
			if (text == "  AdjacentSnapMinus")
			{
				Put(ref AdjacentSnapMinus);
			}
			if (text == "  AdjacentSnapPlus")
			{
				Put(ref AdjacentSnapPlus);
			}
		}
	}
}
