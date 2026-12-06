using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TCS_CarRandomSpawner : MonoBehaviour
{
	public Vector2 spawnTime = new Vector2(10f, 20f);

	public Vector2 carSpd = new Vector2(1f, 2f);

	public List<Transform> spawnPts;

	public List<GameObject> cars;

	[Header("Debug")]
	public GameObject spawnedCar;

	public float spawnedCarSpd;

	public float dist;

	public int spwnPtIndex;

	private bool stopped;

	private Coroutine co;

	private void Start()
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		StartCoroutine(RandomSpawn());
	}

	private void Update()
	{
		if (!stopped && spawnedCar != null)
		{
			spawnedCar.transform.Translate(Vector3.forward * spawnedCarSpd * Time.deltaTime, spawnPts[spwnPtIndex]);
			dist = Vector3.Distance(spawnedCar.transform.position, spawnPts[spwnPtIndex].position);
			if (dist > 400f)
			{
				UnityEngine.Object.Destroy(spawnedCar);
				co = StartCoroutine(RandomSpawn());
			}
		}
	}

	private IEnumerator RandomSpawn()
	{
		yield return new WaitForSeconds(UnityEngine.Random.Range(spawnTime.x, spawnTime.y));
		spawnedCar = UnityEngine.Object.Instantiate(cars[UnityEngine.Random.Range(0, cars.Count)]);
		spwnPtIndex = UnityEngine.Random.Range(0, spawnPts.Count);
		spawnedCar.transform.position = spawnPts[spwnPtIndex].position;
		spawnedCar.transform.rotation = spawnPts[spwnPtIndex].rotation;
		spawnedCarSpd = UnityEngine.Random.Range(carSpd.x, carSpd.y);
	}

	public void Stop()
	{
		if (co != null)
		{
			StopCoroutine(co);
		}
		if (spawnedCar != null)
		{
			UnityEngine.Object.Destroy(spawnedCar);
		}
		stopped = true;
	}
}
