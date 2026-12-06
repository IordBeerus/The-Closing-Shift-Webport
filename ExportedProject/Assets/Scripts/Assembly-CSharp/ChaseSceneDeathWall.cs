using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ChaseSceneDeathWall : MonoBehaviour
{
	public UnityEvent OnIn;

	public UnityEvent OnOut;

	private bool playerIn;

	private Coroutine co;

	private HealthManager playerHealth;

	private void Start()
	{
		playerHealth = HealthManager.Instance;
	}

	private void Update()
	{
		if (playerIn)
		{
			if (co == null)
			{
				co = StartCoroutine(DeathTimer());
			}
		}
		else if (co != null)
		{
			StopCoroutine(co);
			co = null;
		}
	}

	private IEnumerator DeathTimer()
	{
		yield return new WaitForSeconds(7f);
		playerHealth.Die();
		co = null;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			OnIn.Invoke();
			playerIn = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			OnOut.Invoke();
			playerIn = false;
		}
	}
}
