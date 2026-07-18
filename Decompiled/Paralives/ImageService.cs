using UnityEngine;

public class ImageService
{
	public static Texture2D Resize(Texture2D source, int newWidth, int newHeight)
	{
		source.filterMode = FilterMode.Point;
		RenderTexture temporary = RenderTexture.GetTemporary(newWidth, newHeight);
		temporary.filterMode = FilterMode.Point;
		RenderTexture.active = temporary;
		Graphics.Blit(source, temporary);
		Texture2D texture2D = new Texture2D(newWidth, newHeight);
		texture2D.ReadPixels(new Rect(0f, 0f, newWidth, newHeight), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		RenderTexture.ReleaseTemporary(temporary);
		return texture2D;
	}
}
