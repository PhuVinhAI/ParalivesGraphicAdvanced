using System;
using UnityEngine;

public class LightRadiusWidgetPart : MonoBehaviour
{
	public Action OnClickCallback;

	public void OnClick()
	{
		OnClickCallback();
	}
}
