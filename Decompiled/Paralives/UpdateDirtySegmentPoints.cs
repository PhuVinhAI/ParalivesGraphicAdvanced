using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateDirtySegmentPoints : ParaSystemBase
{
	public override void Update()
	{
		foreach (Player player in PlayerManager.Instance.Players)
		{
			if (player.SegmentInPlacement != null)
			{
				SegmentManager.Instance.DirtyPoints.AddUnique(player.SegmentInPlacement);
			}
		}
		foreach (SegmentObject dirtyPoint in SegmentManager.Instance.DirtyPoints)
		{
			if (dirtyPoint == null)
			{
				continue;
			}
			Vector3 position = dirtyPoint.NodeA.Position;
			Vector3 position2 = dirtyPoint.NodeB.Position;
			dirtyPoint.Position = dirtyPoint.NodeA.Position;
			dirtyPoint.SegmentPoints.Clear();
			if (dirtyPoint.IsCurved || dirtyPoint.SegmentType == SegmentTypes.LotPerimeter)
			{
				Vector3 vector = position + dirtyPoint.CurveControlPoint;
				NodeSegment nodeSegment = Settings.Get<NodeSegment>();
				float num = Vector3.Distance(position, vector) + Vector3.Distance(position2, vector);
				int num2 = Mathf.Max(nodeSegment.BezierCurveNodeCountMin, (int)Mathf.Ceil(nodeSegment.BezierCurveNodeCountPerMeter * num));
				float num3 = 0f;
				Vector3 b = Vector3.zero;
				float[] array = new float[num2];
				Vector3[] array2 = new Vector3[num2];
				for (int i = 0; i < num2; i++)
				{
					float t = (float)i / (float)(num2 - 1);
					float3 quadraticPointAt = MathService.GetQuadraticPointAt(position, vector, position2, t);
					array2[i] = quadraticPointAt;
					if (i > 0)
					{
						num3 += Vector3.Distance(quadraticPointAt, b);
					}
					b = quadraticPointAt;
					array[i] = num3;
				}
				int num4 = 0;
				for (int j = 0; j < num2; j++)
				{
					float num5 = (float)j / (float)(num2 - 1) * num3;
					int num6 = num4;
					while (num6 < num2)
					{
						if (num5 >= array[num6] && (num6 == num2 - 1 || num5 < array[num6 + 1]))
						{
							Vector3 vector2 = array2[^1];
							if (num6 < num2 - 1)
							{
								float num7 = array[num6];
								float num8 = array[num6 + 1];
								float t2 = (num5 - num7) / (num8 - num7);
								vector2 = Vector3.Lerp(array2[num6], array2[num6 + 1], t2);
							}
							dirtyPoint.SegmentPoints.Add(new Vector3(vector2.x, 0f, vector2.z));
							break;
						}
						num6++;
						num4++;
					}
				}
				dirtyPoint.Length = num3;
			}
			else
			{
				position = new Vector3(position.x, 0f, position.z);
				position2 = new Vector3(position2.x, 0f, position2.z);
				dirtyPoint.SegmentPoints.Add(position);
				dirtyPoint.SegmentPoints.Add(position2);
				dirtyPoint.Length = Vector3.Distance(position, position2);
			}
		}
		SegmentManager.Instance.DirtyPoints.Clear();
	}
}
