using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.General;

public struct TextureGroup(Texture originalUnityTexture, Texture unityTexture, ITexture texture)
{
	public Texture OriginalUnityTexture = originalUnityTexture;

	public Texture UnityTexture = unityTexture;

	public ITexture Texture = texture;
}
