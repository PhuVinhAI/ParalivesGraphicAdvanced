namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemSpawnGroupUnit
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong CatalogueItem;

	[Tooltip("A value of 0 makes it not spawn randomly")]
	public int RandomSpawnWeight;

	[Tooltip("When used in a Poisson Disc Sampling, this is the radius it will take.")]
	public float PoissonDiscSamplingRadius = 0.5f;

	[Tooltip("On game start-up, this factor will determine how many items from the ItemSpawnGroup will be spawned. For example, if the total spawn weight of the group is 100, and this factor is 0.5, then items will be spawned until the total spawn weight of the spawned items reaches 50.")]
	public float PreSpawnFactor = 1f;
}
