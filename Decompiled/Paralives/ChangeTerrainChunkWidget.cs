using System.Collections.Generic;
using Unity.Mathematics;

public class ChangeTerrainChunkWidget : WidgetVisual
{
	public bool IsDirty = true;

	public Dictionary<int2, ChangeTerrainChunkWidgetQuad> TerrainDebugWidgetQuads = new Dictionary<int2, ChangeTerrainChunkWidgetQuad>();
}
