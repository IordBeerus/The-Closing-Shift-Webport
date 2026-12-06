using UnityEngine;
using UnityEngine.Events;

public class RigidbodyCollideEvent : MonoBehaviour
{
	public UnityEvent OnCollide;

	public string collisionTag = "Untagged";

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.CompareTag(collisionTag))
		{
			OnCollide.Invoke();
		}
	}
}
