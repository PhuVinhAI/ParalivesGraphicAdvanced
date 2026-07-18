using UnityEngine;

namespace Animancer.Examples.Events;

[AddComponentMenu("Animancer/Examples/Footstep Events - Footstep Events")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Events/FootstepEvents")]
public sealed class FootstepEvents : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private ClipTransition _Walk;

	[SerializeField]
	private AudioClip[] _Sounds;

	private void OnEnable()
	{
		_Animancer.Play(_Walk);
	}

	public void PlaySound(AudioSource source)
	{
		source.clip = _Sounds[Random.Range(0, _Sounds.Length)];
		source.Play();
	}
}
