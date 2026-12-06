using System.Collections.Generic;
using UnityEngine;

public class Sumire_WaterBeam : MonoBehaviour
{
	public Sumire_Behavior sumire;

	public float energyDmg = 0.001f;

	public float healthDmg = 0.001f;

	private ParticleSystem PSystem;

	private List<ParticleCollisionEvent> CollisionEvents = new List<ParticleCollisionEvent>();

	private BatteryBar battery;

	private HealthManager health;

	private void Start()
	{
		battery = BatteryBar.Instance;
		health = HealthManager.Instance;
		PSystem = GetComponent<ParticleSystem>();
	}

	private void Update()
	{
	}

	public void OnParticleCollision(GameObject other)
	{
		int safeCollisionEventSize = PSystem.GetSafeCollisionEventSize();
		if (safeCollisionEventSize > CollisionEvents.Count)
		{
			CollisionEvents = new List<ParticleCollisionEvent>(safeCollisionEventSize);
		}
		int collisionEvents = PSystem.GetCollisionEvents(other, CollisionEvents);
		for (int i = 0; i < collisionEvents; i++)
		{
			if (other.CompareTag("Player"))
			{
				battery.SuckBattery(energyDmg);
				health.ApplyDamage(healthDmg);
			}
		}
	}
}
