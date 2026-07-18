using Unity.Mathematics;
using UnityEngine;

[SerializeField]
public class PhotoSticker
{
	[AssetInspector(AssetType.Texture)]
	public ulong StickerImage;

	[Slider(0f, 360f)]
	[Round(2)]
	public float Rotation;

	public float2 Position = new float2(50f, 50f);

	public float Scale = 1f;

	public Color Color = Color.white;
}
