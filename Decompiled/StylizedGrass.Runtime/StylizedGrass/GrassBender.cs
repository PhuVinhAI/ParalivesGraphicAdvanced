using System;
using UnityEngine;

namespace StylizedGrass;

[ExecuteInEditMode]
[AddComponentMenu("Stylized Grass/Bender")]
[HelpURL("http://staggart.xyz/unity/stylized-grass-shader/sgs-docs/?section=using-grass-bending")]
public class GrassBender : MonoBehaviour
{
	public GrassBenderBase.BenderType benderType;

	[Tooltip("Higher layers are always drawn over lower layers. Use this to override other benders on a lower layer.")]
	[Range(0f, 4f)]
	public int layer;

	public int sortingLayer;

	[NonSerialized]
	public Mesh bakedMesh;

	[NonSerialized]
	public Mesh particleTrailMesh;

	[Range(-1f, 1f)]
	public float heightOffset;

	[Range(0f, 3f)]
	public float strength = 1f;

	[Range(0f, 3f)]
	public float pushStrength = 1f;

	[Range(0f, 3f)]
	public float scaleMultiplier = 1f;

	public AnimationCurve strengthOverLifetime = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public Gradient strengthGradient;

	[Tooltip("When enabled, overlapping benders of the same type will blend together")]
	public bool alphaBlending = true;

	public MeshFilter meshFilter;

	public Mesh mesh;

	public MeshRenderer meshRenderer;

	public TrailRenderer trailRenderer;

	[Range(0.25f, 1f)]
	public float trailAccuracy = 0.33f;

	public float trailLifetime = 2f;

	[Min(1f)]
	public float trailRadius = 3f;

	public AnimationCurve widthOverLifetime = AnimationCurve.Constant(0f, 1f, 1f);

	public ParticleSystem particleSystem;

	public ParticleSystemRenderer particleRenderer;

	public bool hasParticleTrails;

	public ParticleSystem.ColorOverLifetimeModule psGrad;

	public LineRenderer lineRenderer;

	private void OnEnable()
	{
		StylizedGrassRenderer.RegisterBender(this);
		if ((bool)trailRenderer)
		{
			trailRenderer.forceRenderingOff = true;
			trailRenderer.emitting = true;
		}
		if ((bool)lineRenderer)
		{
			lineRenderer.forceRenderingOff = true;
			lineRenderer.generateLightingData = true;
		}
	}

	private void OnDisable()
	{
		StylizedGrassRenderer.UnRegisterBender(this);
		if ((bool)trailRenderer)
		{
			trailRenderer.emitting = false;
		}
	}

	public void SwitchLayer(int layerNum)
	{
		if (layerNum != sortingLayer)
		{
			StylizedGrassRenderer.UnRegisterBender(this);
			sortingLayer = layerNum;
			StylizedGrassRenderer.RegisterBender(this);
		}
	}

	public void SwitchBenderType(GrassBenderBase.BenderType type)
	{
		benderType = type;
		if ((bool)trailRenderer && type != GrassBenderBase.BenderType.Trail)
		{
			trailRenderer = null;
		}
		if ((bool)meshRenderer && type != GrassBenderBase.BenderType.Mesh)
		{
			meshFilter = null;
			meshRenderer = null;
		}
		if ((bool)meshRenderer && type == GrassBenderBase.BenderType.Mesh)
		{
			meshFilter = meshRenderer.gameObject.GetComponent<MeshFilter>();
		}
		if ((bool)particleSystem && type != GrassBenderBase.BenderType.ParticleSystem)
		{
			particleSystem = null;
		}
		if ((bool)particleSystem && type == GrassBenderBase.BenderType.ParticleSystem)
		{
			particleRenderer = particleSystem.gameObject.GetComponent<ParticleSystemRenderer>();
			psGrad = particleSystem.GetComponent<ParticleSystem.ColorOverLifetimeModule>();
		}
		if ((bool)lineRenderer && type != GrassBenderBase.BenderType.Line)
		{
			lineRenderer = null;
		}
		if (!lineRenderer && type == GrassBenderBase.BenderType.Line)
		{
			lineRenderer = GetComponent<LineRenderer>();
			lineRenderer.generateLightingData = true;
		}
	}

	private void OnDrawGizmosSelected()
	{
		if ((bool)meshFilter && benderType == GrassBenderBase.BenderType.Mesh && (bool)meshFilter.sharedMesh)
		{
			Gizmos.color = new Color(0.5f, 0.75f, 1f, 0.5f);
			Gizmos.DrawWireMesh(meshFilter.sharedMesh, 0, meshFilter.transform.position + new Vector3(0f, heightOffset, 0f), meshFilter.transform.rotation, meshFilter.transform.lossyScale * scaleMultiplier);
			Gizmos.color = new Color(0.5f, 0.75f, 1f, 0.3f);
			Gizmos.DrawMesh(meshFilter.sharedMesh, 0, meshFilter.transform.position + new Vector3(0f, heightOffset, 0f), meshFilter.transform.rotation, meshFilter.transform.lossyScale * scaleMultiplier);
		}
	}
}
