using System.Collections.Generic;
using UnityEngine;

namespace WaterBuoyancy
{
	[RequireComponent(typeof(Collider))]
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(MeshFilter))]
	public class FloatingObject : MonoBehaviour
	{
		public bool enableFoam = true;

		[SerializeField]
		private bool calculateDensity;

		[SerializeField]
		private float density = 0.75f;

		[SerializeField]
		[Range(0f, 1f)]
		private float normalizedVoxelSize = 0.5f;

		[SerializeField]
		private float dragInWater = 1f;

		[SerializeField]
		private float angularDragInWater = 1f;

		private WaterVolume water;

		private Collider collider;

		private Rigidbody rigidbody;

		private float initialDrag;

		private float initialAngularDrag;

		private Vector3 voxelSize;

		private Vector3[] voxels;

		protected virtual void Awake()
		{
			collider = GetComponent<Collider>();
			rigidbody = GetComponent<Rigidbody>();
			initialDrag = rigidbody.drag;
			initialAngularDrag = rigidbody.angularDrag;
			if (calculateDensity)
			{
				float num = MathfUtils.CalculateVolume_Mesh(GetComponent<MeshFilter>().mesh, base.transform);
				density = rigidbody.mass / num;
			}
		}

		protected virtual void FixedUpdate()
		{
			if (water != null && voxels.Length != 0)
			{
				Vector3 vector = CalculateMaxBuoyancyForce() / voxels.Length;
				float num = collider.bounds.size.y * normalizedVoxelSize;
				float num2 = 0f;
				for (int i = 0; i < voxels.Length; i++)
				{
					Vector3 vector2 = base.transform.TransformPoint(voxels[i]);
					float num3 = Mathf.Clamp((water.GetWaterLevel(vector2) - vector2.y + num / 2f) / num, 0f, 1f);
					num2 += num3;
					Vector3 surfaceNormal = water.GetSurfaceNormal(vector2);
					Vector3 force = Quaternion.Slerp(Quaternion.FromToRotation(water.transform.up, surfaceNormal), Quaternion.identity, num3) * (vector * num3);
					rigidbody.AddForceAtPosition(force, vector2);
					Debug.DrawLine(vector2, vector2 + force.normalized, Color.blue);
				}
				num2 /= (float)voxels.Length;
				rigidbody.drag = Mathf.Lerp(initialDrag, dragInWater, num2);
				rigidbody.angularDrag = Mathf.Lerp(initialAngularDrag, angularDragInWater, num2);
			}
		}

		protected virtual void OnTriggerEnter(Collider other)
		{
			if (other.CompareTag("Water Volume"))
			{
				water = other.GetComponent<WaterVolume>();
				if (voxels == null)
				{
					voxels = CutIntoVoxels();
				}
			}
		}

		protected virtual void OnTriggerExit(Collider other)
		{
			if (other.CompareTag("Water Volume"))
			{
				water = null;
			}
		}

		protected virtual void OnDrawGizmos()
		{
			if (voxels != null)
			{
				for (int i = 0; i < voxels.Length; i++)
				{
					Gizmos.color = Color.magenta - new Color(0f, 0f, 0f, 0.75f);
					Gizmos.DrawCube(base.transform.TransformPoint(voxels[i]), voxelSize * 0.8f);
				}
			}
		}

		private Vector3 CalculateMaxBuoyancyForce()
		{
			float num = rigidbody.mass / density;
			return water.Density * num * -Physics.gravity;
		}

		private Vector3[] CutIntoVoxels()
		{
			Quaternion rotation = base.transform.rotation;
			base.transform.rotation = Quaternion.identity;
			Bounds colliderBounds = collider.bounds;
			voxelSize.x = colliderBounds.size.x * normalizedVoxelSize;
			voxelSize.y = colliderBounds.size.y * normalizedVoxelSize;
			voxelSize.z = colliderBounds.size.z * normalizedVoxelSize;
			int num = Mathf.RoundToInt(1f / normalizedVoxelSize);
			List<Vector3> list = new List<Vector3>(num * num * num);
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num; j++)
				{
					for (int k = 0; k < num; k++)
					{
						float x = colliderBounds.min.x + voxelSize.x * (0.5f + (float)i);
						float y = colliderBounds.min.y + voxelSize.y * (0.5f + (float)j);
						float z = colliderBounds.min.z + voxelSize.z * (0.5f + (float)k);
						Vector3 vector = new Vector3(x, y, z);
						if (ColliderUtils.IsPointInsideCollider(vector, collider, ref colliderBounds))
						{
							list.Add(base.transform.InverseTransformPoint(vector));
						}
					}
				}
			}
			base.transform.rotation = rotation;
			return list.ToArray();
		}
	}
}
