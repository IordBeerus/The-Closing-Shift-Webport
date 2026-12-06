using UnityEngine;
using UnityEngine.Events;

public class RB_HitRegisterEvent : MonoBehaviour
{
	public GameObject hitTarget;

	public UnityEvent OnHit;

	public bool repeatable;

	private bool activated;

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (hit.gameObject == hitTarget)
		{
			Hit();
		}
	}

	private void Hit()
	{
		if (!activated)
		{
			if (!repeatable)
			{
				activated = true;
			}
			OnHit.Invoke();
		}
	}
}
