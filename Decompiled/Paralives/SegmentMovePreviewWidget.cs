using System.Collections.Generic;
using UnityEngine;

public class SegmentMovePreviewWidget : WidgetVisual
{
	public Vector3 DragOffset;

	public Vector3 PositionA;

	public Vector3 PositionB;

	public SegmentObject SegmentToMove;

	public Vector3 ExpansionVector;

	public List<SegmentMoveClamp> SegmentMoveClamps = new List<SegmentMoveClamp>();

	public bool PotentiallyWillExtrude;

	public (SegmentObject segment, NodeObject node) SegmentSplitA;

	public (SegmentObject segment, NodeObject node) SegmentSplitB;

	public Color OriginalColor;

	private bool _isPositionIllegal;

	public bool IsPositionIllegal
	{
		get
		{
			return _isPositionIllegal;
		}
		set
		{
			if (_isPositionIllegal != value)
			{
				MeshRenderer.material.color = (value ? Color.red : OriginalColor);
			}
			_isPositionIllegal = value;
		}
	}
}
