using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
[TranslatedLabel("Settings_VideoOptions_")]
public class Video : SettingBase
{
	[ScreenResolutionInspector]
	public int2 ScreenResolution;

	[AlwaysHidden]
	[SettingItemReference(typeof(Performance), "TextureQualities", false)]
	public ulong CharacterTextureQuality;

	[SettingItemReference(typeof(Performance), "TextureQualities", false)]
	public ulong EnvironmentTextureQuality;

	[SettingItemReference(typeof(Performance), "FrameRateCaps", false)]
	public ulong FrameRateCap;

	public bool IsFullScreen = true;

	public bool VerticalSync;

	[TranslatedText("LODQualityLevel_", "")]
	public LODQualityLevel LODQualityLevel;

	[SettingItemReference(typeof(Terrain), "GrassAndTerrain3DMeshRenderingQualities", false)]
	public ulong GrassAndTerrain3DMeshRenderingDistance;

	public override void UpdateWhenDirty()
	{
		if (IsFullScreen != Screen.fullScreen)
		{
			Screen.fullScreen = IsFullScreen;
		}
		CheckFrameRateCapIsDirty();
		CheckVerticalSyncIsDirty();
		CheckLODIsDirty();
		foreach (TerrainChunkItem chunk in TerrainManager.Instance.Chunks)
		{
			chunk.IsTerrain3dMeshesDirty = true;
		}
	}

	public override void Start()
	{
		Screen.fullScreen = IsFullScreen;
		CheckFrameRateCapIsDirty();
		CheckVerticalSyncIsDirty();
		CheckLODIsDirty();
	}

	private void CheckVerticalSyncIsDirty()
	{
		if (VerticalSync)
		{
			if (QualitySettings.vSyncCount != 1)
			{
				QualitySettings.vSyncCount = 1;
			}
		}
		else if (QualitySettings.vSyncCount != 0)
		{
			QualitySettings.vSyncCount = 0;
		}
	}

	private void CheckFrameRateCapIsDirty()
	{
		FrameRateCap frameRateCapByGUID = Settings.Get<Performance>().GetFrameRateCapByGUID(Settings.Get<Video>().FrameRateCap);
		if (frameRateCapByGUID == null)
		{
			if (Application.targetFrameRate != 60)
			{
				Application.targetFrameRate = 60;
			}
			return;
		}
		int frameRateCapValue = frameRateCapByGUID.FrameRateCapValue;
		if (Application.targetFrameRate != frameRateCapValue)
		{
			Application.targetFrameRate = frameRateCapValue;
		}
	}

	private void CheckLODIsDirty()
	{
		LODQualityLevel lODQualityLevel = LODQualityLevel;
		LODQualities lODQualities = Settings.Get<Performance>().LODQualities;
		int num = lODQualityLevel switch
		{
			LODQualityLevel.Low => lODQualities.DistanceOnLow, 
			LODQualityLevel.Medium => lODQualities.DistanceOnMedium, 
			LODQualityLevel.High => lODQualities.DistanceOnHigh, 
			LODQualityLevel.VeryHigh => lODQualities.DistanceOnVeryHigh, 
			_ => 10, 
		};
		if (QualitySettings.lodBias != (float)num)
		{
			QualitySettings.lodBias = num;
		}
	}
}
