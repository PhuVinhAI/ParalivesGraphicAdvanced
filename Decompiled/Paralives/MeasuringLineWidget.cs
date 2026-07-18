using UnityEngine;

public class MeasuringLineWidget : WidgetVisual
{
	public SegmentObject Segment;

	public float LastLength;

	public float LastLengthTickAudio;

	public Mesh LineMesh;

	public override void OnDestroy()
	{
		base.OnDestroy();
		if (LineMesh != null)
		{
			Object.Destroy(LineMesh);
		}
	}
}
