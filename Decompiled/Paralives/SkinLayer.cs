using Setting;
using Unity.Mathematics;
using UnityEngine;

public struct SkinLayer
{
	public Texture2D Texture;

	public ulong MaskTexture;

	public ulong PatternTexture;

	public Vector2 PatternTiling;

	public TextureType TextureType;

	public Color[] Colors;

	public float ZOrder;

	public float2 Position;

	public float2 Scale;

	public float Rotation;

	public ShaderType ShaderType;

	public float Opacity;

	public Texture DebugTexture;
}
