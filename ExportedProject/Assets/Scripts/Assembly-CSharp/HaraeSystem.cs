using System;
using UnityEngine;

public class HaraeSystem : MonoBehaviour
{
	public GameObject lightGO;

	public Collider col;

	public AudioSource hitEnemy;

	private AM_Inventory inventory;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
		AM_Inventory aM_Inventory = inventory;
		aM_Inventory.unequipItemDel = (AM_Inventory.UnequipItemDel)Delegate.Combine(aM_Inventory.unequipItemDel, new AM_Inventory.UnequipItemDel(UnequipItem));
	}

	private void Update()
	{
		if (inventory.isUsingHarae)
		{
			if (!lightGO.activeSelf)
			{
				lightGO.SetActive(value: true);
				col.enabled = true;
			}
		}
		else if (lightGO.activeSelf)
		{
			lightGO.SetActive(value: false);
			col.enabled = false;
		}
	}

	private void UnequipItem()
	{
		inventory.isUsingHarae = false;
		if ((bool)inventory.itemInHand && inventory.itemInHand.name != "Harae")
		{
			inventory.isUsingHarae = false;
		}
	}

	private void OnDestroy()
	{
		if (inventory != null)
		{
			AM_Inventory aM_Inventory = inventory;
			aM_Inventory.unequipItemDel = (AM_Inventory.UnequipItemDel)Delegate.Remove(aM_Inventory.unequipItemDel, new AM_Inventory.UnequipItemDel(UnequipItem));
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Enemy"))
		{
			Setsuna_City_AI component = other.GetComponent<Setsuna_City_AI>();
			hitEnemy.Play();
			component.HaraeUsed();
		}
	}
}
