using Unity.Mathematics;

public class SetTerrainMaterialAction : UndoRedoAction
{
	public int2[] Coords;

	public (int, int)[] BeforeAndAfters;

	public override void Undo()
	{
		SetTerrainMaterial(isAfter: false);
	}

	public override void Redo()
	{
		SetTerrainMaterial(isAfter: true);
	}

	private void SetTerrainMaterial(bool isAfter)
	{
		TerrainManager instance = TerrainManager.Instance;
		for (int i = 0; i < Coords.Length; i++)
		{
			int materialGUID = (isAfter ? BeforeAndAfters[i].Item2 : BeforeAndAfters[i].Item1);
			instance.SetTerrainMaterialAt(Coords[i].x, Coords[i].y, materialGUID);
		}
	}
}
