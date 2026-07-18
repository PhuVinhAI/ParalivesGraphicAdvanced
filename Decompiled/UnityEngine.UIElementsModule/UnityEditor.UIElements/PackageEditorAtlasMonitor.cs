using System;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.UIR;

namespace UnityEditor.UIElements;

internal static class PackageEditorAtlasMonitor
{
	private class TexturePostProcessor
	{
		public static int importedTexturesCount;

		public static int importedVectorImagesCount;

		public TexturePostProcessor()
		{
			EditorAtlasMonitorBridge.OnPostprocessTexture = OnPostprocessTexture;
			EditorAtlasMonitorBridge.OnPostprocessAllAssets = OnPostprocessAllAssets;
		}

		public void OnPostprocessTexture(Texture2D texture)
		{
			importedTexturesCount++;
		}

		private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
		{
			foreach (string path in importedAssets)
			{
				if (Path.GetExtension(path) == ".svg")
				{
					importedVectorImagesCount++;
				}
			}
		}
	}

	private static TexturePostProcessor s_TexturePostProcessor = new TexturePostProcessor();

	private static ColorSpace m_LastColorSpace;

	private static int m_LastImportedTexturesCount;

	private static int m_LastImportedVectorImagesCount;

	private static RenderTexture m_RenderTexture;

	public static void StaticInit()
	{
		RenderChain.OnPreRender = (Action)Delegate.Combine(RenderChain.OnPreRender, new Action(OnPreRender));
	}

	public static void OnPreRender()
	{
		bool flag = CheckForColorSpaceChange();
		bool flag2 = CheckForImportedTextures();
		bool flag3 = CheckForImportedVectorImages();
		bool flag4 = CheckForRenderTexturesTrashed();
		if (flag || flag2 || flag4)
		{
			UIRAtlasManager.MarkAllForReset();
			VectorImageManager.MarkAllForReset();
		}
		else if (flag || flag3)
		{
			VectorImageManager.MarkAllForReset();
		}
	}

	private static bool CheckForColorSpaceChange()
	{
		ColorSpace activeColorSpace = QualitySettings.activeColorSpace;
		if (m_LastColorSpace == activeColorSpace)
		{
			return false;
		}
		m_LastColorSpace = activeColorSpace;
		return true;
	}

	private static bool CheckForImportedTextures()
	{
		int importedTexturesCount = TexturePostProcessor.importedTexturesCount;
		if (m_LastImportedTexturesCount == importedTexturesCount)
		{
			return false;
		}
		m_LastImportedTexturesCount = importedTexturesCount;
		return true;
	}

	private static bool CheckForImportedVectorImages()
	{
		int importedVectorImagesCount = TexturePostProcessor.importedVectorImagesCount;
		if (m_LastImportedVectorImagesCount == importedVectorImagesCount)
		{
			return false;
		}
		m_LastImportedVectorImagesCount = importedVectorImagesCount;
		return true;
	}

	private static bool CheckForRenderTexturesTrashed()
	{
		if (m_RenderTexture == null)
		{
			m_RenderTexture = new RenderTexture(1, 1, 0, RenderTextureFormat.ARGB32);
			m_RenderTexture.Create();
			return true;
		}
		if (!m_RenderTexture.IsCreated())
		{
			m_RenderTexture.Create();
			return true;
		}
		return false;
	}
}
