using UnityEngine;

public class CarCam_InteractManager : MonoBehaviour
{
	public float dist = 2f;

	public GameObject interactingObject;

	public static CarCam_InteractManager Instance;

	private void Awake()
	{
		Instance = this;
	}

	private void Update()
	{
		Raycast();
	}

	private void Raycast()
	{
		interactingObject = null;
		if (Physics.Raycast(base.transform.position, base.transform.forward, out var hitInfo, dist))
		{
			interactingObject = hitInfo.collider.gameObject;
		}
	}
}
