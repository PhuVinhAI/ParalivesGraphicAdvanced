using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class BuildModeCatalogTag
{
	[Header("Basic Data")]
	public ulong GUID;

	[TranslatedText("ItemTag_", "")]
	public string DisplayName;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] ChildTags;

	[Header("Visuals")]
	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	public Color UIBackgroundColor;

	[Tooltip("If set, the items will use the lod qualities defined in this tag instead of the global ones")]
	public bool OverrideLODQualities;

	[VisibilityBasedOnBoolField("OverrideLODQualities", true)]
	public LODQualities LODQualitiesOverride;

	[Header("UI Behaviour")]
	[Tooltip("If set, this tag will be automatically selected when its parent tag is clicked")]
	public bool AutoSelected;

	[Tooltip("If set, the game changes to that state when that category is selected in the build mode catalogue")]
	public bool ChangesState;

	[VisibilityBasedOnBoolField("ChangesState", true)]
	public GameStates SetGameState;

	[VisibilityBasedOnEnumField("SetGameState", new int[] { 1 }, false, false)]
	public SegmentTypes SetSegmentType;

	[VisibilityBasedOnEnumField("SetSegmentType", new int[] { 1 }, false, false)]
	public WallHeightType SetWallHeightType;

	[VisibilityBasedOnEnumField("SetGameState", new int[] { 5 }, false, false)]
	public PaintCategory PaintCategory;

	[VisibilityBasedOnEnumField("SetGameState", new int[] { 5 }, false, false)]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioForPainting;

	[VisibilityBasedOnEnumField("SetGameState", new int[] { 2 }, false, false)]
	public TerrainTools SetTerrainTool;

	[VisibilityBasedOnEnumField("SetTerrainTool", new int[] { 0 }, false, false)]
	public TerrainHeightTools SetTerrainHeight;

	[Tooltip("If true, when the user clicks on the parent tag 'Kitchen' for example, it will show all items from the child tags 'Dining Table', 'Oven', 'Fridge', etc.")]
	public bool ShowsItemsOfChildTags;

	[Tooltip("If true, shows all children items of the parent of this tag and the children of the children tags as well. Used to make 'All [...]' lists")]
	public bool ShowsChildAndGrandchildOfParentTag;

	public bool ShowsSearchBox;

	[Tooltip("If true, when the player presses Back, this tag will no longer be selected")]
	public bool BackExitsTag;

	[Tooltip("The \"Per rooms\" icons have a lot of details so we use this option to make them bigger in the UI")]
	public bool ChildrenTagButtonsAreBigger;

	[Tooltip("Video to show on tooltip")]
	public VideosRef VideoRef;

	[Tooltip("If true, this section shows a warning with the label UIBannerEarlyAccessWarning_ + DisplayName")]
	public bool HasEarlyAccessWarning;

	[Header("Modes")]
	public BuildModeTagModes Modes;

	[Header("Purchase")]
	[Tooltip("Leave at -1 if a tag doesn't define the base price")]
	public int BasePrice = -1;

	public MultipurchaseOverride Multipurchase;

	[Header("Placement")]
	public bool HasSnapProfile;

	[VisibilityBasedOnBoolField("HasSnapProfile", true)]
	public ItemPlacementProfile SnapProfile = new ItemPlacementProfile();

	public RotateToSnapOverride RotateToSnapOverride;

	public bool OnlyCheckPivotAndNotBoundsForPlacement;

	[VisibilityBasedOnEnumField("Multipurchase", new int[] { 0, 2 }, false, false)]
	[Tooltip("When placing the items, auto select it")]
	public bool AutoSelect;

	[VisibilityBasedOnBoolField("AutoSelect", true)]
	[Header("Item and size variants")]
	public Vector3AndGuid[] SizeVariants;

	public bool RememberVariantsIndexForThisTag;

	public bool RememberSwatchIndexForThisTag;

	[Header("Nested Prefab")]
	[AssetInspector(AssetType.Prefab)]
	public ulong NestedPrefabToSpawn;

	[Header("Interaction group")]
	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong InteractionGroup;

	[Header("Tweens")]
	public bool OverridesAnimationTween;

	[VisibilityBasedOnBoolField("OverridesAnimationTween", true)]
	[SettingItemReference(typeof(AnimationTweens), "AllAnimationTweens", true)]
	public ulong AnimationTween;

	[Header("Visibility Rule")]
	public bool OnlyShowWhenInEditTownCheat;

	public bool OnlyShowWhenInUnityEditorOrEditTownCheat;

	[Header("Impostors")]
	[SettingItemReference(typeof(LotImpostors), "ImpostorTexturePriorities", true)]
	public ulong ImpostorTexturePriority;

	[Header("Wall Status")]
	[Tooltip("If checked, walls with items from this tag will not be considered 'full' walls. Useful for arches or other items that make big holes in walls")]
	public bool MakesWallNotFull;
}
