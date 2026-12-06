using UnityEngine;

public class TCS_ServingSystemsStart : MonoBehaviour
{
	private TCS_ServingSystemsManager manager;

	private void Start()
	{
		manager = TCS_ServingSystemsManager.Instance;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag("Player"))
		{
			manager.StartServing();
		}
	}
}
