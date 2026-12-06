using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Renderer))]
public class SnowShapeOccluder : SnowOccluderBase
{
	private float m_OldFeather;

	private float m_OldRadius;

	public override void Enable()
	{
		base.m_Renderer = GetComponent<MeshRenderer>();
		if (base.m_Renderer == null)
		{
			Debug.LogWarningFormat("Renderer not added to the snow occlusion system, there is no MeshRenderer on {0}. Try using one of the prefabs if you're unsure.", base.gameObject.name);
		}
		if (GetComponent<MeshFilter>() == null)
		{
			base.gameObject.AddComponent<MeshFilter>();
		}
		base.m_Renderer.enabled = false;
		GetComponent<MeshFilter>().sharedMesh = ((base.m_Shape == Shape.BOX) ? ProceduralPrimitives.occluderCube : ProceduralPrimitives.occluderSphere);
	}

	public override void OnStart()
	{
		Enable();
	}

	public void Update()
	{
		if (base.transform.hasChanged || base.m_Feather != m_OldFeather || base.m_Radius != m_OldRadius)
		{
			m_OldRadius = base.m_Radius;
			m_OldFeather = base.m_Feather;
			if (base.m_Shape == Shape.BOX)
			{
				Vector3 lossyScale = base.transform.lossyScale;
				base.m_FeatherScale = new Vector3((lossyScale.x - base.m_Feather * 2f) / lossyScale.x, (lossyScale.y - base.m_Feather * 2f) / lossyScale.y, (lossyScale.z - base.m_Feather * 2f) / lossyScale.z);
				float x = Mathf.Max(base.m_FeatherScale.x, 0f);
				float y = Mathf.Max(base.m_FeatherScale.y, 0f);
				float z = Mathf.Max(base.m_FeatherScale.z, 0f);
				base.m_FeatherScale = new Vector3(x, y, z);
			}
			else if (base.m_Shape == Shape.SPHERE)
			{
				base.transform.localScale = Vector3.one * base.m_Radius;
				base.m_FeatherScale = Vector3.one * ((base.m_Radius - base.m_Feather) / base.m_Radius);
			}
		}
	}

	public void OnDrawGizmos()
	{
		if (base.m_Shape == Shape.BOX)
		{
			Gizmos.matrix = base.gameObject.transform.localToWorldMatrix * Matrix4x4.Scale(base.m_FeatherScale);
			Gizmos.color = new Color(1f, 0f, 0f);
			Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
			Gizmos.matrix = base.gameObject.transform.localToWorldMatrix;
			Gizmos.color = new Color(0f, 1f, 0f);
			Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		}
		else if (base.m_Shape == Shape.SPHERE)
		{
			Gizmos.matrix = Matrix4x4.identity * Matrix4x4.Translate(base.transform.position) * Matrix4x4.Scale(base.m_FeatherScale * base.m_Radius);
			Gizmos.color = new Color(1f, 0f, 0f);
			Gizmos.DrawWireSphere(Vector3.zero, 1f);
			Gizmos.matrix = Matrix4x4.identity * Matrix4x4.Translate(base.transform.position) * Matrix4x4.Scale(Vector3.one * base.m_Radius);
			Gizmos.color = new Color(0f, 1f, 0f);
			Gizmos.DrawWireSphere(Vector3.zero, 1f);
		}
	}
}
