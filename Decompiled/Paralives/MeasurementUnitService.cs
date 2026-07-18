using Setting;
using UnityEngine;

public class MeasurementUnitService : MonoBehaviour
{
	public static MeasurementUnit GetCurrentUnit()
	{
		Units units = Settings.Get<Units>();
		GeneralOptions generalOptions = Settings.Get<GeneralOptions>();
		return units.GetMeasurementUnitByGUID(generalOptions.MeasurementUnit);
	}

	public static string FormatLength(float length, string format = "0.0")
	{
		MeasurementUnit currentUnit = GetCurrentUnit();
		if (currentUnit.UseAlternateDecimalNotation)
		{
			float num = length * currentUnit.MetricMultiplier;
			int num2 = Mathf.FloorToInt(num);
			int num3 = Mathf.FloorToInt((num - (float)num2) * currentUnit.AlternateDecimalNotationBase);
			return num2 + string.Format(currentUnit.AlternateDecimalNotationName, num3.ToString());
		}
		string text = (currentUnit.MetricMultiplier * length).ToString(format);
		if (currentUnit.MetricMultiplier < 0.01f)
		{
			text = (currentUnit.MetricMultiplier * length).ToString("F7");
		}
		return text + " <size=70%>" + currentUnit.ShortName + "</size>";
	}

	public static string FormatSurfaceArea(float surfaceArea)
	{
		MeasurementUnit currentUnit = GetCurrentUnit();
		return Mathf.Pow(Mathf.Sqrt(surfaceArea) * currentUnit.MetricMultiplier, 2f).ToString("0") + " " + currentUnit.ShortName + "<sup>2</sup>";
	}
}
