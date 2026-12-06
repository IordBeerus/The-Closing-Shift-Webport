using UnityEngine;

public class ProximityShow : MonoBehaviour
{
	public Transform player;

	public Renderer render;

	private void Update()
	{
		if (player != null)
		{
			render.sharedMaterial.SetVector("_PlayerPosition", player.position);
		}
	}
}
