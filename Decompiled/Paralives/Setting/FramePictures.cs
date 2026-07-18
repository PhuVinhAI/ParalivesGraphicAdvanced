using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Setting;

public class FramePictures : SettingBase
{
	public List<FramePicture> Pictures = new List<FramePicture>();

	public int2 MaximumPictureDimensions = new int2(1024, 1024);

	public int2 MaximumThumbnailDimensions = new int2(128, 128);

	public Action ActionGenerateThumbnails;

	public override void Start()
	{
		SetGenerateThumbnailsAction();
	}

	public override void UpdateWhenDirty()
	{
		SetGenerateThumbnailsAction();
	}

	private void SetGenerateThumbnailsAction()
	{
		ActionGenerateThumbnails = delegate
		{
			foreach (FramePicture picture in Pictures)
			{
				Texture2D texture = AssetManager.Instance.GetTexture(picture.TextureGUID);
				int newWidth = MaximumThumbnailDimensions.x;
				int newHeight = MaximumThumbnailDimensions.y;
				if (texture.width > MaximumThumbnailDimensions.x || texture.height > MaximumThumbnailDimensions.y)
				{
					if (texture.width > texture.height)
					{
						newHeight = texture.height / (texture.width / MaximumThumbnailDimensions.x);
					}
					else
					{
						newWidth = texture.width / (texture.height / MaximumThumbnailDimensions.y);
					}
					Texture2D texture2 = ImageService.Resize(texture, newWidth, newHeight);
					AssetManager.Instance.GetAsset(picture.TextureGUID).SaveThumbnailTexture(texture2);
				}
				else
				{
					AssetManager.Instance.GetAsset(picture.TextureGUID).SaveThumbnailTexture(texture);
				}
			}
		};
	}
}
