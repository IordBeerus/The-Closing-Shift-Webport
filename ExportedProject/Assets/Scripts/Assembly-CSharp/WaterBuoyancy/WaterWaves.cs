using UnityEngine;

namespace WaterBuoyancy
{
	public class WaterWaves : MonoBehaviour
	{
		[SerializeField]
		private float speed = 1f;

		[SerializeField]
		private float height = 0.2f;

		[SerializeField]
		private float noiseWalk = 0.5f;

		[SerializeField]
		private float noiseStrength = 0.1f;

		private Mesh mesh;

		private Vector3[] baseVertices;

		private Vector3[] vertices;

		protected virtual void Awake()
		{
			mesh = GetComponent<MeshFilter>().mesh;
			baseVertices = mesh.vertices;
			vertices = new Vector3[baseVertices.Length];
		}

		protected virtual void Start()
		{
			ResizeBoxCollider();
		}

		protected virtual void Update()
		{
			for (int i = 0; i < vertices.Length; i++)
			{
				Vector3 vector = baseVertices[i];
				vector.y += Mathf.Sin(Time.time * speed + baseVertices[i].x + baseVertices[i].y + baseVertices[i].z) * (height / base.transform.localScale.y);
				vector.y += Mathf.PerlinNoise(baseVertices[i].x + noiseWalk, baseVertices[i].y) * noiseStrength;
				vertices[i] = vector;
			}
			mesh.vertices = vertices;
			mesh.RecalculateNormals();
		}

		private void ResizeBoxCollider()
		{
			BoxCollider component = GetComponent<BoxCollider>();
			if (component != null)
			{
				Vector3 center = component.center;
				center.y = component.size.y / -2f;
				center.y += (height + noiseStrength) / base.transform.localScale.y;
				component.center = center;
			}
		}
	}
}
