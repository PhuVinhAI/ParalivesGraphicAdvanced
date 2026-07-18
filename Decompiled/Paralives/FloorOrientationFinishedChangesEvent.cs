using System.Collections.Generic;

public class FloorOrientationFinishedChangesEvent : ParaMessageSystem<MessageFloorOrientationFinishedChanges>
{
	public override void UpdateMessage(MessageFloorOrientationFinishedChanges message)
	{
		ZoneWallPlatformObject platform = message.Platform;
		if (message.Platform.OriginalFloorOrientation == message.Platform.FloorOrientation)
		{
			return;
		}
		ZoneWallObject wallZone = platform.WallZone;
		List<NodeObject> list = new List<NodeObject>();
		foreach (ZoneSegment segment in wallZone.Segments)
		{
			list.Add(segment.FirstNode);
		}
		UndoRedoManager.Instance.AddAction(new ChangeFloorOrientationAction
		{
			Floor = platform,
			OldOrientation = platform.OriginalFloorOrientation,
			NewOrientation = platform.FloorOrientation,
			Height = platform.Height,
			Nodes = list
		}, message.PlayerIndex);
		platform.OriginalFloorOrientation = platform.FloorOrientation;
	}
}
