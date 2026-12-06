using UnityEngine;
using UnityEngine.Events;

public class ObjectCollisionEvent : MonoBehaviour
{
	public GameObject objToHit;

	public UnityEvent OnHit;

	private bool activated;

	private void OnCollisionEnter(Collision collision)
	{
		if (!activated && collision.gameObject == objToHit)
		{
			activated = true;
			OnHit?.Invoke();
			Debug.Log("Hit: " + collision.gameObject.name);
		}
	}
}
