using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

public class ItemEnabledBySize : ItemObjectComponent
{
	public bool3 HasThresholds;

	public Vector3 ThresholdSizeMin;

	public Vector3 ThresholdSizeMax;

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemEnabledBySize:");
		yaml.AppendLine(" HasThresholds:" + HasThresholds.ToString());
		if (ThresholdSizeMax != default(Vector3))
		{
			yaml.AppendLine(" ThresholdSizeMin:" + ThresholdSizeMin.ToString("F4"));
		}
		if (ThresholdSizeMax != default(Vector3))
		{
			yaml.AppendLine(" ThresholdSizeMax:" + ThresholdSizeMax.ToString("F4"));
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " HasThresholds")
			{
				Put(ref HasThresholds);
			}
			if (text == " ThresholdSizeMin")
			{
				Put(ref ThresholdSizeMin);
			}
			if (text == " ThresholdSizeMax")
			{
				Put(ref ThresholdSizeMax);
			}
		}
	}
}
