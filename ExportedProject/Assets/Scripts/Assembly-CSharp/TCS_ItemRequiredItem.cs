using System.Collections;
using System.Collections.Generic;
using IngredientsList;
using UnityEngine;

public class TCS_ItemRequiredItem : AM_Item
{
	[Header("List the items required here")]
	public bool stickerCheck;

	public List<ItemReq_Set> itemRequired;

	[Header("Ingredients")]
	private TCS_OrderSticker orderSticker;

	[HideInInspector]
	public TCS_Cup cupIngreInfo;

	[HideInInspector]
	public TCS_Pastry pastryInfo;

	[Header("Debug")]
	public string usedItemName;

	public bool blockItemUse;

	private bool locked;

	private TCS_ServingSystemsManager manager;

	public override void Start()
	{
		base.Start();
		cupIngreInfo = GetComponent<TCS_Cup>();
		pastryInfo = GetComponent<TCS_Pastry>();
		manager = TCS_ServingSystemsManager.Instance;
	}

	public override void PickUpItem()
	{
		if (blockItemUse || (!OrderStickerCheck() && !SearchForItemToUse()))
		{
			base.PickUpItem();
		}
	}

	private bool OrderStickerCheck()
	{
		if (!stickerCheck)
		{
			return false;
		}
		if (inventory == null || !inventory.itemInHand)
		{
			return false;
		}
		for (int i = 0; i < itemRequired.Count; i++)
		{
			TCS_OrderSticker component = inventory.itemInHand.GetComponent<TCS_OrderSticker>();
			if (component != null && !itemRequired[i].completed)
			{
				if (!component.orderingCustomer.CheckOrderAcceptPosition())
				{
					return true;
				}
				if (CheckStickerOrder(component))
				{
					return true;
				}
				component.orderingCustomer.CompleteOrder();
				return false;
			}
		}
		return false;
	}

	private bool CheckStickerOrder(TCS_OrderSticker sticker)
	{
		bool flag = false;
		if (cupIngreInfo != null)
		{
			if (sticker.orderType != OrderType.Drink)
			{
				Debug.Log("Item order type is wrong");
				flag = true;
			}
			else if (sticker.orderType == OrderType.Drink && !sticker.CheckCupIngredients(cupIngreInfo))
			{
				Debug.Log("cup ingredient doesn't match");
				flag = true;
			}
		}
		else if (pastryInfo != null)
		{
			if (sticker.orderType != OrderType.Pastry)
			{
				Debug.Log("Item order type is wrong");
				flag = true;
			}
			if (sticker.orderType == OrderType.Pastry && !sticker.CheckPastryContent(pastryInfo))
			{
				Debug.Log("pastry doesn't match");
				flag = true;
			}
		}
		if (flag)
		{
			AudioSource.PlayClipAtPoint(manager.wrongIngredient, base.transform.position);
			base.PickUpItem();
			return true;
		}
		return false;
	}

	public void DestroyItem()
	{
		Object.Destroy(base.gameObject);
	}

	private bool SearchForItemToUse()
	{
		if (inventory == null || !inventory.itemInHand)
		{
			return false;
		}
		for (int i = 0; i < itemRequired.Count; i++)
		{
			if (inventory.itemInHand.name == itemRequired[i].itemName && !itemRequired[i].completed)
			{
				if (!itemRequired[i].repeatable)
				{
					itemRequired[i].completed = true;
				}
				itemRequired[i].activated = !itemRequired[i].activated;
				CheckIfBlenderCupWasUsed(inventory.itemInHand.gameObject);
				if (!itemRequired[i].repickable)
				{
					if (itemRequired[i].useUpItem)
					{
						inventory.GetItemWithIndex(inventory.itemInHand.inInventoryIndex).UseItem(itemPlaced: false);
					}
				}
				else
				{
					itemRequired[i].repickItem = inventory.itemInHand;
					Vector3 position = itemRequired[i].placeableItemPos.position;
					Quaternion rotation = itemRequired[i].placeableItemPos.rotation;
					inventory.DropItem(position, rotation);
				}
				if (itemRequired[i].sfx != null)
				{
					AudioSource.PlayClipAtPoint(itemRequired[i].sfx, base.transform.position);
				}
				Activation(i);
				return true;
			}
			if (!itemRequired[i].completed)
			{
				itemRequired[i].FailedEvent?.Invoke();
			}
		}
		return false;
	}

	private void CheckIfBlenderCupWasUsed(GameObject itemToCheck)
	{
		if (itemToCheck.name == "BlenderCup")
		{
			description += itemToCheck.GetComponent<AM_Item>().description;
			TCS_Cup component = itemToCheck.GetComponent<TCS_Cup>();
			for (int i = 0; i < component.ingreList.Count; i++)
			{
				cupIngreInfo.ingreList.Add(component.ingreList[i]);
			}
		}
	}

	private void Activation(int index)
	{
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
}
