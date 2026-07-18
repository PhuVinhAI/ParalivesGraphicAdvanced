using UnityEngine;

namespace Animancer.Examples.Events;

[AddComponentMenu("Animancer/Examples/Footstep Events - Footstep Events Animation")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Events/FootstepEventsAnimation")]
public sealed class FootstepEventsAnimation : MonoBehaviour
{
	[SerializeField]
	private FootstepEvents _FootstepEvents;

	[SerializeField]
	private AudioSource[] _FootSources;

	private void Footstep(int foot)
	{
		_FootstepEvents.PlaySound(_FootSources[foot]);
	}
}
