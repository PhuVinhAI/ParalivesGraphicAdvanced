using System;
using System.Collections.Generic;
using Setting;

public class SurfacesSetter : SetterBase
{
	public ActionSetter ActivateMipMapsForSurfaceTextures
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActivateMipMapsForSurfaceTextures", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionGenerateTextureQualitiesForAllSurfaces
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionGenerateTextureQualitiesForAllSurfaces", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter RegenerateAllThumbnails
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("RegenerateAllThumbnails", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter GenerateNewThumbnails
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("GenerateNewThumbnails", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public SurfacesSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Surfaces>();
		Type = typeof(Surfaces);
	}

	public SurfaceSetter AllSurfaces_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSurfaces", typeof(Surface[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSurfaces", typeof(Surface), index, guid));
		return new SurfaceSetter
		{
			Setter = this
		};
	}

	public void AllSurfaces_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSurfaces", typeof(Surface[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllSurfaces_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSurfaces", typeof(Surface[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultWallSurface(ulong defaultWallSurface)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultWallSurface", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultWallSurface);
	}

	public void SetDefaultWallTopSurface(ulong defaultWallTopSurface)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultWallTopSurface", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultWallTopSurface);
	}

	public void SetDefaultFloorSurface(ulong defaultFloorSurface)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultFloorSurface", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultFloorSurface);
	}

	public void SetDefaultCeilingSurface(ulong defaultCeilingSurface)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultCeilingSurface", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultCeilingSurface);
	}

	public void SetDefaultCeilingSwatch(ulong defaultCeilingSwatch)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultCeilingSwatch", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultCeilingSwatch);
	}

	public SurfaceGroupSetter SurfaceGroups_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SurfaceGroups", typeof(SurfaceGroup[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("SurfaceGroups", typeof(SurfaceGroup), index, guid));
		return new SurfaceGroupSetter
		{
			Setter = this
		};
	}

	public void SurfaceGroups_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SurfaceGroups", typeof(SurfaceGroup[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void SurfaceGroups_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SurfaceGroups", typeof(SurfaceGroup[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultLightingMethod(ShaderLightingMethod defaultLightingMethod)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultLightingMethod", typeof(ShaderLightingMethod), -1, 0uL));
		SetFieldValue(defaultLightingMethod);
	}

	public void SetDefaultSmoothness(float defaultSmoothness)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultSmoothness", typeof(float), -1, 0uL));
		SetFieldValue(defaultSmoothness);
	}

	public void SetDefaultNoiseScale(float defaultNoiseScale)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultNoiseScale", typeof(float), -1, 0uL));
		SetFieldValue(defaultNoiseScale);
	}

	public void SetEnableMaterialBatching(bool enableMaterialBatching)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableMaterialBatching", typeof(bool), -1, 0uL));
		SetFieldValue(enableMaterialBatching);
	}

	public SurfacesSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
