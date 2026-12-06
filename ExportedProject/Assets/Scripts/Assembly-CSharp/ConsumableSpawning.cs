using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConsumableSpawning : MonoBehaviour
{
	public GameObject spawnObject;

	public List<Transform> SpawnPoints;

	private List<Transform> spawnablePoints;

	public Vector2 spawnNum = new Vector2(3f, 5f);

	public int spawnResetNum = 5;

	public bool respawn;

	public float spawnCountDown = 60f;

	private int spawnedNum;

	private int remainingNum;

	public static ConsumableSpawning Instance;

	[Header("Debug")]
	public List<Transform> savedSpawnPts = new List<Transform>();

	public List<BatteryPickup> batteriesOnPts = new List<BatteryPickup>();

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		Load();
		if (savedSpawnPts.Count == 0)
		{
			Spawn(spawnFromSave: false);
		}
	}

	private void Load()
	{
		if (ES3.KeyExists(base.transform.name + "SpawnPoints", SaveSystemManager.Instance.TempFile))
		{
			LoadData(SaveSystemManager.Instance.TempFile);
			Spawn(spawnFromSave: true);
		}
		else
		{
			Spawn(spawnFromSave: false);
		}
	}

	private void LoadData(string filePath)
	{
		savedSpawnPts = ES3.Load<List<Transform>>(base.transform.name + "SpawnPoints", filePath);
	}

	private void Save()
	{
		ES3.Save(base.transform.name + "SpawnPoints", savedSpawnPts, SaveSystemManager.Instance.TempFile);
	}

	private void SetupSpawn()
	{
		spawnablePoints = SpawnPoints;
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		spawnedNum = UnityEngine.Random.Range(Mathf.RoundToInt(spawnNum.x), Mathf.RoundToInt(spawnNum.y));
		remainingNum = spawnedNum;
	}

	public void PickupItem(BatteryPickup battery)
	{
		remainingNum--;
		for (int i = 0; i < batteriesOnPts.Count; i++)
		{
			if (batteriesOnPts[i] == battery)
			{
				batteriesOnPts.RemoveAt(i);
				savedSpawnPts.RemoveAt(i);
				break;
			}
		}
		Save();
		if (respawn && remainingNum <= spawnResetNum)
		{
			StartCoroutine(SpawnCountDown());
		}
	}

	private IEnumerator SpawnCountDown()
	{
		yield return new WaitForSeconds(spawnCountDown);
		Spawn(spawnFromSave: false);
	}

	private void Spawn(bool spawnFromSave)
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		if (spawnFromSave)
		{
			for (int i = 0; i < savedSpawnPts.Count; i++)
			{
				GameObject obj = UnityEngine.Object.Instantiate(spawnObject);
				obj.transform.position = savedSpawnPts[i].position;
				spawnedNum++;
				remainingNum++;
				BatteryPickup component = obj.GetComponent<BatteryPickup>();
				batteriesOnPts.Add(component);
				if (component != null)
				{
					component.spawnManager = this;
				}
			}
			return;
		}
		SetupSpawn();
		RemoveAll();
		for (int j = 0; j < spawnedNum; j++)
		{
			int index = UnityEngine.Random.Range(0, spawnablePoints.Count);
			GameObject gameObject = UnityEngine.Object.Instantiate(spawnObject, spawnablePoints[index]);
			spawnablePoints.RemoveAt(index);
			savedSpawnPts.Add(gameObject.transform);
			gameObject.transform.localPosition = Vector3.zero;
			BatteryPickup component2 = gameObject.GetComponent<BatteryPickup>();
			component2.spawned = true;
			batteriesOnPts.Add(component2);
			if (component2 != null)
			{
				component2.spawnManager = this;
			}
		}
		Save();
	}

	private void RemoveAll()
	{
		if (savedSpawnPts.Count > 0)
		{
			savedSpawnPts.Clear();
		}
		for (int i = 0; i < batteriesOnPts.Count; i++)
		{
			UnityEngine.Object.Destroy(batteriesOnPts[i]);
		}
		batteriesOnPts.Clear();
		for (int j = 0; j < SpawnPoints.Count; j++)
		{
			if (SpawnPoints[j].transform.childCount > 0)
			{
				UnityEngine.Object.Destroy(SpawnPoints[j].transform.GetChild(0).gameObject);
			}
		}
	}

	public void AddSpawnPoints(GameObject SPList)
	{
		for (int i = 0; i < SPList.transform.childCount; i++)
		{
			SpawnPoints.Add(SPList.transform.GetChild(i));
		}
	}
}
