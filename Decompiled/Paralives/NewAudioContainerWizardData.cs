using Setting;

public class NewAudioContainerWizardData
{
	public AudioUnitType Type;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[AssetInspector(AssetType.Audio)]
	public ulong AudioAsset;
}
