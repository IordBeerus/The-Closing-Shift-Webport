using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ParticleCollisionActivation : MonoBehaviour
{
	public ParticleSystem part;

	public List<ParticleCollisionEvent> collisionEvents;

	public List<UnityEvent> EventList;

	private void Start()
	{
		part = GetComponent<ParticleSystem>();
		collisionEvents = new List<ParticleCollisionEvent>();
	}

	private void OnParticleCollision(GameObject other)
	{
		int num = part.GetCollisionEvents(other, collisionEvents);
		for (int i = 0; i < num; i++)
		{
			UnityEngine.Random.InitState(DateTime.Now.Millisecond);
			EventList[UnityEngine.Random.Range(0, EventList.Count)].Invoke();
		}
	}
}
