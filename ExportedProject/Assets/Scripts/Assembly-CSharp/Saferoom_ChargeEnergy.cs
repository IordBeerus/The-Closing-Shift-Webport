using UnityEngine;

public class Saferoom_ChargeEnergy : MonoBehaviour
{
	public AudioClip cantCharge;

	private InputController input;

	private KeyCode UseKey;

	private BatteryBar bar;

	private HealthManager playerHealth;

	private void Start()
	{
		input = Singleton<InputController>.Instance;
		bar = BatteryBar.Instance;
		playerHealth = HealthManager.Instance;
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			UseKey = input.GetInput("Interact");
		}
		if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(UseKey))
		{
			if (!bar.fullyCharged && playerHealth.Health > 50f)
			{
				bar.ChargeAll();
				DamagePlayer();
			}
			else
			{
				AudioSource.PlayClipAtPoint(cantCharge, base.transform.position);
			}
		}
	}

	private void DamagePlayer()
	{
		playerHealth.ApplyDamage(50f);
	}
}
