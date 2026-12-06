using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class TCS_CustomerCar : MonoBehaviour
{
	public CB_Customer passenger;

	public GameObject customerCar;

	public int currentWP;

	public bool carMoving;

	public float wpDist;

	public bool haltOnComplete;

	public NavMeshAgent carAgent;

	public List<TCS_CarWaypoints> carWaypoints;

	private TCS_CustomerCarSpawner manager;

	private GameObject lights;

	private AudioSource sound;

	private void Start()
	{
		manager = TCS_CustomerCarSpawner.Instance;
		carAgent.speed = 5f;
		carAgent.acceleration = 60f;
		carMoving = true;
		lights = GetComponentInChildren<Light>().gameObject;
		sound = GetComponentInChildren<AudioSource>();
	}

	private void Update()
	{
		CarFunction();
		CarsOnStopNStart();
	}

	private void CarsOnStopNStart()
	{
		if (lights != null)
		{
			if (!carMoving)
			{
				lights.SetActive(value: false);
			}
			else
			{
				lights.SetActive(value: true);
			}
		}
		if (sound != null)
		{
			if (!carMoving)
			{
				if (sound.isPlaying)
				{
					sound.Stop();
				}
			}
			else
			{
				carAgent.enabled = true;
				if (!sound.isPlaying)
				{
					sound.Play();
				}
			}
		}
		if (carAgent != null)
		{
			if (carMoving)
			{
				carAgent.enabled = true;
			}
			else
			{
				carAgent.enabled = false;
			}
		}
	}

	public void CarFunction()
	{
		if (carMoving)
		{
			wpDist = Vector3.Distance(base.transform.position, carWaypoints[currentWP].wp.position);
			if (wpDist < 0.7f)
			{
				carMoving = false;
				manager.OnCarWaypointReach(this);
			}
		}
	}

	public void CarStop()
	{
		carAgent.velocity = Vector3.zero;
		carAgent.ResetPath();
	}

	public void ParkCar()
	{
		CarStop();
		carAgent.transform.rotation = carWaypoints[currentWP].wp.rotation;
		carAgent.transform.position = carWaypoints[currentWP].wp.position;
	}
}
