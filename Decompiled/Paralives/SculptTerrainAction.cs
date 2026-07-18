using Unity.Mathematics;

public class SculptTerrainAction : UndoRedoAction
{
	public int2[] Coords;

	public float[] Diffs;

	public override void Undo()
	{
		SetTerrainHeight(-1f);
	}

	public override void Redo()
	{
		SetTerrainHeight();
	}

	private void SetTerrainHeight(float value = 1f)
	{
		TerrainManager instance = TerrainManager.Instance;
		for (int i = 0; i < Coords.Length; i++)
		{
			instance.IncrementHeightAtHeightMapPosition(Coords[i].x, Coords[i].y, value * Diffs[i]);
		}
	}
}
