using UnityEngine;

namespace WaterBuoyancy
{
	public static class MathfUtils
	{
		public static float GetAverageValue(params float[] values)
		{
			float num = 0f;
			for (int i = 0; i < values.Length; i++)
			{
				num += values[i];
			}
			return num / (float)values.Length;
		}

		public static Vector3 GetAveratePoint(params Vector3[] points)
		{
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < points.Length; i++)
			{
				zero += points[i];
			}
			return zero / points.Length;
		}

		public static bool IsPointInsideTriangle(Vector3 point, Vector3 tp1, Vector3 tp2, Vector3 tp3)
		{
			float num = CalculateArea_Triangle(tp1, tp2, tp3);
			float num2 = CalculateArea_Triangle(point, tp1, tp2) + CalculateArea_Triangle(point, tp2, tp3) + CalculateArea_Triangle(point, tp3, tp1);
			return Mathf.Abs(num - num2) < 0.01f;
		}

		public static bool IsPointInsideTriangle(Vector3 point, Vector3 tp1, Vector3 tp2, Vector3 tp3, bool ignoreX, bool ignoreY, bool ignoreZ)
		{
			if (ignoreX)
			{
				point.x = 0f;
				tp1.x = 0f;
				tp2.x = 0f;
				tp3.x = 0f;
			}
			if (ignoreY)
			{
				point.y = 0f;
				tp1.y = 0f;
				tp2.y = 0f;
				tp3.y = 0f;
			}
			if (ignoreZ)
			{
				point.z = 0f;
				tp1.z = 0f;
				tp2.z = 0f;
				tp3.z = 0f;
			}
			return IsPointInsideTriangle(point, tp1, tp2, tp3);
		}

		public static bool IsPointInsideTriangle(Vector3 point, Vector3[] triangle)
		{
			return IsPointInsideTriangle(point, triangle[0], triangle[1], triangle[2]);
		}

		public static bool IsPointInsideTriangle(Vector3 point, Vector3[] triangle, bool ignoreX, bool ignoreY, bool ignoreZ)
		{
			return IsPointInsideTriangle(point, triangle[0], triangle[1], triangle[2], ignoreX, ignoreY, ignoreZ);
		}

		public static float CalculateArea_Triangle(Vector3 p1, Vector3 p2, Vector3 p3)
		{
			float magnitude = (p1 - p2).magnitude;
			float magnitude2 = (p1 - p3).magnitude;
			float magnitude3 = (p2 - p3).magnitude;
			float num = (magnitude + magnitude2 + magnitude3) / 2f;
			return Mathf.Sqrt(num * (num - magnitude) * (num - magnitude2) * (num - magnitude3));
		}

		public static float CalculateArea_Triangle(Vector3[] triangle)
		{
			return CalculateArea_Triangle(triangle[0], triangle[1], triangle[2]);
		}

		public static float CalculateVolume_Mesh(Mesh mesh, Transform trans)
		{
			float num = 0f;
			Vector3[] vertices = mesh.vertices;
			int[] triangles = mesh.triangles;
			for (int i = 0; i < mesh.triangles.Length; i += 3)
			{
				Vector3 p = vertices[triangles[i]];
				Vector3 p2 = vertices[triangles[i + 1]];
				Vector3 p3 = vertices[triangles[i + 2]];
				num += CalculateVolume_Tetrahedron(p, p2, p3, Vector3.zero);
			}
			return Mathf.Abs(num) * trans.localScale.x * trans.localScale.y * trans.localScale.z;
		}

		public static float CalculateVolume_Tetrahedron(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4)
		{
			Vector3 lhs = p1 - p2;
			Vector3 lhs2 = p1 - p3;
			Vector3 rhs = p1 - p4;
			return Vector3.Dot(lhs, Vector3.Cross(lhs2, rhs)) / 6f;
		}

		public static float CalculateVolume_Tetrahedron(Vector3[] tetrahedron)
		{
			return CalculateVolume_Tetrahedron(tetrahedron[0], tetrahedron[1], tetrahedron[2], tetrahedron[3]);
		}
	}
}
