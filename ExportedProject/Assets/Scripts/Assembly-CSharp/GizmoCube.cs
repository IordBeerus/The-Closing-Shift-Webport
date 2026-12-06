using UnityEngine;

public class GizmoCube : MonoBehaviour
{
	public Color gizmosColor = new Color(1f, 1f, 1f, 0.25f);

	private void OnDrawGizmos()
	{
		Gizmos.color = gizmosColor;
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
	}
}
