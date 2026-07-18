using UnityEngine;

namespace Animancer.Examples.FineControl;

[AddComponentMenu("Animancer/Examples/Fine Control - Click To Interact")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.FineControl/ClickToInteract")]
public sealed class ClickToInteract : MonoBehaviour
{
	private void Update()
	{
		if (ExampleInput.LeftMouseUp && Physics.Raycast(Camera.main.ScreenPointToRay(ExampleInput.MousePosition), out var hitInfo))
		{
			hitInfo.collider.GetComponentInParent<IInteractable>()?.Interact();
		}
	}
}
