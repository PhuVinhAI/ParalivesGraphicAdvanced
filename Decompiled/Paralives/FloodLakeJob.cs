using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

[BurstCompile]
public struct FloodLakeJob : IJob
{
	[ReadOnly]
	public int StartCoordX;

	[ReadOnly]
	public int StartCoordY;

	[ReadOnly]
	public int TerrainSizeX;

	[ReadOnly]
	public int TerrainSizeY;

	[ReadOnly]
	public float TargetHeight;

	[ReadOnly]
	public NativeArray<float> Heights;

	public NativeArray<bool> Explored;

	public void Execute()
	{
		FloodRecursive(StartCoordX, StartCoordY);
	}

	private void FloodRecursive(int x, int y)
	{
		int index = y * TerrainSizeX + x;
		if (!Explored[index])
		{
			Explored[index] = true;
			if (IsInBounds(x, y) && GetHeightAt(x, y) < TargetHeight)
			{
				FloodRecursive(x + 1, y);
				FloodRecursive(x - 1, y);
				FloodRecursive(x, y + 1);
				FloodRecursive(x, y - 1);
			}
		}
	}

	private float GetHeightAt(int x, int y)
	{
		return Heights[y * TerrainSizeX + x];
	}

	private bool IsInBounds(int x, int y)
	{
		if (x > 0 && y > 0 && x < TerrainSizeX)
		{
			return y < TerrainSizeY;
		}
		return false;
	}
}
