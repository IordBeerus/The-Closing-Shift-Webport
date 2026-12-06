using UnityEngine;

public class PlayerStickToMovingPlatform : MonoBehaviour
{
	public Transform player;

	private void OnTriggerEnter(Collider other)
	{
		if (other.transform == player)
		{
			player.transform.SetParent(base.transform);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.transform == player)
		{
			player.transform.parent = null;
		}
	}
}
