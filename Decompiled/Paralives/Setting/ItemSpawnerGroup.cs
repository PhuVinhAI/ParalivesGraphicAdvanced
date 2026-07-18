namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemSpawnerGroup
{
	public ulong GUID;

	public string DisplayName;

	public ItemToSpawn[] ItemsToSpawn;

	[Tooltip("If an item is referenced here (like a chest), only the chest will be spawned, otherwise a random ItemsToSpawn will spawn")]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemToSpawnIfSpawnerIsOccupied;

	public bool HasRebate;

	[VisibilityBasedOnBoolField("HasRebate", true)]
	public float RebateRatio = 0.5f;

	public ItemSpawnerGroupType SpawnGroupType;

	[VisibilityBasedOnEnumField("SpawnGroupType", 0, false, false)]
	[Tooltip("If 0 or 1, an item can always be spawned, otherwise InstanceID + Rand(0, 1000) % Modulo must be 0 for item to spawn")]
	public int Modulo;

	[VisibilityBasedOnEnumField("SpawnGroupType", 1, false, false)]
	[Tooltip("The game will try to spawn NumberToSpawn items out of this spawner group")]
	public int NumberToSpawn;

	public ContextRequirement[] ContextRequirements;

	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong InteractionGroup;

	[Tooltip("These outcomes will be ran if at least one item in the group is spawned")]
	public Outcome[] OutcomesWhenSpawned;
}
