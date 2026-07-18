using LeTai.Asset.TranslucentImage;
using UnityEngine;

[RequireComponent(typeof(TranslucentImage))]
public class SetTranslucentSourceCamera : MonoBehaviour
{
	private void Awake()
	{
		UIManager componentInParent = GetComponentInParent<UIManager>();
		TranslucentImage component = GetComponent<TranslucentImage>();
		if (component != null && componentInParent != null)
		{
			component.source = componentInParent.MainCamera.GetComponent<TranslucentImageSource>();
		}
	}
}
