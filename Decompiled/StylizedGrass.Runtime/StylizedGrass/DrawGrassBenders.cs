using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StylizedGrass;

public class DrawGrassBenders : ScriptableRendererFeature
{
	public class DrawGrassBendersPass : ScriptableRenderPass
	{
		private const string profilerTag = "Draw Grass Benders";

		private ProfilingSampler profilerSampler;

		private MaterialPropertyBlock props;

		public static RenderTargetIdentifier bendVectorRT;

		private int bendVectorID = Shader.PropertyToID(StylizedGrassRenderer.VECTOR_MAP_PARAM);

		private int bendMapInputID = Shader.PropertyToID("_BendMapInput");

		private int paramsID = Shader.PropertyToID("_Params");

		private Plane[] frustrumPlanes = new Plane[6];

		private Material m_MaskMat;

		private const string MASK_SHADER_NAME = "Hidden/Nature/Grass BendRenderer";

		private bool enableEdgeMasking;

		private bool trailEnabled;

		private MeshRenderer m_MeshRenderer;

		private TrailRenderer m_TrailRenderer;

		private LineRenderer m_LineRenderer;

		private ParticleSystemRenderer m_ParticleRenderer;

		public ParticleSystem.ColorOverLifetimeModule m_ParticleRendererGrad;

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			if (!m_MaskMat)
			{
				m_MaskMat = new Material(Shader.Find("Hidden/Nature/Grass BendRenderer"));
			}
			enableEdgeMasking = false;
			if ((bool)StylizedGrassRenderer.Instance)
			{
				enableEdgeMasking = StylizedGrassRenderer.Instance.maskEdges;
			}
			if (enableEdgeMasking)
			{
				cmd.GetTemporaryRT(bendVectorID, cameraTextureDescriptor);
				cmd.SetGlobalTexture(bendVectorID, bendVectorID);
			}
			if (props == null)
			{
				props = new MaterialPropertyBlock();
			}
			if (profilerSampler == null)
			{
				profilerSampler = new ProfilingSampler("Draw Grass Benders");
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(profilerSampler.name);
			GeometryUtility.CalculateFrustumPlanes(StylizedGrassRenderer.Instance.renderCam, frustrumPlanes);
			using (new ProfilingScope(commandBuffer, profilerSampler))
			{
				foreach (KeyValuePair<int, List<GrassBender>> grassBender in StylizedGrassRenderer.GrassBenders)
				{
					foreach (GrassBender item in grassBender.Value)
					{
						if (!item.enabled)
						{
							continue;
						}
						props.SetVector(paramsID, new Vector4(item.strength, item.heightOffset, item.pushStrength, item.scaleMultiplier));
						if (item.benderType == GrassBenderBase.BenderType.Trail)
						{
							if (!item.trailRenderer || !item.trailRenderer.emitting || !GeometryUtility.TestPlanesAABB(frustrumPlanes, item.trailRenderer.bounds))
							{
								continue;
							}
							m_TrailRenderer = item.trailRenderer;
							m_TrailRenderer.SetPropertyBlock(props);
							m_TrailRenderer.emitting = item.gameObject.activeInHierarchy;
							m_TrailRenderer.generateLightingData = true;
							m_TrailRenderer.widthMultiplier = item.trailRadius;
							m_TrailRenderer.time = item.trailLifetime;
							m_TrailRenderer.minVertexDistance = item.trailAccuracy;
							m_TrailRenderer.widthCurve = item.widthOverLifetime;
							m_TrailRenderer.colorGradient = GrassBenderBase.GetGradient(item.strengthOverLifetime);
							trailEnabled = (m_TrailRenderer.enabled ? true : false);
							if (!trailEnabled)
							{
								m_TrailRenderer.enabled = true;
							}
							if (item.bakedMesh == null)
							{
								item.bakedMesh = new Mesh();
							}
							m_TrailRenderer.BakeMesh(item.bakedMesh, renderingData.cameraData.camera);
							commandBuffer.DrawMesh(item.bakedMesh, Matrix4x4.identity, GrassBenderBase.TrailMaterial, 0, item.alphaBlending ? 1 : 0, props);
							if (!trailEnabled)
							{
								m_TrailRenderer.enabled = false;
							}
						}
						if (item.benderType == GrassBenderBase.BenderType.ParticleSystem)
						{
							if (!item.particleSystem || !GeometryUtility.TestPlanesAABB(frustrumPlanes, item.particleRenderer.bounds))
							{
								continue;
							}
							m_ParticleRenderer = item.particleRenderer;
							m_ParticleRenderer.SetPropertyBlock(props);
							ParticleSystem.ColorOverLifetimeModule colorOverLifetime = item.particleSystem.colorOverLifetime;
							colorOverLifetime.enabled = true;
							colorOverLifetime.color = GrassBenderBase.GetGradient(item.strengthOverLifetime);
							bool flag = item.particleSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local;
							if (!item.bakedMesh)
							{
								item.bakedMesh = new Mesh();
							}
							m_ParticleRenderer.BakeMesh(item.bakedMesh, renderingData.cameraData.camera);
							commandBuffer.DrawMesh(item.bakedMesh, flag ? m_ParticleRenderer.localToWorldMatrix : Matrix4x4.identity, GrassBenderBase.MeshMaterial, 0, item.alphaBlending ? 1 : 0, props);
							if (item.hasParticleTrails)
							{
								if (!item.particleTrailMesh)
								{
									item.particleTrailMesh = new Mesh();
								}
								m_ParticleRenderer.BakeTrailsMesh(item.particleTrailMesh, renderingData.cameraData.camera);
								commandBuffer.DrawMesh(item.particleTrailMesh, flag ? m_ParticleRenderer.localToWorldMatrix : Matrix4x4.identity, GrassBenderBase.TrailMaterial, 1, item.alphaBlending ? 1 : 0, props);
							}
						}
						if (item.benderType == GrassBenderBase.BenderType.Mesh)
						{
							if (!item.meshRenderer || !GeometryUtility.TestPlanesAABB(frustrumPlanes, item.meshRenderer.bounds))
							{
								continue;
							}
							m_MeshRenderer = item.meshRenderer;
							m_MeshRenderer.SetPropertyBlock(props);
							commandBuffer.DrawRenderer(m_MeshRenderer, GrassBenderBase.MeshMaterial, 0, item.alphaBlending ? 1 : 0);
						}
						if (item.benderType == GrassBenderBase.BenderType.Line && !(item.lineRenderer == null) && GeometryUtility.TestPlanesAABB(frustrumPlanes, item.lineRenderer.bounds))
						{
							m_LineRenderer = item.lineRenderer;
							m_LineRenderer.SetPropertyBlock(props);
							if (item.bakedMesh == null)
							{
								item.bakedMesh = new Mesh();
							}
							m_LineRenderer.BakeMesh(item.bakedMesh, renderingData.cameraData.camera);
							commandBuffer.DrawMesh(item.bakedMesh, m_LineRenderer.useWorldSpace ? Matrix4x4.identity : m_LineRenderer.transform.localToWorldMatrix, GrassBenderBase.TrailMaterial, 0, item.alphaBlending ? 1 : 0, props);
						}
					}
				}
				if (enableEdgeMasking)
				{
					commandBuffer.SetGlobalTexture(bendMapInputID, BuiltinRenderTextureType.CurrentActive);
					commandBuffer.Blit(BuiltinRenderTextureType.CurrentActive, bendVectorID, m_MaskMat);
				}
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			cmd.ReleaseTemporaryRT(bendVectorID);
		}
	}

	public DrawGrassBendersPass m_ScriptablePass;

	public static string AssetName = "GrassBendRenderer";

	public override void Create()
	{
		m_ScriptablePass = new DrawGrassBendersPass();
		m_ScriptablePass.renderPassEvent = RenderPassEvent.AfterRendering;
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		renderer.EnqueuePass(m_ScriptablePass);
	}
}
