using UnityEngine;

public class NodeDebugWidget : WidgetVisual
{
	public float StartTime;

	public float EndTime;

	private void Update()
	{
		float time = Time.time;
		bool show = time > StartTime && time < EndTime;
		ChangeVisibility(show);
	}
}
