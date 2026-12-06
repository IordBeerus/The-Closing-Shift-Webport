using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TCS_CleaningProducts : MonoBehaviour
{
	public List<string> TrashItems;

	public UnityEvent OnActivate;

	private AM_Inventory inventory;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
	}

	public void TrashAllItemsInInventory()
	{
		OnActivate?.Invoke();
		for (int i = 0; i < inventory.ItemSlots.Count; i++)
		{
			if (inventory.ItemSlots[i].transform.childCount <= 0)
			{
				continue;
			}
			for (int j = 0; j < TrashItems.Count; j++)
			{
				if (inventory.ItemSlots[i].transform.GetChild(0).name == TrashItems[j])
				{
					Debug.Log(inventory.ItemSlots[i].transform.GetChild(0).name);
					inventory.RemoveItemFromInventoryByName(inventory.ItemSlots[i].transform.GetChild(0).name, unequip: true);
				}
			}
		}
	}
}
