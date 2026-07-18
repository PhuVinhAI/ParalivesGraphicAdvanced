using Unity.Mathematics;

public class SetSplatMapAction : UndoRedoAction
{
	public int2[] Coords;

	public (float[], float[])[] BeforeAndAfters;

	public override void Undo()
	{
		SetTerrainPaint(isAfter: false);
	}

	public override void Redo()
	{
		SetTerrainPaint(isAfter: true);
	}

	private void SetTerrainPaint(bool isAfter)
	{
		TerrainManager instance = TerrainManager.Instance;
		for (int i = 0; i < Coords.Length; i++)
		{
			float[] alpha = (isAfter ? BeforeAndAfters[i].Item2 : BeforeAndAfters[i].Item1);
			instance.SetTerrainPaintPixels(Coords[i].x, Coords[i].y, alpha);
		}
	}
}
