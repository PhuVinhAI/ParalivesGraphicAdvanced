namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("State", "")]
public class ItemStateRequirement
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong State;

	public float Value = 1f;

	public ComparaisonOperator ComparaisonThreshold = ComparaisonOperator.Equal;

	public bool Compare(float value)
	{
		return ComparaisonService.Compare(ComparaisonThreshold, Value, value);
	}
}
