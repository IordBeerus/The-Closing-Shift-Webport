using System;
using System.Collections.Generic;
using IngredientsList;
using UnityEngine;

public class TCS_OrderStickerMachine : MonoBehaviour
{
	public AM_Item itemToInstantiate;

	public Transform itemSpwnPos;

	public GameObject customerOrderAcceptPos;

	private AM_Inventory inventory;

	private TCS_PastryManager pastryManager;

	[Header("Debug")]
	public List<OrderQueue> OrderQueues;

	public List<TCS_OrderCustomer> CustomerQueues;

	private bool printedOut;

	private AM_Item spawnedSticker;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
		pastryManager = TCS_PastryManager.Instance;
	}

	public void QueuePrint(TCS_OrderCustomer orderInfo)
	{
		for (int i = 0; i < orderInfo.OrderQueues.Count; i++)
		{
			CustomerQueues.Add(orderInfo);
			OrderQueues.Add(orderInfo.OrderQueues[i]);
			Debug.Log("queued order: " + orderInfo.OrderQueues[i].recipeDisplayName);
		}
		if (!printedOut)
		{
			PrintOut();
		}
	}

	public void PrintOut()
	{
		if (OrderQueues.Count >= 1)
		{
			printedOut = true;
			AM_Item aM_Item = UnityEngine.Object.Instantiate(itemToInstantiate);
			TCS_OrderSticker component = aM_Item.GetComponent<TCS_OrderSticker>();
			aM_Item.name = itemToInstantiate.name;
			aM_Item.transform.position = itemSpwnPos.position;
			aM_Item.transform.rotation = itemSpwnPos.rotation;
			aM_Item.transform.SetParent(itemSpwnPos.transform);
			aM_Item.delegateOnPickup = (AM_Item.Delegate_OnPickup)Delegate.Combine(aM_Item.delegateOnPickup, new AM_Item.Delegate_OnPickup(GotSticker));
			spawnedSticker = aM_Item;
			component.orderType = OrderQueues[0].orderType;
			if (OrderQueues[0].orderType == OrderType.Drink)
			{
				component.ingredientList = OrderQueues[0].Ingredient;
				aM_Item.description = OrderQueues[0].recipeDisplayName;
			}
			else if (OrderQueues[0].orderType == OrderType.Pastry)
			{
				aM_Item.description = pastryManager.GetLocalizedIngredient(OrderQueues[0].Pastry);
				component.pastryType = OrderQueues[0].Pastry;
			}
			component.orderingCustomer = CustomerQueues[0];
			component.parentMachine = this;
			OrderQueues.RemoveAt(0);
			CustomerQueues.RemoveAt(0);
		}
	}

	public void GotSticker(AM_Item sticker)
	{
		printedOut = false;
		sticker.delegateOnPickup = (AM_Item.Delegate_OnPickup)Delegate.Remove(sticker.delegateOnPickup, new AM_Item.Delegate_OnPickup(GotSticker));
		spawnedSticker = null;
		PrintOut();
	}

	public void ClearStickers()
	{
		printedOut = false;
		OrderQueues.Clear();
		CustomerQueues.Clear();
		if (spawnedSticker != null)
		{
			AM_Item aM_Item = spawnedSticker;
			aM_Item.delegateOnPickup = (AM_Item.Delegate_OnPickup)Delegate.Remove(aM_Item.delegateOnPickup, new AM_Item.Delegate_OnPickup(GotSticker));
			spawnedSticker.gameObject.SetActive(value: false);
			spawnedSticker = null;
		}
	}
}
