using System.Collections.Generic;
using UnityEngine;

public class NavmeshPreviewWidget : WidgetVisual
{
	public bool IsDirty = true;

	public List<LineRenderer> LineRenderers = new List<LineRenderer>();

	public List<MeshRenderer> SurfaceRenderers = new List<MeshRenderer>();
}
