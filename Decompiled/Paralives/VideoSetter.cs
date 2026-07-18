using System.Collections.Generic;
using Setting;
using Unity.Mathematics;

public class VideoSetter : SetterBase
{
	public VideoSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Video>();
		Type = typeof(Video);
	}

	public void SetScreenResolution(int2 screenResolution)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScreenResolution", typeof(int2), -1, 0uL));
		SetFieldValue(screenResolution);
	}

	public void SetCharacterTextureQuality(ulong characterTextureQuality)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterTextureQuality", typeof(ulong), -1, 0uL));
		SetFieldValue(characterTextureQuality);
	}

	public void SetEnvironmentTextureQuality(ulong environmentTextureQuality)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnvironmentTextureQuality", typeof(ulong), -1, 0uL));
		SetFieldValue(environmentTextureQuality);
	}

	public void SetFrameRateCap(ulong frameRateCap)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FrameRateCap", typeof(ulong), -1, 0uL));
		SetFieldValue(frameRateCap);
	}

	public void SetIsFullScreen(bool isFullScreen)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("IsFullScreen", typeof(bool), -1, 0uL));
		SetFieldValue(isFullScreen);
	}

	public void SetVerticalSync(bool verticalSync)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("VerticalSync", typeof(bool), -1, 0uL));
		SetFieldValue(verticalSync);
	}

	public void SetLODQualityLevel(LODQualityLevel lODQualityLevel)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LODQualityLevel", typeof(LODQualityLevel), -1, 0uL));
		SetFieldValue(lODQualityLevel);
	}

	public void SetGrassAndTerrain3DMeshRenderingDistance(ulong grassAndTerrain3DMeshRenderingDistance)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GrassAndTerrain3DMeshRenderingDistance", typeof(ulong), -1, 0uL));
		SetFieldValue(grassAndTerrain3DMeshRenderingDistance);
	}

	public VideoSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
