using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour, IDropHandler, IEventSystemHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
	public int id;

	[HideInInspector]
	public Inventory inventory;

	[HideInInspector]
	public Item slotItem;

	[HideInInspector]
	public InventoryItemData itemData;

	[HideInInspector]
	public bool isCombining;

	[HideInInspector]
	public bool isCombinable;

	[HideInInspector]
	public bool isSelected;

	[HideInInspector]
	public bool contexVisible;

	private GameObject ShortcutObj;

	private bool isTriggered;

	private bool isPressed;

	private bool slotEmpty;

	private void Start()
	{
		ShortcutObj = base.transform.GetChild(0).GetChild(1).gameObject;
	}

	private void Update()
	{
		if (!inventory)
		{
			return;
		}
		if ((bool)GetComponentInChildren<InventoryItemData>())
		{
			itemData = GetComponentInChildren<InventoryItemData>();
			slotItem = itemData.item;
		}
		else
		{
			itemData = null;
			slotItem = null;
		}
		if (base.transform.childCount > 1 && (bool)itemData)
		{
			base.transform.GetChild(0).GetComponent<Image>().sprite = inventory.slotItemOutline;
			GetComponent<Image>().enabled = true;
			slotEmpty = false;
			if (Input.GetKeyDown(KeyCode.Mouse1) && !isCombining && isTriggered && !isPressed)
			{
				inventory.selectedID = id;
				IsClicked();
				if (!contexVisible)
				{
					contexVisible = true;
				}
				else
				{
					inventory.ShowContexMenu(show: false);
					contexVisible = false;
				}
				isPressed = true;
			}
			else if (isPressed)
			{
				isPressed = false;
			}
			if (isSelected && contexVisible)
			{
				if (!slotItem.useItemSwitcher)
				{
					inventory.ShowContexMenu(show: true, slotItem, id, !inventory.isStoring, ctx_examine: !inventory.isStoring, ctx_combine: inventory.HasCombinePartner(slotItem), ctx_drop: true, ctx_shortcut: !inventory.isStoring, ctx_store: inventory.isStoring);
				}
				else
				{
					inventory.ShowContexMenu(show: true, slotItem, id, inventory.GetSwitcher().currentItem != slotItem.useSwitcherID && !inventory.isStoring, inventory.HasCombinePartner(slotItem) && !inventory.isStoring, ctx_examine: true, ctx_drop: true, !inventory.isStoring, inventory.isStoring);
				}
			}
			else if (contexVisible)
			{
				inventory.ShowContexMenu(show: false);
				contexVisible = false;
			}
			if (itemData.selected)
			{
				GetComponent<Image>().color = Color.white;
				GetComponent<Image>().sprite = inventory.slotItemSelect;
			}
			else if (!isCombining)
			{
				GetComponent<Image>().color = Color.white;
				GetComponent<Image>().sprite = inventory.slotWithItem;
			}
			if (isCombining)
			{
				itemData.isDisabled = true;
				inventory.ShowContexMenu(show: false);
			}
			else
			{
				itemData.isDisabled = false;
			}
			if ((bool)ShortcutObj)
			{
				if (itemData.shortKey >= 0)
				{
					ShortcutObj.SetActive(value: true);
					ShortcutObj.GetComponentInChildren<Text>().text = itemData.shortKey.ToString();
				}
				else
				{
					ShortcutObj.SetActive(value: false);
				}
			}
		}
		else if (base.transform.childCount < 2)
		{
			contexVisible = false;
			base.transform.GetChild(0).GetComponent<Image>().sprite = inventory.slotsNormal;
			base.transform.GetChild(0).GetComponent<Image>().color = Color.white;
			base.transform.GetChild(0).GetChild(0).GetComponent<Text>()
				.text = "";
			GetComponent<Image>().enabled = false;
			ShortcutObj.SetActive(value: false);
			if (!slotEmpty)
			{
				inventory.ShowContexMenu(show: false);
				slotEmpty = true;
			}
		}
		if (!inventory.contexMenu.activeSelf)
		{
			contexVisible = false;
		}
		if (!isSelected)
		{
			contexVisible = false;
		}
		if ((bool)itemData)
		{
			itemData.isCombining = isCombining;
		}
	}

	public void OnDrop(PointerEventData eventData)
	{
		InventoryItemData inventoryItemData = (itemData = eventData.pointerDrag.GetComponent<InventoryItemData>());
		if (!isCombining)
		{
			if (inventory.Slots[id].transform.childCount < 2)
			{
				inventoryItemData.slotID = id;
			}
			else if (inventoryItemData.slotID != id)
			{
				Transform child = base.transform.GetChild(1);
				child.GetComponent<InventoryItemData>().slotID = inventoryItemData.slotID;
				child.transform.SetParent(inventory.Slots[inventoryItemData.slotID].transform);
				child.transform.position = inventory.Slots[inventoryItemData.slotID].transform.position;
				inventoryItemData.slotID = id;
				inventoryItemData.transform.SetParent(base.transform);
				inventoryItemData.transform.position = base.transform.position;
			}
			if (inventoryItemData.selected)
			{
				inventory.selectedID = inventoryItemData.slotID;
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (base.transform.childCount > 1)
		{
			if (isCombinable)
			{
				inventory.CombineWith(itemData.item, id);
				isSelected = false;
			}
			else if (!isCombining)
			{
				IsClicked();
			}
		}
		else
		{
			IsClickedEmpty();
		}
	}

	public void IsClickedEmpty()
	{
		for (int i = 0; i < inventory.Slots.Count; i++)
		{
			if (inventory.Slots[i].transform.childCount > 1)
			{
				inventory.Slots[i].GetComponentInChildren<InventoryItemData>().selected = false;
				inventory.Slots[i].GetComponent<InventorySlot>().isSelected = false;
			}
			else
			{
				inventory.Slots[i].GetComponent<InventorySlot>().isSelected = false;
				inventory.Slots[i].transform.GetChild(0).GetChild(2).GetComponent<Image>()
					.sprite = inventory.slotsNormal;
			}
		}
		GetComponent<Image>().color = Color.white;
		base.transform.GetChild(0).GetChild(2).GetComponent<Image>()
			.sprite = inventory.slotItemSelect;
		inventory.selectedID = id;
		isSelected = true;
	}

	private void IsClicked()
	{
		for (int i = 0; i < inventory.Slots.Count; i++)
		{
			if (inventory.Slots[i].transform.childCount > 1)
			{
				inventory.Slots[i].GetComponentInChildren<InventoryItemData>().selected = false;
				inventory.Slots[i].GetComponent<InventorySlot>().isSelected = false;
			}
			else
			{
				inventory.Slots[i].GetComponent<InventorySlot>().isSelected = false;
				inventory.Slots[i].transform.GetChild(0).GetChild(2).GetComponent<Image>()
					.sprite = inventory.slotsNormal;
			}
		}
		GetComponent<Image>().color = Color.white;
		GetComponent<Image>().sprite = inventory.slotItemSelect;
		inventory.ItemLabel.text = itemData.item.Title;
		inventory.ItemDescription.text = itemData.item.Description;
		inventory.selectedID = id;
		inventory.ItemInfoPanel.SetActive(value: true);
		itemData.selected = true;
		isSelected = true;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		isTriggered = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isTriggered = false;
	}
}
