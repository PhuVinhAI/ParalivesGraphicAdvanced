using UnityEngine;

namespace StylizedGrass;

public class GrassBenderBase
{
	public enum BenderType
	{
		Mesh,
		Trail,
		ParticleSystem,
		Line
	}

	public const string TRAIL_SHADER_NAME = "Hidden/Nature/Grass Bend Trail";

	public const string MESH_SHADER_NAME = "Hidden/Nature/Grass Bend Mesh";

	public static Material _TrailMaterial;

	public static Material _MeshMaterial;

	private const int GRADIENT_ACCURACY = 8;

	private static GradientColorKey[] colorKeys = new GradientColorKey[8];

	private static GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];

	private static Gradient m_Gradient = new Gradient();

	public static Material TrailMaterial
	{
		get
		{
			if (!_TrailMaterial)
			{
				_TrailMaterial = new Material(Shader.Find("Hidden/Nature/Grass Bend Trail"));
				_TrailMaterial.enableInstancing = true;
			}
			return _TrailMaterial;
		}
	}

	public static Material MeshMaterial
	{
		get
		{
			if (!_MeshMaterial)
			{
				_MeshMaterial = new Material(Shader.Find("Hidden/Nature/Grass Bend Mesh"));
				_MeshMaterial.enableInstancing = true;
			}
			return _MeshMaterial;
		}
	}

	public static void ValidateParticleSystem(GrassBender b)
	{
		if ((bool)b.particleSystem)
		{
			if (!b.particleRenderer)
			{
				b.particleRenderer = b.particleSystem.GetComponent<ParticleSystemRenderer>();
			}
			b.psGrad = b.particleSystem.colorOverLifetime;
			b.hasParticleTrails = b.particleSystem.trails.enabled;
		}
	}

	public static Gradient GetGradient(AnimationCurve curve)
	{
		if (curve == null)
		{
			curve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
		}
		for (int i = 0; i < 8; i++)
		{
			float num = (float)i / 8f;
			colorKeys[i].time = ((i == 1) ? 0.05f : num);
			float r = ((i == 0) ? 0f : curve.Evaluate(num));
			colorKeys[i].color.r = r;
		}
		alphaKeys[0].time = 0f;
		alphaKeys[0].alpha = 1f;
		alphaKeys[1].time = 1f;
		alphaKeys[1].alpha = 1f;
		m_Gradient.SetKeys(colorKeys, alphaKeys);
		return m_Gradient;
	}
}
