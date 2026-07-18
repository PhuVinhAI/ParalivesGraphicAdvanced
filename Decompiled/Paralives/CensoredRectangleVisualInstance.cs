using UnityEngine;

public class CensoredRectangleVisualInstance
{
	public ulong BoneGroupGUID;

	public CharacterCensorRectangleReason Reason;

	public GameObject GameObject;

	public Transform Transform;

	public MeshRenderer MeshRenderer;

	public MeshFilter MeshFilter;

	public Material CurrentMaterial;

	public Texture CurrentTexture;

	public Color LastColor { get; set; }

	public ShaderType LastShaderType { get; set; }

	public ulong LastMesh { get; set; }

	public ulong LastTexture { get; set; }

	public float LastPixelSize { get; set; }

	public float LastDoodleWobbleSpeed { get; set; }

	public Vector2 LastDoodleWobbleIntensity { get; set; }

	public Vector2 LastDoodleTiling { get; set; }

	public bool IsStillUsed { get; set; }
}
