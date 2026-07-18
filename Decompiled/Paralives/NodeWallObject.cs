using UnityEngine;

public class NodeWallObject : NodeObject
{
	private FencePostObject _fencePost;

	public override SegmentTypes SegmentType => SegmentTypes.Wall;

	public FencePostObject FencePost
	{
		get
		{
			if (_fencePost == null)
			{
				GameObject gameObject = new GameObject();
				_fencePost = gameObject.AddComponent<FencePostObject>();
				_fencePost.Init(this);
			}
			return _fencePost;
		}
		set
		{
		}
	}

	public (int, int) GetNbConnectedFencesAndWalls()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < ConnectedSegments.Count; i++)
		{
			SegmentWallObject segmentWallObject = ConnectedSegments[i] as SegmentWallObject;
			if (segmentWallObject == null || segmentWallObject.gameObject == null || !segmentWallObject.gameObject.activeInHierarchy)
			{
				continue;
			}
			for (int j = 0; j < segmentWallObject.WallSections.Count; j++)
			{
				SegmentWallSectionObject segmentWallSectionObject = segmentWallObject.WallSections[j];
				if (!segmentWallSectionObject.DisabledByUser && segmentWallSectionObject.gameObject.activeInHierarchy)
				{
					if (segmentWallSectionObject.IsFence)
					{
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
		}
		return (num, num2);
	}
}
