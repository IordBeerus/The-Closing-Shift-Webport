using UnityEngine;
using UnityEngine.Events;

public class CarCam_ActivationScript : MonoBehaviour
{
	public bool repeatable;

	public UnityEvent OnMouseOver;

	private CarCam_InteractManager manager;

	private bool activated;

	private void Start()
	{
		manager = CarCam_InteractManager.Instance;
	}

	private void Update()
	{
		if (manager.interactingObject == base.gameObject)
		{
			Activate();
		}
	}

	private void Activate()
	{
		if (!activated)
		{
			if (!repeatable)
			{
				activated = true;
			}
			OnMouseOver.Invoke();
		}
	}
}
