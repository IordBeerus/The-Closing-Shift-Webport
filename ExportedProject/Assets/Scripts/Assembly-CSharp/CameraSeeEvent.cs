using UnityEngine;
using UnityEngine.Events;

public class CameraSeeEvent : MonoBehaviour
{
	private bool activated;

	public Camera cam;

	public LayerMask blockMask;

	public UnityEvent onLook;

	private void Update()
	{
		if (!activated && CheckIfInView() && cam.enabled)
		{
			onLook.Invoke();
			activated = true;
		}
	}

	private bool CheckIfInView()
	{
		if (!CheckIfBlocked() && OnScreen())
		{
			return true;
		}
		return false;
	}

	private bool CheckIfBlocked()
	{
		Vector3 direction = cam.transform.position - (base.transform.position + Vector3.up);
		if (Physics.Raycast(base.transform.position + Vector3.up, direction, out var _, float.PositiveInfinity, blockMask))
		{
			return true;
		}
		return false;
	}

	private bool OnScreen()
	{
		Vector3 vector = cam.WorldToViewportPoint(base.transform.position);
		if (vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f)
		{
			return vector.y < 1f;
		}
		return false;
	}
}
