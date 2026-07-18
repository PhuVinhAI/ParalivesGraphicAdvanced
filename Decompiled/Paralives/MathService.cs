using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public static class MathService
{
	private static readonly Vector2 RAY_START_POINT = new Vector2(0.102f, 0.104f);

	public static (bool isOnSegment, float3 closestPointOnSegment) GetIsOnSegmentAndClosestPointOnSegment(float3 subject, float3 pA, float3 pB)
	{
		float3 x = subject - pA;
		float3 float5 = pB - pA;
		float num = math.distancesq(pA, pB);
		float num2 = math.dot(x, float5) / num;
		if (num2 < 0f)
		{
			return (isOnSegment: false, closestPointOnSegment: float3.zero);
		}
		if (num2 > 1f)
		{
			return (isOnSegment: false, closestPointOnSegment: float3.zero);
		}
		return (isOnSegment: true, closestPointOnSegment: pA + float5 * num2);
	}

	public static float3 GetClosestPointOnSegment(float3 subject, float3 pA, float3 pB)
	{
		float3 x = subject - pA;
		float3 float5 = pB - pA;
		float num = math.distancesq(pA, pB);
		float num2 = math.dot(x, float5) / num;
		if (num2 < 0f)
		{
			return pA;
		}
		if (num2 > 1f)
		{
			return pB;
		}
		return pA + float5 * num2;
	}

	public static float3 GetClosestPointOnInfiniteLine(float3 origin, float3 direction, float3 point)
	{
		direction = math.normalize(direction);
		float num = math.dot(point - origin, direction);
		return origin + direction * num;
	}

	public static float2 GetClosestPointOnInfiniteLine(float2 origin, float2 direction, float2 point)
	{
		direction = math.normalize(direction);
		float num = math.dot(point - origin, direction);
		return origin + direction * num;
	}

	public static float3 GetIntersectionPointBetweenInfiniteLinesXZ(float3 A1, float3 A2, float3 B1, float3 B2, out bool found)
	{
		if (A1.Equals(B1) || A1.Equals(B2))
		{
			found = true;
			return A1;
		}
		if (A2.Equals(B1) || A2.Equals(B2))
		{
			found = true;
			return A2;
		}
		float num = (B2.x - B1.x) * (A2.z - A1.z) - (B2.z - B1.z) * (A2.x - A1.x);
		if (num == 0f)
		{
			found = false;
			return float3.zero;
		}
		float num2 = ((A1.x - B1.x) * (A2.z - A1.z) - (A1.z - B1.z) * (A2.x - A1.x)) / num;
		found = true;
		return new float3(B1.x + (B2.x - B1.x) * num2, (A1.y + A2.y + B1.y + B2.y) / 4f, B1.z + (B2.z - B1.z) * num2);
	}

	public static bool AreDirectionsParralel(float3 dir1, float3 dir2)
	{
		float num = 0.03f;
		float num2 = Vector3.Angle(dir1, dir2);
		if (!(num2 < num))
		{
			if (num2 <= 180f)
			{
				return num2 > 180f - num;
			}
			return false;
		}
		return true;
	}

	public static float3 GetQuadraticPointAt(float3 p1, float3 p2, float3 p3, float t)
	{
		return new float3((1f - t) * (1f - t) * p1.x + 2f * (1f - t) * t * p2.x + t * t * p3.x, (1f - t) * (1f - t) * p1.y + 2f * (1f - t) * t * p2.y + t * t * p3.y, (1f - t) * (1f - t) * p1.z + 2f * (1f - t) * t * p2.z + t * t * p3.z);
	}

	public static float3 GetQuadraticTangentAt(float3 p1, float3 p2, float3 p3, float t)
	{
		float num = 0.001f;
		if (t < 1f - num)
		{
			return math.normalize(GetQuadraticPointAt(p1, p2, p3, t + num) - GetQuadraticPointAt(p1, p2, p3, t));
		}
		return math.normalize(GetQuadraticPointAt(p1, p2, p3, 1f) - GetQuadraticPointAt(p1, p2, p3, 1f - num));
	}

	public static int InGeneralDirection(Vector3 forward, Vector3 direction, Vector3 up)
	{
		float num = Vector3.Dot(Vector3.Cross(forward, direction), up);
		if (num > 0f)
		{
			return 1;
		}
		if (num < 0f)
		{
			return -1;
		}
		return 0;
	}

	private static float Cross(Vector3 f1, Vector3 f2)
	{
		return f1.x * f2.z - f1.z * f2.x;
	}

	public static bool GetSegmentIntersection(Vector3 p, Vector3 p2, Vector3 q, Vector3 q2, out Vector3 intersection)
	{
		intersection = default(Vector3);
		Vector3 vector = p2 - p;
		Vector3 f = q2 - q;
		float num = Cross(vector, f);
		float f2 = Cross(q - p, vector);
		if (Mathf.Abs(num) <= Mathf.Epsilon && Mathf.Abs(f2) <= 1.1920929E-07f)
		{
			return false;
		}
		if (Mathf.Abs(num) <= Mathf.Epsilon && Mathf.Abs(f2) > 1.1920929E-07f)
		{
			return false;
		}
		float num2 = Cross(q - p, f) / num;
		float num3 = Cross(q - p, vector) / num;
		if (Mathf.Abs(num) > Mathf.Epsilon && 0f <= num2 && num2 <= 1f && 0f <= num3 && num3 <= 1f)
		{
			intersection = p + num2 * vector;
			return true;
		}
		return false;
	}

	public static float3 RotatePointAroundPivot(float3 point, float3 pivot, float3 angle)
	{
		return RotatePointAroundPivot(point, pivot, Quaternion.Euler(angle));
	}

	public static float3 RotatePointAroundPivot(float3 point, float3 pivot, Quaternion angle)
	{
		point.x -= pivot.x;
		point.y -= pivot.y;
		point.z -= pivot.z;
		point = angle * point;
		point.x += pivot.x;
		point.y += pivot.y;
		point.z += pivot.z;
		return point;
	}

	public static (float3, float3) GetSplitBezierPoints(float3 pointA, float3 pointB, float3 splitPoint, float3 bezierValue)
	{
		float3 float5 = bezierValue + pointA;
		float x = pointA.x;
		float z = pointA.z;
		float x2 = float5.x;
		float z2 = float5.z;
		float x3 = pointB.x;
		float z3 = pointB.z;
		float x4 = splitPoint.x;
		float z4 = splitPoint.z;
		float num = (x4 - x2) * (z4 - z) - (x4 - x) * (z4 - z2);
		float num2 = (x4 - x3) * (z4 - z) - (x4 - x) * (z4 - z3);
		float num3 = num / (num - 0.5f * num2);
		float3 item = (1f - num3) * pointA + num3 * float5 - splitPoint;
		float3 item2 = (1f - num3) * float5 + num3 * pointB - splitPoint;
		return (item, item2);
	}

	public static List<float3> GetPointsOnBezierCurve(float3 pointA, float3 pointB, float3 pointC, float3 pointD, float pointsPerMeter)
	{
		List<float3> list = new List<float3>();
		float num = Vector3.Distance(pointA, pointB) + Vector3.Distance(pointB, pointC) + Vector3.Distance(pointC, pointD);
		int num2 = Mathf.Max(2, (int)(num * pointsPerMeter));
		for (int i = 0; i <= num2; i++)
		{
			float t = (float)i / (float)num2;
			float3 bezierPointAt = GetBezierPointAt(pointA, pointB, pointC, pointD, t);
			list.Add(bezierPointAt);
		}
		return list;
	}

	private static float3 GetBezierPointAt(float3 pointA, float3 pointB, float3 pointC, float3 pointD, float t)
	{
		float num = 1f - t;
		float num2 = t * t;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num2 * t;
		return num4 * pointA + 3f * num3 * t * pointB + 3f * num * num2 * pointC + num5 * pointD;
	}

	public static bool PointCollectionContainsPoint(Vector3[] area, Vector3 point)
	{
		int num = 0;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MaxValue;
		float num5 = float.MinValue;
		for (int i = 0; i < area.Length - 1; i++)
		{
			num2 = Mathf.Min(num2, area[i].x);
			num3 = Mathf.Max(num3, area[i].x);
			num4 = Mathf.Min(num4, area[i].z);
			num5 = Mathf.Max(num5, area[i].z);
		}
		if (point.x < num2 || point.x > num3 || point.z < num4 || point.z > num5)
		{
			return false;
		}
		Vector3 start = new Vector3(num2 - RAY_START_POINT.x, 0f, num4 - RAY_START_POINT.y);
		for (int j = 0; j < area.Length - 1; j++)
		{
			if (DoLineSegmentsIntersect(area[j], area[j + 1], start, point))
			{
				num++;
			}
		}
		return num % 2 == 1;
	}

	public static bool PointCollectionContainsPoint(List<Vector3> area, Vector3 point)
	{
		int num = 0;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MaxValue;
		float num5 = float.MinValue;
		for (int i = 0; i < area.Count - 1; i++)
		{
			num2 = Mathf.Min(num2, area[i].x);
			num3 = Mathf.Max(num3, area[i].x);
			num4 = Mathf.Min(num4, area[i].z);
			num5 = Mathf.Max(num5, area[i].z);
		}
		if (point.x < num2 || point.x > num3 || point.z < num4 || point.z > num5)
		{
			return false;
		}
		Vector3 start = new Vector3(num2 - RAY_START_POINT.x, 0f, num4 - RAY_START_POINT.y);
		for (int j = 0; j < area.Count - 1; j++)
		{
			if (DoLineSegmentsIntersect(area[j], area[j + 1], start, point))
			{
				num++;
			}
		}
		return num % 2 == 1;
	}

	public static bool PointCollectionContainsPoint(Vector2[] area, Vector2 point)
	{
		int num = 0;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MaxValue;
		float num5 = float.MinValue;
		for (int i = 0; i < area.Length - 1; i++)
		{
			num2 = Mathf.Min(num2, area[i].x);
			num3 = Mathf.Max(num3, area[i].x);
			num4 = Mathf.Min(num4, area[i].y);
			num5 = Mathf.Max(num5, area[i].y);
		}
		if (point.x < num2 || point.x > num3 || point.y < num4 || point.y > num5)
		{
			return false;
		}
		Vector2 start = new Vector2(num2 - RAY_START_POINT.x, num4 - RAY_START_POINT.y);
		for (int j = 0; j < area.Length - 1; j++)
		{
			if (DoLineSegmentsIntersect(area[j], area[j + 1], start, point))
			{
				num++;
			}
		}
		return num % 2 == 1;
	}

	public static bool DoLineSegmentsIntersect(Vector3 start1, Vector3 end1, Vector3 start2, Vector3 end2)
	{
		if ((end1.x == end2.x && end1.z == end2.z) || (start1.x == start2.x && start1.z == start2.z) || (end1.x == start2.x && end1.z == start2.z) || (start1.x == end2.x && start1.z == end2.z))
		{
			return true;
		}
		float num = Determinant(end1 - start1, start2 - end2);
		float num2 = Determinant(start2 - start1, start2 - end2) / num;
		float num3 = Determinant(end1 - start1, start2 - start1) / num;
		if (num2 >= 0f && num3 >= 0f && num2 <= 1f)
		{
			return num3 <= 1f;
		}
		return false;
	}

	public static bool DoLineSegmentsIntersect(Vector2 start1, Vector2 end1, Vector2 start2, Vector2 end2)
	{
		if ((end1.x == end2.x && end1.y == end2.y) || (start1.x == start2.x && start1.y == start2.y) || (end1.x == start2.x && end1.y == start2.y) || (start1.x == end2.x && start1.y == end2.y))
		{
			return true;
		}
		float num = DeterminantVector2(end1 - start1, start2 - end2);
		float num2 = DeterminantVector2(start2 - start1, start2 - end2) / num;
		float num3 = DeterminantVector2(end1 - start1, start2 - start1) / num;
		if (num2 >= 0f && num3 >= 0f && num2 <= 1f)
		{
			return num3 <= 1f;
		}
		return false;
	}

	public static float Determinant(Vector3 vector1, Vector3 vector2)
	{
		return vector1.x * vector2.z - vector1.z * vector2.x;
	}

	public static float DeterminantVector2(Vector2 vector1, Vector2 vector2)
	{
		return vector1.x * vector2.y - vector1.y * vector2.x;
	}

	public static bool ZoneObjectContainsPoint(ZoneObject candidateZone, Vector3 position)
	{
		int num = 0;
		if (candidateZone.Segments.Count < 2)
		{
			return false;
		}
		for (int i = 0; i < candidateZone.Segments.Count; i++)
		{
			SegmentObject segment = candidateZone.Segments[i].Segment;
			for (int j = 0; j < segment.SegmentPoints.Count - 1; j++)
			{
				if (DoLineSegmentsIntersect(segment.SegmentPoints[j], segment.SegmentPoints[j + 1], Vector3.zero, position))
				{
					num++;
				}
			}
		}
		return num % 2 == 1;
	}

	public static bool NoCurveZoneObjectContainsPoint(ZoneObject candidateZone, Vector3 position)
	{
		int num = 0;
		if (candidateZone.Segments.Count < 2)
		{
			return false;
		}
		for (int i = 0; i < candidateZone.Segments.Count - 1; i++)
		{
			if (DoLineSegmentsIntersect(candidateZone.Segments[i].FirstNode.Position, candidateZone.Segments[i + 1].FirstNode.Position, Vector3.zero, position))
			{
				num++;
			}
		}
		if (DoLineSegmentsIntersect(candidateZone.Segments[candidateZone.Segments.Count - 1].FirstNode.Position, candidateZone.Segments[0].FirstNode.Position, Vector3.zero, position))
		{
			num++;
		}
		return num % 2 == 1;
	}

	public static float FindDistanceBetweenSegments(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
	{
		float num = float.MaxValue;
		float num2 = FindDistanceToSegment(p1, p3, p4);
		if (num2 < num)
		{
			num = num2;
		}
		num2 = FindDistanceToSegment(p2, p3, p4);
		if (num2 < num)
		{
			num = num2;
		}
		num2 = FindDistanceToSegment(p3, p1, p2);
		if (num2 < num)
		{
			num = num2;
		}
		num2 = FindDistanceToSegment(p4, p1, p2);
		if (num2 < num)
		{
			num = num2;
		}
		return num;
	}

	public static float FindDistanceToSegment(Vector2 pt, Vector2 p1, Vector2 p2)
	{
		float num = p2.x - p1.x;
		float num2 = p2.y - p1.y;
		if (num == 0f && num2 == 0f)
		{
			num = pt.x - p1.x;
			num2 = pt.y - p1.y;
			return Mathf.Sqrt(num * num + num2 * num2);
		}
		float num3 = ((pt.x - p1.x) * num + (pt.y - p1.y) * num2) / (num * num + num2 * num2);
		if (num3 < 0f)
		{
			num = pt.x - p1.x;
			num2 = pt.y - p1.y;
		}
		else if (num3 > 1f)
		{
			num = pt.x - p2.x;
			num2 = pt.y - p2.y;
		}
		else
		{
			Vector2 vector = new Vector2(p1.x + num3 * num, p1.y + num3 * num2);
			num = pt.x - vector.x;
			num2 = pt.y - vector.y;
		}
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	public static float GetAngleBetweenTwoVectors(Vector2 p11, Vector2 p12, Vector2 p21, Vector2 p22)
	{
		Vector2 vector = new Vector2(p12.x - p11.x, p12.y - p11.y);
		Vector2 vector2 = new Vector2(p22.x - p21.x, p22.y - p21.y);
		float num = Mathf.Sqrt(vector.x * vector.x + vector.y * vector.y);
		float num2 = Mathf.Sqrt(vector2.x * vector2.x + vector2.y * vector2.y);
		float f = (vector.x * vector2.x + vector.y * vector2.y) / num / num2;
		float num3 = (vector.x * vector2.y - vector.y * vector2.x) / num / num2;
		float num4 = Mathf.Acos(f);
		if (num3 < 0f)
		{
			num4 = 0f - num4;
		}
		return num4 * (180f / (float)Math.PI);
	}

	public static float InverseLerp(float a, float b, float v)
	{
		return (v - a) / (b - a);
	}

	public static bool SquareIntersectsWithZone(List<Vector3> itemPoints, List<Vector3> lotPoints)
	{
		bool flag = false;
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < lotPoints.Count - 1; j++)
			{
				Vector3 p = itemPoints[i];
				Vector3 p2 = itemPoints[i + 1];
				Vector3 q = lotPoints[j];
				Vector3 q2 = lotPoints[j + 1];
				flag = flag || GetSegmentIntersection(p, p2, q, q2, out var _);
			}
		}
		return flag;
	}
}
