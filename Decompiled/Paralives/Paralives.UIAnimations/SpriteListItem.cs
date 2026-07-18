using System;
using UnityEngine;

namespace Paralives.UIAnimations;

[Serializable]
public class SpriteListItem
{
	public Sprite Sprite;

	public SpriteListItem(Sprite sprite)
	{
		Sprite = sprite;
	}
}
