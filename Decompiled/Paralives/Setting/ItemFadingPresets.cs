namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemFadingPresets
{
	[AlwaysHidden]
	public ulong GUID;

	[TranslatedText("Settings_Accessibility_ItemFading_DisplayName_", "")]
	public string DisplayName;

	[Tooltip("Enable the fading out of items when the camera is too close to them.")]
	public bool EnableItemFading = true;

	[Tooltip("The distance behind the camera to start looking for objects to hide.")]
	[VisibilityBasedOnBoolField("EnableItemFading", true)]
	public float DistanceBehindCamera = 3f;

	[Tooltip("The distance from the camera to the item where the item that are in a owned lot starts to fade out. Note there is a difference of 0.1m between fade out and fade in.")]
	[VisibilityBasedOnBoolField("EnableItemFading", true)]
	public float DistanceToFadeInOwnedLot = 6f;

	[Tooltip("The distance from the camera to the item where the item that are not in a owned lot starts to fade out. Note there is a difference of 0.1m between fade out and fade in.")]
	[VisibilityBasedOnBoolField("EnableItemFading", true)]
	public float DistanceToFadeOutsideOwnedLot = 4f;

	[VisibilityBasedOnBoolField("EnableItemFading", true)]
	[Tooltip("The duration in seconds it takes for the item to fade out completely once the camera is closer than the fade out distance.")]
	public float FadeOutDuration;

	[VisibilityBasedOnBoolField("EnableItemFading", true)]
	[Tooltip("The delay in seconds before the item starts to fade out once the camera is closer than the fade out distance.")]
	public float FadeOutDelay;

	[VisibilityBasedOnBoolField("EnableItemFading", true)]
	[Tooltip("The duration in seconds it takes for the item to fade in completely once the camera is farther than the fade in distance.")]
	public float FadeInDuration;

	[VisibilityBasedOnBoolField("EnableItemFading", true)]
	[Tooltip("The delay in seconds before the item starts to fade back in once the camera is farther than the fade in distance.")]
	public float FadeBackInDelay;
}
