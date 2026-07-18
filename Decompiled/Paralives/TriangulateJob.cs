using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

[BurstCompile]
public struct TriangulateJob : IJob
{
	[ReadOnly]
	public int TerrainSizeX;

	[ReadOnly]
	public int TerrainSizeY;

	[ReadOnly]
	public NativeArray<bool> LakeCoords;

	public NativeArray<LakeCoordRect> LakeCoordRects;

	public NativeArray<int> RectCount;

	public void Execute()
	{
		CreateRectsOfSize(16);
		CreateRectsOfSize(8);
		CreateRectsOfSize(4);
		CreateRectsOfSize(2);
		CreateRectsOfSize(1);
	}

	private void CreateRectsOfSize(int size)
	{
		for (int i = 0; i < TerrainSizeX; i += size)
		{
			for (int j = 0; j < TerrainSizeY; j += size)
			{
				int index = j * TerrainSizeX + i;
				if (LakeCoords[index] && IsRectAllFlooded(i, j, size) && !IsCoordAlreadyCovered(i, j, size))
				{
					int num = RectCount[0];
					LakeCoordRects[num] = new LakeCoordRect
					{
						X = i,
						Y = j,
						Width = size,
						Height = size
					};
					RectCount[0] = num + 1;
				}
			}
		}
	}

	private bool IsRectAllFlooded(int x, int y, int size)
	{
		if (size == 1)
		{
			return true;
		}
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				int index = (y + j) * TerrainSizeX + (x + i);
				if (!LakeCoords[index])
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool IsCoordAlreadyCovered(int x, int y, int size)
	{
		int num = x + size - 1;
		int num2 = y + size - 1;
		int num3 = RectCount[0];
		for (int i = 0; i < num3; i++)
		{
			LakeCoordRect lakeCoordRect = LakeCoordRects[i];
			if (x >= lakeCoordRect.X && y >= lakeCoordRect.Y && x < lakeCoordRect.X + lakeCoordRect.Width && y < lakeCoordRect.Y + lakeCoordRect.Height)
			{
				return true;
			}
			if (size > 1 && num >= lakeCoordRect.X && num2 >= lakeCoordRect.Y && num < lakeCoordRect.X + lakeCoordRect.Width && num2 < lakeCoordRect.Y + lakeCoordRect.Height)
			{
				return true;
			}
		}
		return false;
	}
}
