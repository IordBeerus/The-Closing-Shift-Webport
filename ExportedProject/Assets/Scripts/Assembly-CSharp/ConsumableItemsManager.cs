using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConsumableItemsManager : MonoBehaviour
{
	public static ConsumableItemsManager Instance;

	public int spawnNum = 2;

	public float spawnInterval = 20f;

	[Header("Debug")]
	public List<ConsumableItems> pickableitems;

	public List<ConsumableItems> spawnedItems;

	private int originalSpawnNum;

	private Coroutine AllPickedUp;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		originalSpawnNum = spawnNum;
	}

	private void Update()
	{
		if (spawnedItems.Count == 0 && AllPickedUp == null)
		{
			AllPickedUp = StartCoroutine(SpawnInterval());
		}
	}

	private IEnumerator SpawnInterval()
	{
		yield return new WaitForSeconds(spawnInterval);
		for (int i = 0; i < spawnNum; i++)
		{
			ConsumableItems consumableItems = pickableitems[Random.Range(0, pickableitems.Count - 1)];
			consumableItems.gameObject.SetActive(value: true);
			spawnedItems.Add(consumableItems);
		}
		AllPickedUp = null;
	}
}
