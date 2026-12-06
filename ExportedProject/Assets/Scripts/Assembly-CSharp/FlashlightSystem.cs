using System;
using UnityEngine;

public class FlashlightSystem : MonoBehaviour
{
	[HideInInspector]
	public FlashlightSystem_Manager manager;

	private AM_Item flashlight;

	public Light lite;

	private AM_Inventory inventory;

	private void Start()
	{
		flashlight = GetComponent<AM_Item>();
		manager = FlashlightSystem_Manager.Instance;
		inventory = AM_Inventory.Instance;
		AM_Inventory aM_Inventory = inventory;
		aM_Inventory.unequipItemDel = (AM_Inventory.UnequipItemDel)Delegate.Combine(aM_Inventory.unequipItemDel, new AM_Inventory.UnequipItemDel(UnequipItem));
	}

	private void Update()
	{
		if (flashlight.isInHand)
		{
			if (inventory.isUsingFlashlight)
			{
				lite.gameObject.SetActive(value: true);
				Quaternion b = Quaternion.LookRotation(manager.TrackingPosition.position - base.transform.position);
				Quaternion rotation = lite.transform.rotation;
				lite.transform.rotation = Quaternion.Slerp(rotation, b, Time.deltaTime * 10f);
			}
			else
			{
				lite.gameObject.SetActive(value: false);
			}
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

	private void UnequipItem()
	{
		inventory.isUsingFlashlight = false;
		if ((bool)inventory.itemInHand && inventory.itemInHand.name != "Flashlight")
		{
			inventory.isUsingFlashlight = false;
		}
	}
}
