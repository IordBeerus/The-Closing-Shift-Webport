using System.Collections.Generic;
using UnityEngine;

public class TCS_TrashCan : MonoBehaviour
{
	public List<string> IgnoreItemList;

	public AudioClip trashSfx;

	private KeyCode UseKey;

	private InputController input;

	private AM_Inventory inventory;

	private void Start()
	{
		UseKey = InteractManager.interactKey;
		input = Singleton<InputController>.Instance;
		inventory = AM_Inventory.Instance;
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			UseKey = input.GetInput("Interact");
		}
		if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(UseKey))
		{
			Interact();
		}
	}

	private void Interact()
	{
		if (!inventory.itemInHand)
		{
			return;
		}
		for (int i = 0; i < IgnoreItemList.Count; i++)
		{
			if (inventory.itemInHand.name == IgnoreItemList[i])
			{
				return;
			}
		}
		inventory.GetItemWithIndex(inventory.itemInHand.inInventoryIndex).UseItem(itemPlaced: false);
		AudioSource.PlayClipAtPoint(trashSfx, base.transform.position);
	}

	public void TrashAllItemsInInventory()
	{
		for (int i = 0; i < inventory.ItemSlots.Count; i++)
		{
			bool flag = false;
			for (int j = 0; j < IgnoreItemList.Count; j++)
			{
				if (inventory.ItemSlots[i].transform.childCount > 0 && inventory.ItemSlots[i].transform.GetChild(0).name == IgnoreItemList[j])
				{
					flag = true;
				}
			}
			if (!flag)
			{
				inventory.RemoveItemFromInventory(i, unequipItem: true);
			}
		}
	}
}
