using System;
using Setting;
using UnityEngine;

public class AutoColoringManager : MonoBehaviour
{
	private ulong _previousGroup;

	private int _previousColorIndex = -1;

	private AutoRecoloringRule _previousRule;

	public static AutoColoringManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	public int GetSpecialRuleColors(Swatch swatch, ulong groupGUID)
	{
		int result = -1;
		AutoRecoloringRule[] autoColoingRules = Settings.Get<Swatches>().AutoColoingRules;
		foreach (AutoRecoloringRule autoRecoloringRule in autoColoingRules)
		{
			if (autoRecoloringRule.BaseSwatchGroups.Contains(groupGUID))
			{
				result = GetIndexFromRuleType(swatch, autoRecoloringRule.ColorRuleType, autoRecoloringRule.BaseColorID);
			}
		}
		return result;
	}

	public bool IsUsingAdvancedMode(Swatch swatch, ulong groupGUID)
	{
		Swatch swatch2 = swatch.Copy();
		swatch2 = UpdateSwatch(groupGUID, 0, swatch2);
		return !swatch.HasSameColors(swatch2.GetColors());
	}

	public Swatch UpdateSwatch(ulong groupGUID, int colorIndex, Swatch swatch)
	{
		if (_previousGroup == groupGUID && _previousColorIndex == colorIndex)
		{
			return ApplySwatchRule(_previousRule, swatch);
		}
		AutoRecoloringRule[] autoColoingRules = Settings.Get<Swatches>().AutoColoingRules;
		foreach (AutoRecoloringRule autoRecoloringRule in autoColoingRules)
		{
			int indexFromRuleType = GetIndexFromRuleType(swatch, autoRecoloringRule.ColorRuleType, autoRecoloringRule.BaseColorID);
			if (autoRecoloringRule.BaseSwatchGroups.Contains(groupGUID) && indexFromRuleType == colorIndex)
			{
				_previousGroup = groupGUID;
				_previousColorIndex = colorIndex;
				_previousRule = autoRecoloringRule;
				return ApplySwatchRule(autoRecoloringRule, swatch);
			}
		}
		return swatch;
	}

	private Swatch ApplySwatchRule(AutoRecoloringRule rule, Swatch swatch)
	{
		int indexFromRuleType = GetIndexFromRuleType(swatch, rule.ColorRuleType, rule.BaseColorID);
		Color color = swatch.SwatchColors[indexFromRuleType].GetColor();
		AutoRecoloringRuleTarget[] targets = rule.Targets;
		foreach (AutoRecoloringRuleTarget autoRecoloringRuleTarget in targets)
		{
			int indexFromRuleType2 = GetIndexFromRuleType(swatch, autoRecoloringRuleTarget.ColorRuleType, autoRecoloringRuleTarget.AffectedColorID);
			if (swatch.SwatchColors.Length > indexFromRuleType2)
			{
				float H = 0f;
				float S = 0f;
				float V = 0f;
				Color.RGBToHSV(color, out H, out S, out V);
				H += autoRecoloringRuleTarget.HSVChange[0];
				S += autoRecoloringRuleTarget.HSVChange[1];
				V += autoRecoloringRuleTarget.HSVChange[2];
				swatch.SwatchColors[indexFromRuleType2].Color = Color.HSVToRGB(H, S, V);
			}
		}
		return swatch;
	}

	private int GetIndexFromRuleType(Swatch swatch, AutoColorIndexRule colorIndexRule, int specificID)
	{
		switch (colorIndexRule)
		{
		case AutoColorIndexRule.FirstIndex:
			return 0;
		case AutoColorIndexRule.SecondIndex:
			if (swatch.SwatchColors.Length > 1)
			{
				return 1;
			}
			return 0;
		case AutoColorIndexRule.BeforeLastIndex:
			if (swatch.SwatchColors.Length > 1)
			{
				return swatch.SwatchColors.Length - 2;
			}
			return swatch.SwatchColors.Length - 1;
		case AutoColorIndexRule.LastIndex:
			return swatch.SwatchColors.Length - 1;
		case AutoColorIndexRule.Specific:
			return specificID;
		default:
			return -1;
		}
	}
}
