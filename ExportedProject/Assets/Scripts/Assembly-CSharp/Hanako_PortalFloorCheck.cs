using UnityEngine;

public class Hanako_PortalFloorCheck : MonoBehaviour
{
	public Hanako_Behavior master;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			master.PlayerEnteredFloor(this);
		}
	}
}
