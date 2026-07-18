using System.Collections.Generic;
using Setting;

public class ChangeWallSwatchEvent : ParaMessageSystem<MessageChangeWallSwatch>
{
	public override void UpdateMessage(MessageChangeWallSwatch message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(message.SwatchGUID);
		SegmentWallSectionObject segmentWallSectionObject = message.SegmentSection;
		if (segmentWallSectionObject == null)
		{
			segmentWallSectionObject = (player.SegmentSelected as SegmentWallObject).WallSections[player.SegmentSectionSelectedIndex];
		}
		int actionID = UndoRedoManager.Instance.GenerateID(message.PlayerIndex);
		UndoRedoManager.Instance.AddAction(new ChangeWallColorAction
		{
			ActionID = actionID,
			WallSection = segmentWallSectionObject,
			OldColors = segmentWallSectionObject.ColorsSideA,
			NewColors = swatchByGUID.GetColors(),
			OldSurfaceGUID = segmentWallSectionObject.SurfaceSideAGUID,
			NewSurfaceGUID = Settings.Get<Surfaces>().DefaultWallSurface,
			Side = WallVerticalSectionPartSides.SideA,
			Nodes = new List<NodeObject>
			{
				segmentWallSectionObject.Wall.NodeA,
				segmentWallSectionObject.Wall.NodeB
			},
			Height = segmentWallSectionObject.StartHeight
		}, message.PlayerIndex);
		UndoRedoManager.Instance.AddAction(new ChangeWallColorAction
		{
			ActionID = actionID,
			WallSection = segmentWallSectionObject,
			OldColors = segmentWallSectionObject.ColorsSideB,
			NewColors = swatchByGUID.GetColors(),
			OldSurfaceGUID = segmentWallSectionObject.SurfaceSideBGUID,
			NewSurfaceGUID = Settings.Get<Surfaces>().DefaultWallSurface,
			Side = WallVerticalSectionPartSides.SideB,
			Nodes = new List<NodeObject>
			{
				segmentWallSectionObject.Wall.NodeA,
				segmentWallSectionObject.Wall.NodeB
			},
			Height = segmentWallSectionObject.StartHeight
		}, message.PlayerIndex);
		segmentWallSectionObject.SurfaceSideAGUID = Settings.Get<Surfaces>().DefaultWallSurface;
		segmentWallSectionObject.SurfaceSideBGUID = Settings.Get<Surfaces>().DefaultWallSurface;
		segmentWallSectionObject.ColorsSideA = swatchByGUID.GetColors();
		segmentWallSectionObject.ColorsSideB = swatchByGUID.GetColors();
	}
}
