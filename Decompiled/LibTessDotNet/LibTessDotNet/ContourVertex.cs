namespace LibTessDotNet;

public struct ContourVertex(Vec3 position, int data = -1)
{
	public Vec3 Position = position;

	public int Data = data;

	public override string ToString()
	{
		return $"{Position}, {Data}";
	}
}
