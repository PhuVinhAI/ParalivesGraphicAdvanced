namespace Setting;

public class Units : SettingBase
{
	public MeasurementUnit[] MeasurementUnits;

	[SettingItemReference(typeof(Units), "MeasurementUnits", true)]
	public ulong DefaultMeasurementUnit;

	public MeasurementUnit GetMeasurementUnitByGUID(ulong GUID, bool checkDefault = true)
	{
		MeasurementUnit[] measurementUnits = MeasurementUnits;
		foreach (MeasurementUnit measurementUnit in measurementUnits)
		{
			if (measurementUnit.GUID == GUID)
			{
				return measurementUnit;
			}
		}
		if (checkDefault)
		{
			MeasurementUnit measurementUnitByGUID = GetMeasurementUnitByGUID(DefaultMeasurementUnit, checkDefault: false);
			if (measurementUnitByGUID != null)
			{
				return measurementUnitByGUID;
			}
		}
		return null;
	}
}
