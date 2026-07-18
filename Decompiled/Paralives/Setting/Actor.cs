using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Actor
{
	public ulong GUID;

	[TranslatedText("VoiceActor_", "")]
	public string DisplayName;

	[Header("Actor info")]
	[Tooltip("The actor's number as used in the audio file names")]
	public int ActorIdentifier;

	public string ActorFullName;

	[AssetInspector(AssetType.Texture)]
	public ulong ActorIcon;

	public bool ShowInPAM = true;

	[Header("Voice parameters")]
	public int2 PitchVariationInSemitones;
}
