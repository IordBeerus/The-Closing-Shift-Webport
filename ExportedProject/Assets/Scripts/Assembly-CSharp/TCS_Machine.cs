using System;
using System.Collections;
using System.Collections.Generic;
using IngredientsList;
using UnityEngine;

public class TCS_Machine : MonoBehaviour
{
	public enum MachineType
	{
		IngredientAddMachine = 0,
		Blender = 1,
		PastryBag = 2
	}

	public bool itemPlaced;

	[Header("Cup content modifier")]
	public MachineType machineType;

	public IngredientsType ingreAdd;

	private string localizedIngreAdd;

	[Space]
	public List<TCS_ItemReq_Set> itemRequired;

	private KeyCode UseKey;

	private AM_Inventory inventory;

	private InteractManager intManager;

	private InputController input;

	private bool locked;

	private bool localized;

	[Header("Debug")]
	public string storedItemDesc;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
		intManager = InteractManager.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
		UseKey = InteractManager.interactKey;
		input = Singleton<InputController>.Instance;
		for (int i = 0; i < itemRequired.Count; i++)
		{
			if (itemRequired[i].StoredItem != null)
			{
				itemRequired[i].initialStoredItem = true;
			}
		}
	}

	private void LocalizeIngre()
	{
		if (!localized)
		{
			if (machineType == MachineType.IngredientAddMachine)
			{
				int num = (int)ingreAdd;
				localizedIngreAdd = TCS_CoffeeManager.Instance.IngresLoc[num];
			}
			localized = true;
		}
	}

	private void Update()
	{
		LocalizeIngre();
		if (input.HasInputs())
		{
			UseKey = input.GetInput("Interact");
		}
		if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(UseKey))
		{
			Interact();
		}
	}

	private void StoreInputItem(AM_Item insertedItem, int itemIndex)
	{
		inventory.UnequipItem();
		insertedItem.isDropped = true;
		if (itemRequired[itemIndex].StoredItem == null)
		{
			itemRequired[itemIndex].StoredItem = UnityEngine.Object.Instantiate(insertedItem.gameObject);
			itemRequired[itemIndex].StoredItem.name = insertedItem.name;
			AM_Item component = itemRequired[itemIndex].StoredItem.GetComponent<AM_Item>();
			ResetNewItemSettings(component);
			AddIngredient(insertedItem, itemIndex, component);
			itemRequired[itemIndex].StoredItem.gameObject.SetActive(value: false);
		}
		else if (machineType == MachineType.PastryBag)
		{
			UsePastryBag(insertedItem, itemIndex);
		}
	}

	private void AddIngredient(AM_Item insertedItem, int itemIndex, AM_Item itemComp)
	{
		if (machineType == MachineType.IngredientAddMachine)
		{
			itemComp.description = itemComp.description + " + " + localizedIngreAdd;
			TCS_Cup component = itemRequired[itemIndex].StoredItem.gameObject.GetComponent<TCS_Cup>();
			if (component != null)
			{
				component.ingreList.Add(ingreAdd);
			}
		}
		if (machineType == MachineType.Blender)
		{
			UseBlender(insertedItem, itemIndex);
			storedItemDesc = insertedItem.description;
		}
		itemComp.delegateOnPickup = (AM_Item.Delegate_OnPickup)Delegate.Combine(itemComp.delegateOnPickup, new AM_Item.Delegate_OnPickup(NewItemIsPickedUp));
		TCS_ItemRequiredItem component2 = itemComp.GetComponent<TCS_ItemRequiredItem>();
		if (component2 != null)
		{
			component2.blockItemUse = true;
		}
		itemPlaced = true;
	}

	private void UsePastryBag(AM_Item insertedItem, int itemIndex)
	{
		GameObject obj = UnityEngine.Object.Instantiate(itemRequired[itemIndex].StoredItem);
		AM_Item component = obj.GetComponent<AM_Item>();
		TCS_Pastry component2 = obj.GetComponent<TCS_Pastry>();
		TCS_Pastry component3 = insertedItem.GetComponent<TCS_Pastry>();
		ResetNewItemSettings(component);
		obj.name = itemRequired[itemIndex].StoredItem.name;
		component2.content = component3.content;
		component.description = insertedItem.description;
		component.delegateOnPickup = (AM_Item.Delegate_OnPickup)Delegate.Combine(component.delegateOnPickup, new AM_Item.Delegate_OnPickup(NewItemIsPickedUp));
		TCS_ItemRequiredItem component4 = component.GetComponent<TCS_ItemRequiredItem>();
		if (component4 != null)
		{
			component4.blockItemUse = true;
		}
		itemPlaced = true;
	}

	private void NewItemIsPickedUp(AM_Item newItem)
	{
		newItem.delegateOnPickup = (AM_Item.Delegate_OnPickup)Delegate.Remove(newItem.delegateOnPickup, new AM_Item.Delegate_OnPickup(NewItemIsPickedUp));
		TCS_ItemRequiredItem component = newItem.GetComponent<TCS_ItemRequiredItem>();
		if (component != null)
		{
			component.blockItemUse = false;
		}
		itemPlaced = false;
	}

	private void UseBlender(AM_Item insertedItem, int itemIndex)
	{
		TCS_Cup component = itemRequired[itemIndex].StoredItem.gameObject.GetComponent<TCS_Cup>();
		if (!(component != null))
		{
			return;
		}
		TCS_Cup component2 = insertedItem.GetComponent<TCS_Cup>();
		AM_Item component3 = insertedItem.GetComponent<AM_Item>();
		component.ingreList.Clear();
		component3.description = "";
		for (int i = 0; i < component2.ingreList.Count; i++)
		{
			if (component2.ingreList[i] == IngredientsType.Ice)
			{
				component.ingreList.Add(IngredientsType.BlendedIce);
				component3.description = component3.description + " + " + TCS_CoffeeManager.Instance.GetLocalizedIngredient(IngredientsType.BlendedIce);
			}
			else
			{
				component.ingreList.Add(component2.ingreList[i]);
				component3.description = component3.description + " + " + TCS_CoffeeManager.Instance.GetLocalizedIngredient(component2.ingreList[i]);
			}
		}
	}

	private void ResetNewItemSettings(AM_Item item)
	{
		item.SetLayerRecursively(item.gameObject, 0);
		item.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
		item.isInHand = false;
		item.isInInventory = false;
		item.rotateItem = false;
		item.pocketItem = false;
		item.isDropped = true;
	}

	public void ActivateStoredItem(int machineItemIndex)
	{
		Debug.Log("activate stored object");
		if (itemRequired[machineItemIndex].initialStoredItem)
		{
			GameObject obj = UnityEngine.Object.Instantiate(itemRequired[machineItemIndex].StoredItem);
			obj.name = itemRequired[machineItemIndex].StoredItem.name;
			AM_Item component = obj.GetComponent<AM_Item>();
			ResetNewItemSettings(component);
		}
		itemRequired[machineItemIndex].StoredItem.gameObject.SetActive(value: true);
		itemRequired[machineItemIndex].StoredItem.transform.position = itemRequired[machineItemIndex].activatePos.position;
		itemRequired[machineItemIndex].StoredItem.transform.rotation = itemRequired[machineItemIndex].activatePos.rotation;
		itemRequired[machineItemIndex].StoredItem.transform.localScale = Vector3.one;
		if (machineType == MachineType.Blender)
		{
			itemRequired[machineItemIndex].StoredItem.GetComponent<AM_Item>().description = storedItemDesc;
			TCS_Cup component2 = itemRequired[machineItemIndex].StoredItem.GetComponent<TCS_Cup>();
			for (int i = 0; i < component2.ingreList.Count; i++)
			{
				if (component2.ingreList[i] != IngredientsType.BlendedIce)
				{
					continue;
				}
				for (int j = 0; j < itemRequired[machineItemIndex].StoredItem.transform.childCount; j++)
				{
					if (itemRequired[machineItemIndex].StoredItem.transform.GetChild(j).name == "Ice_blended")
					{
						itemRequired[machineItemIndex].StoredItem.transform.GetChild(j).gameObject.SetActive(value: true);
					}
					if (itemRequired[machineItemIndex].StoredItem.transform.GetChild(j).name == "ice_cube")
					{
						itemRequired[machineItemIndex].StoredItem.transform.GetChild(j).gameObject.SetActive(value: false);
					}
				}
			}
		}
		if (!itemRequired[machineItemIndex].initialStoredItem)
		{
			itemRequired[machineItemIndex].StoredItem = null;
		}
	}

	private void Interact()
	{
		if (itemPlaced || locked)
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
						AM_Item itemWithIndex = inventory.GetItemWithIndex(inventory.itemInHand.inInventoryIndex);
						StoreInputItem(itemWithIndex, j);
						itemWithIndex.UseItem(itemPlaced: false);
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
					StoreInputItem(itemRequired[j].repickItem, j);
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
			if (itemRequired[i].repickItem == item)
			{
				itemRequired[i].OnRepick.Invoke();
				itemRequired[i].activated = false;
				break;
			}
		}
	}
}
