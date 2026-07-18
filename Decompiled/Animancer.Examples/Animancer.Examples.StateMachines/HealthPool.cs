using System;
using Animancer.Examples.FineControl;
using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Interruptions - Health Pool")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/HealthPool")]
public sealed class HealthPool : MonoBehaviour, IInteractable
{
	public event Action OnHitReceived;

	public void Interact()
	{
		this.OnHitReceived?.Invoke();
	}
}
