using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PatreonVendingMachine : MonoBehaviour
{
	public List<AM_Item> patronFoods;

	public List<GameObject> placedFoods;

	public UnityEvent UsedFoodTicket;

	public ItemRequired targetItemReqScript;

	[Header("Debug")]
	public string foodPlayerBought;

	private AM_Inventory inventory;

	public static PatreonVendingMachine Instance;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		if (ES3.KeyExists("PatreonItemPicked", SaveSystemManager.Instance.TempFile))
		{
			foodPlayerBought = ES3.Load<string>("PatreonItemPicked", SaveSystemManager.Instance.TempFile);
			EnableFood();
			ChangeRequiredItemName();
		}
		else if (ES3.KeyExists("PatreonItemPicked", SaveSystemManager.Instance.CurrentFile))
		{
			foodPlayerBought = ES3.Load<string>("PatreonItemPicked", SaveSystemManager.Instance.CurrentFile);
			EnableFood();
			ChangeRequiredItemName();
		}
		inventory = AM_Inventory.Instance;
	}

	private void EnableFood()
	{
		for (int i = 0; i < placedFoods.Count; i++)
		{
			if (placedFoods[i].name == foodPlayerBought)
			{
				placedFoods[i].SetActive(value: true);
			}
		}
	}

	public void ButtonPress(AM_Item food)
	{
		for (int i = 0; i < patronFoods.Count; i++)
		{
			if (patronFoods[i] == food)
			{
				patronFoods[i].PickUpItem();
				UsedFoodTicket.Invoke();
				foodPlayerBought = patronFoods[i].name;
				ES3.Save("PatreonItemPicked", foodPlayerBought, SaveSystemManager.Instance.TempFile);
				EnableFood();
				ChangeRequiredItemName();
			}
		}
	}

	public void ChangeRequiredItemName()
	{
		targetItemReqScript.itemRequired[0].itemName = foodPlayerBought;
	}

	public void ChangeNameOfPickedItemInInventory()
	{
		StartCoroutine(DelayBeforeNameChange());
	}

	private IEnumerator DelayBeforeNameChange()
	{
		yield return new WaitForSeconds(0.1f);
		inventory.ItemSlots[inventory.FindItemInInventory(foodPlayerBought)].transform.GetChild(0).name = "Food";
	}
}
