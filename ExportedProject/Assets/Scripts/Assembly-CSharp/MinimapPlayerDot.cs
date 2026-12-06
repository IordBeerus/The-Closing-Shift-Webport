using UnityEngine;

public class MinimapPlayerDot : MonoBehaviour
{
	public Transform playerCar;

	private void Update()
	{
		base.transform.position = new Vector3(playerCar.position.x, base.transform.position.y, playerCar.position.z);
	}
}
