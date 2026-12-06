using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemRequired : MonoBehaviour
{
	public List<ItemReq_Set> itemRequired;

	private KeyCode UseKey;

	private AM_Inventory inventory;

	private InteractManager intManager;

	private InputController input;

	private bool locked;

	public void Save()
	{
		List<bool> list = new List<bool>();
		List<bool> list2 = new List<bool>();
		for (int i = 0; i < itemRequired.Count; i++)
		{
			list.Add(itemRequired[i].completed);
			list2.Add(itemRequired[i].activated);
		}
		ES3.Save(GetUniqueId() + "Completes", list, SaveSystemManager.Instance.TempFile);
		ES3.Save(GetUniqueId() + "Activation", list2, SaveSystemManager.Instance.TempFile);
	}

	public void LoadFile()
	{
		if (ES3.KeyExists(GetUniqueId() + "Completes", SaveSystemManager.Instance.TempFile))
		{
			ApplyLoadedFile(SaveSystemManager.Instance.TempFile);
		}
	}

	private void ApplyLoadedFile(string fileName)
	{
		List<bool> list = ES3.Load<List<bool>>(GetUniqueId() + "Completes", fileName);
		List<bool> list2 = ES3.Load<List<bool>>(GetUniqueId() + "Activation", fileName);
		for (int i = 0; i < itemRequired.Count; i++)
		{
			itemRequired[i].completed = list[i];
			itemRequired[i].activated = list2[i];
			if (list2[i] && itemRequired[i].ActivationOnLoad)
			{
				Activation(i);
			}
		}
	}

	private string GetUniqueId()
	{
		return base.transform.position.x.ToString() + base.transform.position.y + base.transform.position.z + base.transform.name;
	}

	private void Start()
	{
		inventory = AM_Inventory.Instance;
		intManager = InteractManager.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
		UseKey = InteractManager.interactKey;
		input = Singleton<InputController>.Instance;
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
		if (locked)
		{
			return;
		}
		if (!inventory.itemInHand)
		{
			for (int i = 0; i < itemRequired.Count; i++)
			{
				if (!itemRequired[i].activated)
				{
					itemRequired[i].FailedEvent?.Invoke();
				}
			}
			return;
		}
		for (int j = 0; j < itemRequired.Count; j++)
		{
			if (itemRequired[j].requiredInInventory != "" && inventory.FindItemInInventory(itemRequired[j].requiredInInventory) == -1)
			{
				itemRequired[j].FailedEvent?.Invoke();
				break;
			}
			if (inventory.itemInHand.name == itemRequired[j].itemName && !itemRequired[j].completed)
			{
				if (!itemRequired[j].repeatable)
				{
					itemRequired[j].completed = true;
				}
				itemRequired[j].activated = !itemRequired[j].activated;
				if (!itemRequired[j].repickable)
				{
					if (itemRequired[j].useUpItem)
					{
						inventory.GetItemWithIndex(inventory.itemInHand.inInventoryIndex).UseItem(itemPlaced: false);
					}
				}
				else
				{
					for (int k = 0; k < itemRequired.Count; k++)
					{
						if (itemRequired[k].repickItem != null)
						{
							return;
						}
					}
					itemRequired[j].repickItem = inventory.itemInHand;
					Vector3 position = itemRequired[j].placeableItemPos.position;
					Quaternion rotation = itemRequired[j].placeableItemPos.rotation;
					inventory.DropItem(position, rotation);
				}
				if (itemRequired[j].sfx != null)
				{
					AudioSource.PlayClipAtPoint(itemRequired[j].sfx, base.transform.position);
				}
				Activation(j);
				break;
			}
			if (!itemRequired[j].completed)
			{
				itemRequired[j].FailedEvent?.Invoke();
			}
		}
	}

	public void ForceCompleteAll()
	{
		for (int i = 0; i < itemRequired.Count; i++)
		{
			itemRequired[i].completed = true;
			Save();
		}
	}

	private void Activation(int index)
	{
		if (itemRequired[index].repickable && itemRequired[index].repickItem != null)
		{
			AM_Item repickItem = itemRequired[index].repickItem;
			repickItem.onRepickup = (AM_Item.OnRepickup)Delegate.Combine(repickItem.onRepickup, new AM_Item.OnRepickup(OnRepickItem));
		}
		itemRequired[index].OnSuccess.Invoke();
		if (base.gameObject.activeSelf)
		{
			StartCoroutine(Delay(index, itemRequired[index].onDelay));
		}
		itemRequired[index].itemUsed = true;
		Save();
	}

	private IEnumerator Delay(int index, float delay)
	{
		locked = true;
		yield return new WaitForSeconds(delay);
		locked = false;
		itemRequired[index].OnSuccessDelayed.Invoke();
	}

	public void OnRepickItem(AM_Item item)
	{
		for (int i = 0; i < itemRequired.Count; i++)
		{
			if (itemRequired[i].itemName == item.name)
			{
				itemRequired[i].repickItem = null;
				itemRequired[i].OnRepick.Invoke();
				itemRequired[i].activated = false;
				break;
			}
		}
	}
}
