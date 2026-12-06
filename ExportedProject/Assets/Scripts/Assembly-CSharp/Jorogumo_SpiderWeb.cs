using System.Collections.Generic;
using UnityEngine;

public class Jorogumo_SpiderWeb : MonoBehaviour
{
	public float healthDmg = 5f;

	public AudioClip hitSfx;

	private ParticleSystem PSystem;

	private List<ParticleCollisionEvent> CollisionEvents = new List<ParticleCollisionEvent>();

	private void Start()
	{
		PSystem = GetComponent<ParticleSystem>();
	}

	private void Update()
	{
	}

	public void OnParticleCollision(GameObject other)
	{
		AudioSource.PlayClipAtPoint(hitSfx, base.transform.position);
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
				other.GetComponent<HealthManager>().ApplyDamage(healthDmg);
			}
		}
	}
}
