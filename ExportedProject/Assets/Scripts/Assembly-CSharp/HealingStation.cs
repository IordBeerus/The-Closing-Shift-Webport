using UnityEngine;

public class HealingStation : MonoBehaviour
{
	public AudioClip cantHeal;

	public float healAmount = 100f;

	private HealthManager playerHealth;

	private void Start()
	{
		playerHealth = HealthManager.Instance;
	}

	private void Update()
	{
		if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey))
		{
			if (playerHealth.Health < 100f)
			{
				playerHealth.ApplyHeal(healAmount);
			}
			else
			{
				AudioSource.PlayClipAtPoint(cantHeal, base.transform.position);
			}
		}
	}
}
