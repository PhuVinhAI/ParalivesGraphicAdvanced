using UnityEngine.Rendering;

namespace TriLibCore.Utils;

public static class GraphicsSettingsUtils
{
	public static bool IsUsingStandardPipeline => GraphicsSettings.renderPipelineAsset == null;

	public static bool IsUsingUniversalPipeline
	{
		get
		{
			if (GraphicsSettings.renderPipelineAsset != null)
			{
				if (!GraphicsSettings.renderPipelineAsset.name.StartsWith("UniversalRenderPipeline"))
				{
					return GraphicsSettings.renderPipelineAsset.name.StartsWith("UniversalRP");
				}
				return true;
			}
			return false;
		}
	}

	public static bool IsUsingHDRPPipeline
	{
		get
		{
			if (GraphicsSettings.renderPipelineAsset != null)
			{
				return GraphicsSettings.renderPipelineAsset.name.Contains("HD");
			}
			return false;
		}
	}
}
