using UnityEngine;

namespace StylizedGrass;

public class GrassColorMap : ScriptableObject
{
	public int resolution = 1024;

	public Bounds bounds;

	public Vector4 uv;

	public Texture2D texture;

	public Texture2D customTex;

	[Tooltip("When enabled, a custom color map texture can be used")]
	public bool overrideTexture;

	public bool hasScalemap;

	public static GrassColorMap Active;

	public void SetActive()
	{
		if (!texture || (overrideTexture && !customTex))
		{
			Debug.LogWarning("Tried to activate grass color map with null texture", this);
			return;
		}
		Shader.SetGlobalTexture("_ColorMap", overrideTexture ? customTex : texture);
		uv.w = 1f;
		Shader.SetGlobalVector("_ColorMapUV", uv);
		Active = this;
	}

	public static void DisableGlobally()
	{
		Shader.SetGlobalTexture("_ColorMap", null);
		Shader.SetGlobalVector("_ColorMapUV", Vector4.zero);
		Active = null;
	}
}
