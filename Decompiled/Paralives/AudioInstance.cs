using Paralives.UIAnimations;
using Setting;
using UnityEngine;

public class AudioInstance : MonoBehaviour
{
	public AudioSource AudioSource { get; set; }

	public AudioUnit AudioUnit { get; set; }

	public ulong AssetAudioToPlay { get; set; }

	public ulong RootGUID { get; private set; }

	public int AudioUnitInstanceID { get; private set; }

	public bool IsPlaying
	{
		get
		{
			if (AudioSource != null)
			{
				return AudioSource.time > 0f;
			}
			return false;
		}
	}

	public ulong UniqueID { get; private set; }

	public static AudioInstance Instantiate(Transform parent, ref int instanceCount)
	{
		GameObject gameObject = new GameObject($"AudioInstance{++instanceCount}");
		gameObject.transform.parent = parent;
		AudioInstance audioInstance = gameObject.AddComponent<AudioInstance>();
		audioInstance.AudioSource = gameObject.AddComponent<AudioSource>();
		audioInstance.AudioSource.dopplerLevel = 0f;
		audioInstance.AudioSource.playOnAwake = false;
		return audioInstance;
	}

	public void Init(AudioUnit audioUnit, int audioUnitInstanceID, ulong assetAudioToPlay, ulong rootGUID)
	{
		AudioUnit = audioUnit;
		AudioUnitInstanceID = audioUnitInstanceID;
		AssetAudioToPlay = assetAudioToPlay;
		RootGUID = rootGUID;
		UniqueID = AssetManager.GetNewGUID();
		AudioSource.clip = AssetManager.Instance.GetAudio(AssetAudioToPlay);
		base.gameObject.SetActive(value: true);
		SetLowAndHighPassFilters(audioUnit);
	}

	public void SetLowAndHighPassFilters(AudioUnit audioUnit)
	{
		AudioLowPassFilter orAddComponent = AudioSource.gameObject.GetOrAddComponent<AudioLowPassFilter>();
		AudioHighPassFilter orAddComponent2 = AudioSource.gameObject.GetOrAddComponent<AudioHighPassFilter>();
		orAddComponent.cutoffFrequency = 22000f;
		orAddComponent.lowpassResonanceQ = 1f;
		orAddComponent2.cutoffFrequency = 10f;
		orAddComponent2.highpassResonanceQ = 1f;
		bool flag = (orAddComponent.enabled = AudioUnit.Effects.HasFlag(AudioEffects.LowAndHighPassFilters));
		orAddComponent2.enabled = flag;
	}

	public void InitSpatialization(Vector3 position, AudioSpatialization audioSpatialization)
	{
		bool flag = position != default(Vector3) && audioSpatialization != null;
		AudioSource.spatialBlend = (flag ? 1f : 0f);
		if (flag && audioSpatialization != null)
		{
			base.transform.position = position;
			AudioSource.maxDistance = audioSpatialization.MaxDistance;
			AudioSource.rolloffMode = AudioRolloffMode.Custom;
			AnimationCurve curve = null;
			switch (audioSpatialization.AudioCurveType)
			{
			case CurveType.Linear:
				curve = new AnimationCurve(AnimationEasing.GetCurve(AnimationEasing.EaseType.linear));
				break;
			case CurveType.CurvePresets:
				curve = new AnimationCurve(AnimationEasing.GetCurve(audioSpatialization.AudioEaseType));
				break;
			case CurveType.CustomCurve:
				curve = audioSpatialization.AudioAttenationBasedOnDistance.GetAnimationCurve();
				break;
			}
			AudioSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, curve);
			if (AudioSource.TryGetComponent<AudioLowPassFilter>(out var component) && audioSpatialization.AffectLowPass)
			{
				component.enabled = true;
				component.cutoffFrequency = audioSpatialization.LowPassCutoffFrenquency;
				AnimationCurve customCutoffCurve = null;
				switch (audioSpatialization.LowPassCurveType)
				{
				case CurveType.Linear:
					customCutoffCurve = new AnimationCurve(AnimationEasing.GetCurve(AnimationEasing.EaseType.linear));
					break;
				case CurveType.CurvePresets:
					customCutoffCurve = new AnimationCurve(AnimationEasing.GetCurve(audioSpatialization.LowPassEaseType));
					break;
				case CurveType.CustomCurve:
					customCutoffCurve = audioSpatialization.LowPassCuttoffFrenquencyBasedOnDistance.GetAnimationCurve();
					break;
				}
				component.customCutoffCurve = customCutoffCurve;
			}
		}
		else
		{
			base.transform.position = Vector3.zero;
		}
	}
}
