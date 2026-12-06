using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class InventoryContainer : MonoBehaviour, ISaveable
{
	[Serializable]
	public class ItemKeyValue
	{
		public int ItemID;

		public int Amount;
	}

	private Inventory inventory;

	private ContainerItem selectedItem;

	private ContainerItem lastSelectedItem;

	private List<ContainerItemData> ContainterItemsData = new List<ContainerItemData>();

	public List<ItemKeyValue> StartingItems = new List<ItemKeyValue>();

	[Header("Settings")]
	public string containerName;

	public int containerSpace;

	[Header("Sounds")]
	public AudioClip OpenSound;

	[Range(0f, 1f)]
	public float Volume = 1f;

	[HideInInspector]
	public bool isOpened;

	public bool IsSelecting()
	{
		return selectedItem;
	}

	public ContainerItem GetSelectedItem()
	{
		return selectedItem;
	}

	private void Awake()
	{
		inventory = Singleton<Inventory>.Instance;
	}

	private void Start()
	{
		if (StartingItems.Count <= 0)
		{
			return;
		}
		foreach (ItemKeyValue startingItem in StartingItems)
		{
			ContainterItemsData.Add(new ContainerItemData(inventory.GetItem(startingItem.ItemID), startingItem.Amount));
		}
	}

	private void Update()
	{
		if (!isOpened)
		{
			return;
		}
		if (inventory.ContainterItemsCache.Count > 0 && inventory.ContainterItemsCache.Any((ContainerItem item) => item.IsSelected()))
		{
			selectedItem = inventory.ContainterItemsCache.SingleOrDefault((ContainerItem item) => item.IsSelected());
			lastSelectedItem = selectedItem;
		}
		else
		{
			selectedItem = null;
		}
	}

	public void UseObject()
	{
		if ((bool)OpenSound)
		{
			AudioSource.PlayClipAtPoint(OpenSound, base.transform.position, Volume);
		}
		inventory.ContainterItemsCache.Clear();
		inventory.ShowInventoryContainer(this, ContainterItemsData.ToArray(), containerName);
		isOpened = true;
	}

	public void StoreItem(Item item, int amount)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(inventory.containerItem, inventory.ContainterContent.transform);
		ContainerItemData item2 = new ContainerItemData(item, amount);
		gameObject.GetComponent<ContainerItem>().inventoryContainer = this;
		gameObject.GetComponent<ContainerItem>().item = item;
		gameObject.GetComponent<ContainerItem>().amount = amount;
		gameObject.name = "CoItem_" + item.Title.Replace(" ", "");
		ContainterItemsData.Add(item2);
		inventory.ContainterItemsCache.Add(gameObject.GetComponent<ContainerItem>());
	}

	public void TakeBack(Item item = null)
	{
		if (inventory.CheckInventorySpace())
		{
			if (item != null)
			{
				if (ContainsItemID(item.ID))
				{
					ContainerItem containerItem = GetContainerItem(item.ID);
					inventory.AddItem(item.ID, containerItem.amount);
					UnityEngine.Object.Destroy(containerItem.gameObject);
					RemoveItem(item.ID);
				}
			}
			else
			{
				GameObject obj = lastSelectedItem.gameObject;
				inventory.AddItem(lastSelectedItem.item.ID, lastSelectedItem.amount);
				RemoveItem(lastSelectedItem.item.ID);
				UnityEngine.Object.Destroy(obj);
			}
		}
		else
		{
			inventory.DeselectSelected();
			inventory.ShowNotification("No Space in Inventory!");
		}
	}

	public void AddItemAmount(Item item, int amount)
	{
		ContainerItemData containerItemData = ContainterItemsData.SingleOrDefault((ContainerItemData citem) => citem.item.ID == item.ID);
		containerItemData.amount += amount;
		GetContainerItem(item.ID).amount = containerItemData.amount;
	}

	private void RemoveItem(int id)
	{
		for (int i = 0; i < ContainterItemsData.Count; i++)
		{
			if (ContainterItemsData[i].item.ID == id)
			{
				ContainterItemsData.RemoveAt(i);
				inventory.ContainterItemsCache.RemoveAt(i);
			}
		}
	}

	public int GetContainerCount()
	{
		return ContainterItemsData.Count;
	}

	public bool ContainsItemID(int id)
	{
		return ContainterItemsData.Any((ContainerItemData citem) => citem.item.ID == id);
	}

	public ContainerItem GetContainerItem(int id)
	{
		return inventory.ContainterItemsCache.SingleOrDefault((ContainerItem citem) => citem.item.ID == id);
	}

	public Dictionary<string, object> OnSave()
	{
		if (ContainterItemsData.Count > 0)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			{
				foreach (ContainerItemData containterItemsDatum in ContainterItemsData)
				{
					dictionary.Add(containterItemsDatum.item.ID.ToString(), containterItemsDatum.amount);
				}
				return dictionary;
			}
		}
		return null;
	}

	public void OnLoad(JToken token)
	{
		if (token == null || !token.HasValues)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in token.ToObject<Dictionary<int, int>>())
		{
			ContainterItemsData.Add(new ContainerItemData(inventory.GetItem(item.Key), item.Value));
		}
	}
}
