using System.Collections.Generic;
using UnityEngine;
using WaterBuoyancy.Collections;

namespace WaterBuoyancy
{
	[RequireComponent(typeof(BoxCollider))]
	[RequireComponent(typeof(MeshFilter))]
	public class WaterVolume : MonoBehaviour
	{
		private class Vector3HorizontalDistanceComparer : IComparer<Vector3>
		{
			private Vector3 distanceToVector;

			public Vector3HorizontalDistanceComparer(Vector3 distanceTo)
			{
				distanceToVector = distanceTo;
			}

			public int Compare(Vector3 v1, Vector3 v2)
			{
				v1.y = 0f;
				v2.y = 0f;
				float sqrMagnitude = (v1 - distanceToVector).sqrMagnitude;
				float sqrMagnitude2 = (v2 - distanceToVector).sqrMagnitude;
				if (sqrMagnitude < sqrMagnitude2)
				{
					return -1;
				}
				if (sqrMagnitude > sqrMagnitude2)
				{
					return 1;
				}
				return 0;
			}
		}

		public const string TAG = "Water Volume";

		[SerializeField]
		private float density = 1f;

		[SerializeField]
		private int rows = 10;

		[SerializeField]
		private int columns = 10;

		[SerializeField]
		private float quadSegmentSize = 1f;

		private Mesh mesh;

		private Vector3[] meshLocalVertices;

		private Vector3[] meshWorldVertices;

		public float Density => density;

		public int Rows => rows;

		public int Columns => columns;

		public float QuadSegmentSize => quadSegmentSize;

		public Mesh Mesh
		{
			get
			{
				if (mesh == null)
				{
					mesh = GetComponent<MeshFilter>().mesh;
				}
				return mesh;
			}
		}

		protected virtual void Awake()
		{
			CacheMeshVertices();
		}

		protected virtual void Update()
		{
			CacheMeshVertices();
		}

		protected virtual void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.green;
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawWireCube(GetComponent<BoxCollider>().center, GetComponent<BoxCollider>().size);
		}

		protected virtual void OnDrawGizmos()
		{
			if (!Application.isPlaying)
			{
				Gizmos.color = Color.cyan - new Color(0f, 0f, 0f, 0.75f);
				Gizmos.matrix = base.transform.localToWorldMatrix;
				Gizmos.DrawCube(GetComponent<BoxCollider>().center - Vector3.up * 0.01f, GetComponent<BoxCollider>().size);
				Gizmos.color = Color.cyan - new Color(0f, 0f, 0f, 0.5f);
				Gizmos.DrawWireCube(GetComponent<BoxCollider>().center, GetComponent<BoxCollider>().size);
				Gizmos.matrix = Matrix4x4.identity;
			}
		}

		public Vector3[] GetSurroundingTrianglePolygon(Vector3 worldPoint)
		{
			Vector3 vector = base.transform.InverseTransformPoint(worldPoint);
			int num = Mathf.CeilToInt(vector.x / QuadSegmentSize);
			int num2 = Mathf.CeilToInt(vector.z / QuadSegmentSize);
			if (num <= 0 || num2 <= 0 || num >= Columns + 1 || num2 >= Rows + 1)
			{
				return null;
			}
			Vector3[] array = new Vector3[3];
			if ((worldPoint - meshWorldVertices[GetIndex(num2, num)]).sqrMagnitude < (worldPoint - meshWorldVertices[GetIndex(num2 - 1, num - 1)]).sqrMagnitude)
			{
				array[0] = meshWorldVertices[GetIndex(num2, num)];
			}
			else
			{
				array[0] = meshWorldVertices[GetIndex(num2 - 1, num - 1)];
			}
			array[1] = meshWorldVertices[GetIndex(num2 - 1, num)];
			array[2] = meshWorldVertices[GetIndex(num2, num - 1)];
			return array;
		}

		public Vector3[] GetClosestPointsOnWaterSurface(Vector3 worldPoint, int pointsCount)
		{
			MinHeap<Vector3> minHeap = new MinHeap<Vector3>(new Vector3HorizontalDistanceComparer(worldPoint));
			for (int i = 0; i < meshWorldVertices.Length; i++)
			{
				minHeap.Add(meshWorldVertices[i]);
			}
			Vector3[] array = new Vector3[pointsCount];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = minHeap.Remove();
			}
			return array;
		}

		public Vector3 GetSurfaceNormal(Vector3 worldPoint)
		{
			Vector3[] surroundingTrianglePolygon = GetSurroundingTrianglePolygon(worldPoint);
			if (surroundingTrianglePolygon != null)
			{
				Vector3 lhs = surroundingTrianglePolygon[1] - surroundingTrianglePolygon[0];
				Vector3 rhs = surroundingTrianglePolygon[2] - surroundingTrianglePolygon[0];
				Vector3 normalized = Vector3.Cross(lhs, rhs).normalized;
				if (normalized.y < 0f)
				{
					normalized *= -1f;
				}
				return normalized;
			}
			return base.transform.up;
		}

		public float GetWaterLevel(Vector3 worldPoint)
		{
			Vector3[] surroundingTrianglePolygon = GetSurroundingTrianglePolygon(worldPoint);
			if (surroundingTrianglePolygon != null)
			{
				Vector3 lhs = surroundingTrianglePolygon[1] - surroundingTrianglePolygon[0];
				Vector3 rhs = surroundingTrianglePolygon[2] - surroundingTrianglePolygon[0];
				Vector3 normalized = Vector3.Cross(lhs, rhs).normalized;
				if (normalized.y < 0f)
				{
					normalized *= -1f;
				}
				return (0f - worldPoint.x * normalized.x - worldPoint.z * normalized.z + Vector3.Dot(surroundingTrianglePolygon[0], normalized)) / normalized.y;
			}
			return base.transform.position.y;
		}

		public bool IsPointUnderWater(Vector3 worldPoint)
		{
			return GetWaterLevel(worldPoint) - worldPoint.y > 0f;
		}

		private int GetIndex(int row, int column)
		{
			return row * (Columns + 1) + column;
		}

		private void CacheMeshVertices()
		{
			meshLocalVertices = Mesh.vertices;
			meshWorldVertices = ConvertPointsToWorldSpace(meshLocalVertices);
		}

		private Vector3[] ConvertPointsToWorldSpace(Vector3[] localPoints)
		{
			Vector3[] array = new Vector3[localPoints.Length];
			for (int i = 0; i < localPoints.Length; i++)
			{
				array[i] = base.transform.TransformPoint(localPoints[i]);
			}
			return array;
		}
	}
}
