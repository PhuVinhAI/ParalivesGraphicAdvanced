using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Paralives.UIAnimations;

public class AnimationSpriteSequence : AnimationPulse
{
	[HideInInspector]
	public List<SpriteListItem> Sprites = new List<SpriteListItem>();

	public override bool CanEase => false;

	public float FrameInterval
	{
		get
		{
			return Duration / Mathf.Max(1f, FrameCount);
		}
		set
		{
			if (value != 0f)
			{
				Duration = value * Mathf.Max(1f, FrameCount);
			}
		}
	}

	public int FrameCount => Sprites.Count;

	public void RefreshSprites()
	{
		UpdateAnimation();
	}

	protected override void UpdateAnimation()
	{
		int frameCount = FrameCount;
		if (frameCount != 0)
		{
			int frame = Mathf.FloorToInt(base.AnimationProgress * (float)frameCount) % frameCount;
			if (base.AnimationProgress == 1f)
			{
				frame = frameCount - 1;
			}
			SetFrame(frame);
		}
	}

	private void SetFrame(int index)
	{
		if (FrameCount != 0)
		{
			if (index > FrameCount)
			{
				index = FrameCount - 1;
			}
			else if (index < 0)
			{
				index = 0;
			}
			switch ((TextureTargetTypes)TargetType)
			{
			case TextureTargetTypes.Image:
				GetTarget<Image>().sprite = Sprites[index].Sprite;
				break;
			case TextureTargetTypes.MeshRenderer:
				GetTarget<MeshRenderer>().material.mainTexture = Sprites[index].Sprite.texture;
				break;
			case TextureTargetTypes.SpriteRenderer:
				GetTarget<SpriteRenderer>().sprite = Sprites[index].Sprite;
				break;
			}
		}
	}
}
