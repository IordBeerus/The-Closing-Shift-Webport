using UnityEngine;

public class PatrolPoint : MonoBehaviour
{
	public float radius;

	public string PlayerTag;

	public string ZombieTag;

	[HideInInspector]
	public bool InTrigger;

	[HideInInspector]
	public bool zombieInTrigger;

	private void Update()
	{
		RaycastHit[] array = Physics.SphereCastAll(base.transform.position, radius, base.transform.forward, radius);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (raycastHit.collider.gameObject.tag == PlayerTag)
			{
				InTrigger = true;
			}
			else if (raycastHit.collider.gameObject.tag == ZombieTag)
			{
				zombieInTrigger = true;
			}
		}
	}

	private void LateUpdate()
	{
		InTrigger = false;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.cyan;
		Gizmos.DrawCube(base.transform.position, new Vector3(0.5f, 0.5f, 0.5f));
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, radius);
	}
}
