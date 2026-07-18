namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SkinPropertyTag
{
	public ulong GUID;

	public string DisplayName;

	[Tooltip("If true, this will be injected to the memories of characters interacting with items with this property tag")]
	public bool InjectToMemories;

	public bool ShowMesh;

	public bool ShowDetailMap;

	public bool ShowDecalMap;

	public bool ShowSurfaces;

	public bool ShowPrice;

	public bool ShowFloatValue;

	public bool ShowStringValue;

	public bool ShowOutcomes;

	public bool ShowCatalogueItem;

	public bool ShowSwatchGroup;

	public bool ShowSizeXY;

	public bool ShowSizeXYZ;

	public bool ShowSkinnedSteps;

	public bool ShowActionUnit;

	public bool ShowAnimationTag;

	public bool ShowAudioToPlay;

	public bool ShowSkinReference;

	public bool ShowSkinReferences;

	public bool ShowTexture;

	public bool ShowTranslation;

	public bool ShowSkillLevelRequirement;

	public bool HasShaderValue;

	[VisibilityBasedOnBoolField("HasShaderValue", true)]
	public string ShaderValue;

	public bool ShowSuccessRate;
}
