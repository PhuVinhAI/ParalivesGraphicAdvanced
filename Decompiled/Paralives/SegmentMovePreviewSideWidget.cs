using UnityEngine;

public class SegmentMovePreviewSideWidget : WidgetVisual
{
	public bool IsNodeA;

	public Vector3 PositionA;

	public Vector3 PositionB;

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
