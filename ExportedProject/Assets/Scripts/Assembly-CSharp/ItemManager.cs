using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
	public bool disableScript;

	public MC_ItemDatabase ItemDatabase;

	public static ItemManager Instance;

	private AM_Inventory inventory;

	public void Save()
	{
		if (!disableScript)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < inventory.ItemsInInventory.Count; i++)
			{
				list.Add(inventory.ItemsInInventory[i].name);
			}
			ES3.Save("SavedItemsInInventory", list, SaveSystemManager.Instance.TempFile);
		}
	}

	private void Load()
	{
		if (!disableScript)
		{
			if (ES3.KeyExists("SavedItemsInInventory", SaveSystemManager.Instance.TempFile))
			{
				LoadFromSaveData(SaveSystemManager.Instance.TempFile);
			}
			else if (ES3.KeyExists("SavedItemsInInventory", SaveSystemManager.Instance.CurrentFile))
			{
				LoadFromSaveData(SaveSystemManager.Instance.CurrentFile);
			}
		}
	}

	private void LoadFromSaveData(string dataType)
	{
		List<string> list = ES3.Load<List<string>>("SavedItemsInInventory", dataType);
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < ItemDatabase.item.Count; j++)
			{
				if (ItemDatabase.item[j].name == list[i])
				{
					AM_Item aM_Item = Object.Instantiate(ItemDatabase.item[j]);
					aM_Item.name = ItemDatabase.item[j].name;
					aM_Item.PickUpItem();
				}
			}
		}
	}

	private void Awake()
	{
		Instance = this;
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
		inventory = AM_Inventory.Instance;
		Load();
	}

	private IEnumerator DelayBeforeUnequip()
	{
		yield return new WaitForSeconds(0.1f);
		inventory.UnequipItem();
	}

	private void Update()
	{
	}
}
