using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class SwatchManager : MonoBehaviour
{
	public static Swatches SwatchSettings => Settings.Get<Swatches>();

	public static SwatchManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public bool CompareColors(Color[] colorsA, Color[] colorsB)
	{
		if (colorsA == null || colorsB == null || colorsA.Length != colorsB.Length)
		{
			return false;
		}
		for (int i = 0; i < colorsA.Length; i++)
		{
			if (colorsA[i] != colorsB[i])
			{
				return false;
			}
		}
		return true;
	}

	public bool CompareColorsBasedOnFirstArray(Color[] colorsA, Color[] colorsB)
	{
		if (colorsA == null || colorsB == null || colorsA.Length > colorsB.Length)
		{
			return false;
		}
		for (int i = 0; i < colorsA.Length; i++)
		{
			if (colorsA[i] != colorsB[i])
			{
				return false;
			}
		}
		return true;
	}

	public Swatch GetSwatchByColor(Color[] colors, ulong groupGUID = 0uL)
	{
		if (colors == null || colors.Length == 0)
		{
			return null;
		}
		Swatch[] allSwatches = SwatchSettings.AllSwatches;
		foreach (Swatch swatch in allSwatches)
		{
			if (swatch != null && (groupGUID == 0L || swatch.SwatchGroup == groupGUID) && colors.Length == swatch.SwatchColors.Length && swatch.HasSameColors(colors))
			{
				return swatch;
			}
		}
		return null;
	}

	public Color[] GetColorsForObject(ulong swatchGroup, ulong defaultSwatch)
	{
		Swatch swatchForObject = GetSwatchForObject(swatchGroup, defaultSwatch);
		Color[] result = GetNullColors();
		if (swatchForObject != null)
		{
			result = swatchForObject.GetColors();
		}
		return result;
	}

	public Swatch GetSwatchForObject(ulong swatchGroup, ulong defaultSwatch)
	{
		Swatch swatch = null;
		if (defaultSwatch != 0L)
		{
			swatch = SwatchSettings.GetSwatchByGUID(defaultSwatch);
		}
		if (swatchGroup != 0L && (defaultSwatch == 0L || swatch == null))
		{
			swatch = GetFirstDefaultSwatchForGroup(swatchGroup);
		}
		return swatch;
	}

	public Color[] GetArrayOfColors(SwatchColor[] swatchColors)
	{
		if (swatchColors == null)
		{
			return GetNullColors();
		}
		Color[] array = new Color[swatchColors.Length];
		for (int i = 0; i < swatchColors.Length; i++)
		{
			array[i] = swatchColors[i].GetColor();
		}
		return array;
	}

	public List<Swatch> GetAllSwatchesForGroup(ulong groupGUID)
	{
		Swatch[] allSwatches = SwatchSettings.AllSwatches;
		List<Swatch> list = new List<Swatch>();
		Swatch[] array = allSwatches;
		foreach (Swatch swatch in array)
		{
			if (swatch.SwatchGroup == groupGUID)
			{
				list.Add(swatch);
			}
		}
		return list;
	}

	public Swatch GetFirstDefaultSwatchForItem(ulong itemGUID)
	{
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemGUID);
		if (itemByGUID.SwatchGroup == 0L)
		{
			return null;
		}
		return GetFirstDefaultSwatchForGroup(itemByGUID.SwatchGroup);
	}

	public Swatch GetFirstDefaultSwatchForGroup(ulong groupGUID, SwatchThumbnailType swatchType = SwatchThumbnailType.FourColors)
	{
		Swatch[] allSwatches = SwatchSettings.AllSwatches;
		foreach (Swatch swatch in allSwatches)
		{
			if (swatch.SwatchGroup == groupGUID)
			{
				return swatch;
			}
		}
		return CreateNewSwatchForGroup(groupGUID, swatchType);
	}

	public Swatch GetRandomSwatchForGroup(ulong groupGUID, SwatchThumbnailType swatchThumbnailType = SwatchThumbnailType.OneColor)
	{
		Swatch[] allSwatches = SwatchSettings.AllSwatches;
		List<Swatch> list = new List<Swatch>();
		Swatch[] array = allSwatches;
		foreach (Swatch swatch in array)
		{
			if (swatch.SwatchGroup == groupGUID)
			{
				list.Add(swatch);
			}
		}
		if (list.Count == 0)
		{
			return CreateNewSwatchForGroup(groupGUID, swatchThumbnailType);
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	public bool SwatchGroupExists(ulong groupGUID)
	{
		SwatchGroup[] swatchGroups = SwatchSettings.SwatchGroups;
		for (int i = 0; i < swatchGroups.Length; i++)
		{
			if (swatchGroups[i].GUID == groupGUID)
			{
				return true;
			}
		}
		return false;
	}

	private Swatch CreateNewSwatchForGroup(ulong groupGUID, SwatchThumbnailType swatchThumbnailType = SwatchThumbnailType.OneColor)
	{
		SwatchColor[] array = new SwatchColor[(int)swatchThumbnailType];
		for (int i = 0; i < (int)swatchThumbnailType; i++)
		{
			array[i] = new SwatchColor
			{
				GUID = AssetManager.GetNewGUID(),
				Color = Color.white
			};
		}
		Swatch swatch = new Swatch
		{
			GUID = AssetManager.GetNewGUID(),
			SwatchGroup = groupGUID,
			SwatchColors = array
		};
		AddSwatchToList(swatch);
		return swatch;
	}

	public Swatch BuildTemporarySwatch(ulong groupGUID, Color[] colors)
	{
		if (colors == null)
		{
			colors = GetNullColors();
		}
		Swatch swatch = new Swatch();
		SwatchColor[] array = new SwatchColor[colors.Length];
		swatch.SwatchGroup = groupGUID;
		for (int i = 0; i < colors.Length; i++)
		{
			array[i] = new SwatchColor
			{
				GUID = AssetManager.GetNewGUID(),
				Color = colors[i]
			};
		}
		swatch.SwatchColors = array;
		return swatch;
	}

	public Color[] GetNullColors()
	{
		Color[] array = new Color[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Color.cyan;
		}
		return array;
	}

	private int GetSwatchIndex(Swatch swatch)
	{
		Swatches swatchSettings = SwatchSettings;
		for (int i = 0; i < swatchSettings.AllSwatches.Length; i++)
		{
			if (swatchSettings.AllSwatches[i].GUID == swatch.GUID)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetSwatchIndex(ulong swatchGUID)
	{
		return GetSwatchIndex(SwatchSettings.GetSwatchByGUID(swatchGUID));
	}

	public int GetIndexOfSwatchInSwatchGroup(ulong swatchGroup, ulong swatch)
	{
		List<Swatch> allSwatchesForGroup = GetAllSwatchesForGroup(swatchGroup);
		if (allSwatchesForGroup == null)
		{
			return -1;
		}
		for (int i = 0; i < allSwatchesForGroup.Count; i++)
		{
			if (allSwatchesForGroup[i].GUID == swatch)
			{
				return i;
			}
		}
		return -1;
	}

	public void ChangeSwatchColorLength(Swatch swatch, int length)
	{
		int swatchIndex = GetSwatchIndex(swatch);
		if (swatchIndex == -1)
		{
			return;
		}
		SwatchColor[] array = new SwatchColor[length];
		for (int i = 0; i < length; i++)
		{
			if (i < swatch.SwatchColors.Length)
			{
				array[i] = swatch.SwatchColors[i];
			}
		}
		int num = swatch.SwatchColors.Length;
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(swatchIndex, swatch.GUID).SwatchColors_SetArraySize(length);
		for (int j = num; j < length; j++)
		{
			array[j] = new SwatchColor
			{
				GUID = AssetManager.GetNewGUID(),
				Color = Color.white
			};
			Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(swatchIndex, swatch.GUID).SwatchColors_GetArrayElement(j, array[j].GUID).SetColor(Color.white);
		}
		swatch.SwatchColors = array;
	}

	public void AddSwatchToList(Swatch swatch)
	{
		Swatches swatchSettings = SwatchSettings;
		int index = swatchSettings.AllSwatches.Length;
		Settings.SwatchesSetterAPI.AllSwatches_SetArraySize(swatchSettings.AllSwatches.Length + 1);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(index, swatch.GUID).SetGUID(swatch.GUID);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(index, swatch.GUID).SetCustomModGUID(swatch.CustomModGUID);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(index, swatch.GUID).SetSwatchGroup(swatch.SwatchGroup);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(index, swatch.GUID).SetUserCreated(swatch.UserCreated);
		if (swatch.Pattern != 0L)
		{
			Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(index, swatch.GUID).SetPattern(swatch.Pattern);
		}
		if (swatch.SwatchColors == null)
		{
			return;
		}
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(index, swatch.GUID).SwatchColors_SetArraySize(swatch.SwatchColors.Length);
		for (int i = 0; i < swatch.SwatchColors.Length; i++)
		{
			SwatchColor swatchColor = swatch.SwatchColors[i];
			Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(index, swatch.GUID).SwatchColors_GetArrayElement(i, swatchColor.GUID).SetGUID(swatchColor.GUID);
			Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(index, swatch.GUID).SwatchColors_GetArrayElement(i, swatchColor.GUID).SetColor(swatchColor.GetColor());
			if (swatchColor.SurfaceOverride != 0L)
			{
				Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(index, swatch.GUID).SwatchColors_GetArrayElement(i, swatchColor.GUID).SetSurfaceOverride(swatchColor.SurfaceOverride);
			}
		}
	}

	public void RemoveSwatchFromList(Swatch swatch)
	{
		int swatchIndex = GetSwatchIndex(swatch);
		if (swatchIndex != -1)
		{
			Settings.SwatchesSetterAPI.AllSwatches_RemoveAtIndex(swatchIndex);
		}
	}

	public void SwitchSwatches(int indexFrom, int indexTo)
	{
		Swatch swatch = SwatchSettings.AllSwatches[indexFrom].Copy();
		Swatch swatch2 = SwatchSettings.AllSwatches[indexTo].Copy();
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexFrom, swatch2.GUID).SetGUID(swatch2.GUID);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexFrom, swatch2.GUID).SwatchColors_SetArraySize(swatch2.SwatchColors.Length);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexFrom, swatch2.GUID).SetSwatchGroup(swatch2.SwatchGroup);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexFrom, swatch2.GUID).SetPattern(swatch2.Pattern);
		for (int i = 0; i < swatch2.SwatchColors.Length; i++)
		{
			Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexFrom, swatch2.GUID).SwatchColors_GetArrayElement(i, swatch2.SwatchColors[i].GUID).SetPaletteColor(swatch2.SwatchColors[i].PaletteColor);
			Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexFrom, swatch2.GUID).SwatchColors_GetArrayElement(i, swatch2.SwatchColors[i].GUID).SetColor(swatch2.SwatchColors[i].Color);
		}
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexTo, swatch.GUID).SetGUID(swatch.GUID);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexTo, swatch.GUID).SwatchColors_SetArraySize(swatch.SwatchColors.Length);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexTo, swatch.GUID).SetSwatchGroup(swatch.SwatchGroup);
		Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexTo, swatch.GUID).SetPattern(swatch.Pattern);
		for (int j = 0; j < swatch.SwatchColors.Length; j++)
		{
			Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexTo, swatch.GUID).SwatchColors_GetArrayElement(j, swatch.SwatchColors[j].GUID).SetColor(swatch.SwatchColors[j].Color);
			Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(indexTo, swatch.GUID).SwatchColors_GetArrayElement(j, swatch.SwatchColors[j].GUID).SetPaletteColor(swatch.SwatchColors[j].PaletteColor);
		}
	}

	private int GetSwatchGroup(SwatchGroup swatchGroup)
	{
		SwatchGroup[] swatchGroups = SwatchSettings.SwatchGroups;
		for (int i = 0; i < swatchGroups.Length; i++)
		{
			if (swatchGroups[i].GUID == swatchGroup.GUID)
			{
				return i;
			}
		}
		return -1;
	}

	public void AddSwatchGroupToList(SwatchGroup newGroup)
	{
		int num = SwatchSettings.SwatchGroups.Length;
		Settings.SwatchesSetterAPI.SwatchGroups_SetArraySize(num + 1);
		Settings.SwatchesSetterAPI.SwatchGroups_GetArrayElement(num, newGroup.GUID).SetGUID(newGroup.GUID);
		Settings.SwatchesSetterAPI.SwatchGroups_GetArrayElement(num, newGroup.GUID).SetDisplayName(newGroup.DisplayName);
	}

	public void AddColorZoneNameToList(ColorZoneName newZoneName)
	{
		int num = SwatchSettings.ColorZoneNames.Length;
		Settings.SwatchesSetterAPI.ColorZoneNames_SetArraySize(num + 1);
		Settings.SwatchesSetterAPI.ColorZoneNames_GetArrayElement(num, newZoneName.GUID).SetGUID(newZoneName.GUID);
		Settings.SwatchesSetterAPI.ColorZoneNames_GetArrayElement(num, newZoneName.GUID).SetDisplayName(newZoneName.DisplayName);
	}

	private int GetPaletteIndex(Palette palette)
	{
		Palette[] palettes = SwatchSettings.Palettes;
		for (int i = 0; i < palettes.Length; i++)
		{
			if (palettes[i].GUID == palette.GUID)
			{
				return i;
			}
		}
		return -1;
	}

	public void ChangePaletteName(Palette palette, string newName)
	{
		int paletteIndex = GetPaletteIndex(palette);
		if (paletteIndex != -1)
		{
			Settings.SwatchesSetterAPI.Palettes_GetArrayElement(paletteIndex, palette.GUID).SetDisplayName(newName);
		}
	}

	public void AddPaletteToList(Palette palette)
	{
		int num = SwatchSettings.Palettes.Length;
		Settings.SwatchesSetterAPI.Palettes_SetArraySize(num + 1);
		Settings.SwatchesSetterAPI.Palettes_GetArrayElement(num, palette.GUID).SetGUID(palette.GUID);
		Settings.SwatchesSetterAPI.Palettes_GetArrayElement(num, palette.GUID).SetDisplayName(palette.DisplayName);
	}

	public void RemovePaletteFromList(Palette palette)
	{
		int paletteIndex = GetPaletteIndex(palette);
		if (paletteIndex != -1)
		{
			Settings.SwatchesSetterAPI.Palettes_RemoveAtIndex(paletteIndex);
		}
	}

	private int GetPaletteColorIndex(PaletteColor paletteColor)
	{
		PaletteColor[] paletteColors = SwatchSettings.PaletteColors;
		for (int i = 0; i < paletteColors.Length; i++)
		{
			if (paletteColors[i].GUID == paletteColor.GUID)
			{
				return i;
			}
		}
		return -1;
	}

	public void ChangePaletteColorColor(PaletteColor paletteColor, Color color)
	{
		int paletteColorIndex = GetPaletteColorIndex(paletteColor);
		if (paletteColorIndex != -1)
		{
			Settings.SwatchesSetterAPI.PaletteColors_GetArrayElement(paletteColorIndex, paletteColor.GUID).SetColor(color);
		}
	}

	public void ChangePaletteColorName(PaletteColor paletteColor, string newName)
	{
		int paletteColorIndex = GetPaletteColorIndex(paletteColor);
		if (paletteColorIndex != -1)
		{
			Settings.SwatchesSetterAPI.PaletteColors_GetArrayElement(paletteColorIndex, paletteColor.GUID).SetDisplayName(newName);
		}
	}

	public void ChangePaletteColorPalette(PaletteColor paletteColor, ulong palette)
	{
		int paletteColorIndex = GetPaletteColorIndex(paletteColor);
		if (paletteColorIndex != -1)
		{
			Settings.SwatchesSetterAPI.PaletteColors_GetArrayElement(paletteColorIndex, paletteColor.GUID).SetPalette(palette);
		}
	}

	public void AddPaletteColorToList(PaletteColor paletteColor)
	{
		int num = SwatchSettings.PaletteColors.Length;
		Settings.SwatchesSetterAPI.PaletteColors_SetArraySize(num + 1);
		Settings.SwatchesSetterAPI.PaletteColors_GetArrayElement(num, paletteColor.GUID).SetGUID(paletteColor.GUID);
		Settings.SwatchesSetterAPI.PaletteColors_GetArrayElement(num, paletteColor.GUID).SetDisplayName(paletteColor.DisplayName);
		Settings.SwatchesSetterAPI.PaletteColors_GetArrayElement(num, paletteColor.GUID).SetColor(paletteColor.Color);
		Settings.SwatchesSetterAPI.PaletteColors_GetArrayElement(num, paletteColor.GUID).SetPalette(paletteColor.Palette);
	}

	public void RemovePaletteColorFromList(PaletteColor paletteColor)
	{
		int paletteColorIndex = GetPaletteColorIndex(paletteColor);
		if (paletteColorIndex != -1)
		{
			Settings.SwatchesSetterAPI.PaletteColors_RemoveAtIndex(paletteColorIndex);
		}
	}

	public int GetColorZoneIndexFromTriangleIndex(MeshCollider collider, int triangleIndex)
	{
		Mesh mesh = collider.GetComponent<MeshFilter>().mesh;
		if (mesh.colors.Length <= mesh.triangles[triangleIndex] * 3)
		{
			return -1;
		}
		Color color = mesh.colors[mesh.triangles[triangleIndex] * 3];
		float r = color.r;
		float g = color.g;
		float b = color.b;
		if (r == 1f)
		{
			if (g == 0f)
			{
				if (b == 0f)
				{
					return 1;
				}
			}
			else if (g == 1f && b == 1f)
			{
				return 0;
			}
		}
		else if (r == 0f)
		{
			if (g == 1f)
			{
				if (b == 0f)
				{
					return 2;
				}
			}
			else if (g == 0f)
			{
				if (b == 1f)
				{
					return 3;
				}
				if (b == 0f)
				{
					return 0;
				}
			}
		}
		return -1;
	}
}
