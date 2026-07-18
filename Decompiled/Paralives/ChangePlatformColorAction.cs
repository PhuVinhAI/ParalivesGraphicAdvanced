using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ChangePlatformColorAction : UndoRedoAction
{
	public ZoneWallPlatformObject Platform;

	public Color[] OldColors;

	public Color[] NewColors;

	public ulong OldSurfaceGUID;

	public ulong NewSurfaceGUID;

	public float OldTimeEdited;

	public float NewTimeEdited;

	public List<NodeObject> Nodes;

	public int Height;

	public override void Undo()
	{
		if (Platform == null)
		{
			Platform = ZoneManager.Instance.GetNewPlatformFromNodesAndHeight(Nodes, Height);
		}
		SetPlatformColor(OldColors, OldSurfaceGUID, OldTimeEdited);
	}

	public override void Redo()
	{
		if (Platform == null)
		{
			Platform = ZoneManager.Instance.GetNewPlatformFromNodesAndHeight(Nodes, Height);
		}
		SetPlatformColor(NewColors, NewSurfaceGUID, NewTimeEdited);
	}

	private void SetPlatformColor(Color[] colors, ulong surfaceGUID, float timeEdited)
	{
		Platform.SurfaceGUID = surfaceGUID;
		Platform.Colors = colors;
		Swatch swatchByColor = SwatchManager.Instance.GetSwatchByColor(colors, 0uL);
		UISwatchSelection orNull = UI.GetOrNull<UISwatchSelection>(base.PlayerIndex);
		if (orNull != null)
		{
			orNull.SwatchList.RefreshSelected(swatchByColor?.GUID ?? 0);
		}
		Platform.WallZone.LastTimeEdited = timeEdited;
		ZoneManager.Instance.DirtyWallZones.Add(Platform.WallZone);
	}
}
