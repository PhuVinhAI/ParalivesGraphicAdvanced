using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace StylizedGrass;

public static class PipelineUtilities
{
	private const string renderDataListFieldName = "m_RendererDataList";

	public static ForwardRendererData GetRenderer(string assetName)
	{
		Debug.LogError("StylizedGrass.PipelineUtilities.GetRenderer() cannot be called in a build, it requires AssetDatabase. References to renderers should be saved beforehand!");
		return null;
	}

	public static void ValidatePipelineRenderers(ScriptableRendererData pass)
	{
		if (pass == null)
		{
			Debug.LogError("Pass is null");
			return;
		}
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
		ScriptableRendererData[] array = (ScriptableRendererData[])typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", bindingAttr).GetValue(UniversalRenderPipeline.asset);
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == pass)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			AddRendererToPipeline(pass);
		}
	}

	private static void AddRendererToPipeline(ScriptableRendererData pass)
	{
		if (!(pass == null))
		{
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
			ScriptableRendererData[] array = (ScriptableRendererData[])typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", bindingAttr).GetValue(UniversalRenderPipeline.asset);
			List<ScriptableRendererData> list = new List<ScriptableRendererData>();
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(array[i]);
			}
			list.Add(pass);
			typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", bindingAttr).SetValue(UniversalRenderPipeline.asset, list.ToArray());
		}
	}

	public static void RemoveRendererFromPipeline(ScriptableRendererData pass)
	{
		if (!(pass == null))
		{
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
			List<ScriptableRendererData> list = new List<ScriptableRendererData>((ScriptableRendererData[])typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", bindingAttr).GetValue(UniversalRenderPipeline.asset));
			if (list.Contains(pass))
			{
				list.Remove(pass);
			}
			typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", bindingAttr).SetValue(UniversalRenderPipeline.asset, list.ToArray());
		}
	}

	public static void AssignRendererToCamera(UniversalAdditionalCameraData camData, ScriptableRendererData pass)
	{
		if ((bool)UniversalRenderPipeline.asset)
		{
			if (!pass)
			{
				return;
			}
			ScriptableRendererData[] array = (ScriptableRendererData[])typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(UniversalRenderPipeline.asset);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == pass)
				{
					camData.SetRenderer(i);
				}
			}
		}
		else
		{
			Debug.LogError("[StylizedGrassRenderer] No Universal Render Pipeline is currently active.");
		}
	}
}
